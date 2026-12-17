using app.DTOs.PolicyTypes;
using app.Exceptions;
using Microsoft.Data.SqlClient;

namespace app.Services;

public class PolicyTypes
{
    private readonly app.Repo.PolicyTypes _repository;

    public PolicyTypes(app.Repo.PolicyTypes repository)
    {
        _repository = repository;
    }

    public async Task<PagedResponse> GetAllAsync(
        string? search,
        bool? onlyActive,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        int safePage = page < 1 ? 1 : page;
        int safePageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

        var (items, totalItems) = await _repository.GetAllAsync(
            search,
            onlyActive,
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

    public async Task<Response> GetByIdAsync(int id, bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        if (item is null || (!includeInactive && !item.TrangThaiHoatDong))
        {
            throw new NotFoundException($"không tìm thấy gói bảo hiểm id = {id}.");
        }

        return item;
    }

    public async Task<Response> CreateAsync(CreateRequest request, CancellationToken cancellationToken = default)
    {
        request.Ma = request.Ma.Trim().ToUpperInvariant();
        request.Ten = request.Ten.Trim();
        request.MoTa = string.IsNullOrWhiteSpace(request.MoTa) ? null : request.MoTa.Trim();

        if (await _repository.ExistsByCodeAsync(request.Ma, null, cancellationToken))
        {
            throw new ConflictException($"mã gói bảo hiểm '{request.Ma}' đã tồn tại.");
        }

        try
        {
            return await _repository.CreateAsync(request, cancellationToken);
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            throw new ConflictException($"mã gói bảo hiểm '{request.Ma}' đã tồn tại.", ex);
        }
    }

    public async Task<Response> UpdateAsync(int id, UpdateRequest request, CancellationToken cancellationToken = default)
    {
        request.Ma = request.Ma.Trim().ToUpperInvariant();
        request.Ten = request.Ten.Trim();
        request.MoTa = string.IsNullOrWhiteSpace(request.MoTa) ? null : request.MoTa.Trim();

        if (await _repository.ExistsByCodeAsync(request.Ma, id, cancellationToken))
        {
            throw new ConflictException($"mã gói bảo hiểm '{request.Ma}' đã tồn tại.");
        }

        try
        {
            var updated = await _repository.UpdateAsync(id, request, cancellationToken);
            if (updated is null)
            {
                throw new NotFoundException($"không tìm thấy gói bảo hiểm id = {id}.");
            }

            return updated;
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            throw new ConflictException($"mã gói bảo hiểm '{request.Ma}' đã tồn tại.", ex);
        }
    }
}
