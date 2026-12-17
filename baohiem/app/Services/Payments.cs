using app.DTOs.Payments;
using app.Exceptions;
using Microsoft.Data.SqlClient;

namespace app.Services;

public class Payments
{
    private static readonly HashSet<string> ValidMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "chuyenkhoan",
        "vnpay",
        "thetindung",
        "tienmat"
    };

    private static readonly HashSet<string> ValidStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "thanhcong",
        "thatbai",
        "hoantien"
    };

    private readonly app.Repo.Payments _repository;

    public Payments(app.Repo.Payments repository)
    {
        _repository = repository;
    }

    public async Task<PagedResponse> GetAllAsync(
        int currentUserId,
        string currentRole,
        int? maHoaDon,
        string? pttt,
        string? trangThai,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        string? normalizedMethod = null;
        if (!string.IsNullOrWhiteSpace(pttt))
        {
            normalizedMethod = pttt.Trim().ToLowerInvariant();
            if (!ValidMethods.Contains(normalizedMethod))
            {
                throw new BadRequestException("phương thức thanh toán không hợp lệ (chuyenkhoan | vnpay | thetindung | tienmat).");
            }
        }

        string? normalizedStatus = null;
        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            normalizedStatus = trangThai.Trim().ToLowerInvariant();
            if (!ValidStatuses.Contains(normalizedStatus))
            {
                throw new BadRequestException("trạng thái thanh toán không hợp lệ (thanhcong | thatbai | hoantien).");
            }
        }

        int? filterCustomerId = string.Equals(currentRole, "customer", StringComparison.OrdinalIgnoreCase)
            ? currentUserId
            : null;

        int safePage = page < 1 ? 1 : page;
        int safePageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

        var (items, totalItems) = await _repository.GetAllAsync(
            filterCustomerId,
            maHoaDon,
            normalizedMethod,
            normalizedStatus,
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
        var payment = await _repository.GetByIdAsync(id, cancellationToken);
        if (payment is null)
        {
            throw new NotFoundException($"không tìm thấy giao dịch thanh toán id = {id}.");
        }

        if (string.Equals(currentRole, "customer", StringComparison.OrdinalIgnoreCase) &&
            payment.MaKhachHang != currentUserId)
        {
            throw new ForbiddenException("bạn không có quyền xem giao dịch thanh toán này.");
        }

        return payment;
    }

    public async Task<Response> CreateAsync(
        CreateRequest request,
        int currentUserId,
        string currentRole,
        CancellationToken cancellationToken = default)
    {
        string pttt = request.Pttt.Trim().ToLowerInvariant();
        if (!ValidMethods.Contains(pttt))
        {
            throw new BadRequestException("phương thức thanh toán không hợp lệ (chuyenkhoan | vnpay | thetindung | tienmat).");
        }

        var invoice = await _repository.GetInvoiceSummaryAsync(request.MaHoaDon, cancellationToken);
        if (invoice is null)
        {
            throw new NotFoundException($"không tìm thấy hóa đơn id = {request.MaHoaDon}.");
        }

        if (string.Equals(currentRole, "customer", StringComparison.OrdinalIgnoreCase) &&
            invoice.MaKhachHang != currentUserId)
        {
            throw new ForbiddenException("bạn không có quyền thanh toán hóa đơn này.");
        }

        if (string.Equals(invoice.TrangThaiHopDong, "huy", StringComparison.OrdinalIgnoreCase))
        {
            throw new BadRequestException("không thể thanh toán hóa đơn của hợp đồng đã hủy.");
        }

        if (string.Equals(invoice.TrangThai, "dathanhtoan", StringComparison.OrdinalIgnoreCase) ||
            await _repository.ExistsForInvoiceAsync(invoice.Id, cancellationToken))
        {
            throw new ConflictException($"hóa đơn id = {invoice.Id} đã được thanh toán.");
        }

        string maGiaoDich = string.IsNullOrWhiteSpace(request.MaGiaoDich)
            ? $"TXN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}"
            : request.MaGiaoDich.Trim();

        try
        {
            int createdId = await _repository.CreatePaymentAndActivateAsync(
                invoice.Id,
                invoice.MaHopDong,
                pttt,
                maGiaoDich,
                invoice.SoTien,
                cancellationToken);

            var created = await _repository.GetByIdAsync(createdId, cancellationToken);
            return created ?? throw new NotFoundException($"không tìm thấy giao dịch vừa tạo id = {createdId}.");
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            throw new ConflictException($"hóa đơn id = {invoice.Id} đã được thanh toán.", ex);
        }
    }
}
