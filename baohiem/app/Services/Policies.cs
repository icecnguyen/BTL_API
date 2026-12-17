using app.DTOs.Policies;
using app.Exceptions;

namespace app.Services;

public class Policies
{
    private static readonly HashSet<string> ValidStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "dangcho",
        "hoatdong",
        "hethan",
        "huy"
    };

    private readonly app.Repo.Policies _repository;

    public Policies(app.Repo.Policies repository)
    {
        _repository = repository;
    }

    public async Task<PagedResponse> GetAllAsync(
        int currentUserId,
        string currentRole,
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
                throw new BadRequestException("trạng thái hợp đồng không hợp lệ (dangcho | hoatdong | hethan | huy).");
            }
        }

        int? filterCustomerId = string.Equals(currentRole, "customer", StringComparison.OrdinalIgnoreCase)
            ? currentUserId
            : null;

        int safePage = page < 1 ? 1 : page;
        int safePageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

        var (items, totalItems) = await _repository.GetAllAsync(
            filterCustomerId,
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
        var policy = await _repository.GetByIdAsync(id, cancellationToken);
        if (policy is null)
        {
            throw new NotFoundException($"không tìm thấy hợp đồng id = {id}.");
        }

        if (string.Equals(currentRole, "customer", StringComparison.OrdinalIgnoreCase) &&
            policy.MaKhachHang != currentUserId)
        {
            throw new ForbiddenException("bạn không có quyền xem hợp đồng này.");
        }

        return policy;
    }

    public async Task<Response> CreateAsync(
        CreateRequest request,
        int currentUserId,
        string currentRole,
        CancellationToken cancellationToken = default)
    {
        bool isCustomer = string.Equals(currentRole, "customer", StringComparison.OrdinalIgnoreCase);
        int targetCustomerId = isCustomer
            ? currentUserId
            : (request.MaKhachHang ?? currentUserId);

        if (!isCustomer && request.MaKhachHang.HasValue)
        {
            if (!await _repository.UserExistsAsync(targetCustomerId, cancellationToken))
            {
                throw new NotFoundException($"không tìm thấy khách hàng id = {targetCustomerId}.");
            }
        }

        var policyType = await _repository.GetPolicyTypeAsync(request.MaLoaiBaoHiem, cancellationToken);
        if (policyType is null)
        {
            throw new NotFoundException($"không tìm thấy gói bảo hiểm id = {request.MaLoaiBaoHiem}.");
        }

        if (!policyType.TrangThaiHoatDong)
        {
            throw new BadRequestException("gói bảo hiểm này đã ngừng mở bán.");
        }

        DateTime ngayBatDau = request.NgayBatDau ?? DateTime.UtcNow;
        DateTime ngayKetThuc = ngayBatDau.AddMonths(policyType.ThoiHan);
        string maHopDong = $"POL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

        int createdId = await _repository.CreateAsync(
            maHopDong,
            targetCustomerId,
            policyType.Id,
            ngayBatDau,
            ngayKetThuc,
            policyType.PhiCoBan,
            cancellationToken);

        var created = await _repository.GetByIdAsync(createdId, cancellationToken);
        return created ?? throw new NotFoundException($"không tìm thấy hợp đồng vừa tạo id = {createdId}.");
    }

    public async Task<Response> UpdateStatusAsync(
        int id,
        UpdateStatusRequest request,
        int currentUserId,
        string currentRole,
        CancellationToken cancellationToken = default)
    {
        string newStatus = request.TrangThai.Trim().ToLowerInvariant();
        if (!ValidStatuses.Contains(newStatus))
        {
            throw new BadRequestException("trạng thái hợp đồng không hợp lệ (dangcho | hoatdong | hethan | huy).");
        }

        var policy = await _repository.GetByIdAsync(id, cancellationToken);
        if (policy is null)
        {
            throw new NotFoundException($"không tìm thấy hợp đồng id = {id}.");
        }

        bool isCustomer = string.Equals(currentRole, "customer", StringComparison.OrdinalIgnoreCase);
        if (isCustomer)
        {
            if (policy.MaKhachHang != currentUserId)
            {
                throw new ForbiddenException("bạn không có quyền thao tác trên hợp đồng này.");
            }

            if (newStatus != "huy")
            {
                throw new ForbiddenException("khách hàng chỉ có thể hủy hợp đồng đang chờ.");
            }

            if (!string.Equals(policy.TrangThai, "dangcho", StringComparison.OrdinalIgnoreCase))
            {
                throw new BadRequestException("chỉ có thể hủy hợp đồng đang ở trạng thái chờ (dangcho).");
            }
        }

        await _repository.UpdateStatusAsync(id, newStatus, cancellationToken);
        var updated = await _repository.GetByIdAsync(id, cancellationToken);
        return updated ?? throw new NotFoundException($"không tìm thấy hợp đồng id = {id}.");
    }
}
