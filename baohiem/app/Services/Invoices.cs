using app.DTOs.Invoices;
using app.Exceptions;

namespace app.Services;

public class Invoices
{
    private static readonly HashSet<string> ValidStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "chuathanhtoan",
        "dathanhtoan",
        "quahan"
    };

    private readonly app.Repo.Invoices _repository;

    public Invoices(app.Repo.Invoices repository)
    {
        _repository = repository;
    }

    public async Task<PagedResponse> GetAllAsync(
        int currentUserId,
        string currentRole,
        int? maHopDong,
        string? trangThai,
        string? search,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        string? normalizedStatus = null;
        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            normalizedStatus = trangThai.Trim().ToLowerInvariant();
            if (!ValidStatuses.Contains(normalizedStatus))
            {
                throw new BadRequestException("trạng thái hóa đơn không hợp lệ (chuathanhtoan | dathanhtoan | quahan).");
            }
        }

        int? filterCustomerId = string.Equals(currentRole, "customer", StringComparison.OrdinalIgnoreCase)
            ? currentUserId
            : null;

        int safePage = page < 1 ? 1 : page;
        int safePageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

        var (items, totalItems) = await _repository.GetAllAsync(
            filterCustomerId,
            maHopDong,
            normalizedStatus,
            search,
            safePage,
            safePageSize,
            cancellationToken);

        return new PagedResponse
        {
            Items = items,
            Page = safePage,
            PageSize = safePageSize,
            TotalItems = totalItems
        };
    }

    public async Task<Response> GetByIdAsync(
        int id,
        int currentUserId,
        string currentRole,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _repository.GetByIdAsync(id, cancellationToken);
        if (invoice is null)
        {
            throw new NotFoundException($"không tìm thấy hóa đơn id = {id}.");
        }

        if (string.Equals(currentRole, "customer", StringComparison.OrdinalIgnoreCase) &&
            invoice.MaKhachHang != currentUserId)
        {
            throw new ForbiddenException("bạn không có quyền xem hóa đơn này.");
        }

        return invoice;
    }

    public async Task<Response> CreateAsync(
        CreateRequest request,
        int currentUserId,
        string currentRole,
        CancellationToken cancellationToken = default)
    {
        var policy = await _repository.GetPolicySummaryAsync(request.MaHopDong, cancellationToken);
        if (policy is null)
        {
            throw new NotFoundException($"không tìm thấy hợp đồng id = {request.MaHopDong}.");
        }

        if (string.Equals(currentRole, "customer", StringComparison.OrdinalIgnoreCase) &&
            policy.MaKhachHang != currentUserId)
        {
            throw new ForbiddenException("bạn không có quyền tạo hóa đơn cho hợp đồng này.");
        }

        if (string.Equals(policy.TrangThai, "huy", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(policy.TrangThai, "hethan", StringComparison.OrdinalIgnoreCase))
        {
            throw new BadRequestException("không thể tạo hóa đơn cho hợp đồng đã hủy hoặc hết hạn.");
        }

        decimal soTien = request.SoTien ?? policy.TongTien;
        DateTime hanThanhToan = request.HanThanhToan ?? DateTime.UtcNow.AddDays(7);
        string maHoaDon = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

        int createdId = await _repository.CreateAsync(
            maHoaDon,
            policy.Id,
            soTien,
            hanThanhToan,
            cancellationToken);

        var created = await _repository.GetByIdAsync(createdId, cancellationToken);
        return created ?? throw new NotFoundException($"không tìm thấy hóa đơn vừa tạo id = {createdId}.");
    }
}
