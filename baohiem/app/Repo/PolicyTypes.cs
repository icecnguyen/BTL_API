using app.DTOs.PolicyTypes;
using Dapper;

namespace app.Repo;

public class PolicyTypes
{
    private readonly Connect _connect;

    public PolicyTypes(Connect connect)
    {
        _connect = connect;
    }

    public async Task<(IReadOnlyList<Response> Items, int TotalItems)> GetAllAsync(
        string? search,
        bool? onlyActive,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT COUNT(*)
            FROM dbo.policy_types
            WHERE (@OnlyActive IS NULL OR trangthaihoatdong = @OnlyActive)
              AND (@Search IS NULL OR ma LIKE @SearchPattern OR ten LIKE @SearchPattern);

            SELECT id AS Id,
                   ma AS Ma,
                   ten AS Ten,
                   mota AS MoTa,
                   phicoban AS PhiCoBan,
                   boithuongtoida AS BoiThuongToiDa,
                   thoihan AS ThoiHan,
                   trangthaihoatdong AS TrangThaiHoatDong,
                   taoluc AS TaoLuc
            FROM dbo.policy_types
            WHERE (@OnlyActive IS NULL OR trangthaihoatdong = @OnlyActive)
              AND (@Search IS NULL OR ma LIKE @SearchPattern OR ten LIKE @SearchPattern)
            ORDER BY id DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        string? trimmedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var parameters = new
        {
            OnlyActive = onlyActive,
            Search = trimmedSearch,
            SearchPattern = trimmedSearch is null ? null : $"%{trimmedSearch}%",
            Offset = (page - 1) * pageSize,
            PageSize = pageSize
        };

        var command = new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);
        using var multi = await connection.QueryMultipleAsync(command);
        int totalItems = await multi.ReadSingleAsync<int>();
        var items = (await multi.ReadAsync<Response>()).AsList();

        return (items, totalItems);
    }

    public async Task<Response?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT id AS Id,
                   ma AS Ma,
                   ten AS Ten,
                   mota AS MoTa,
                   phicoban AS PhiCoBan,
                   boithuongtoida AS BoiThuongToiDa,
                   thoihan AS ThoiHan,
                   trangthaihoatdong AS TrangThaiHoatDong,
                   taoluc AS TaoLuc
            FROM dbo.policy_types
            WHERE id = @Id;
            """;

        var command = new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Response>(command);
    }

    public async Task<bool> ExistsByCodeAsync(string ma, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT COUNT(*)
            FROM dbo.policy_types
            WHERE ma = @Ma
              AND (@ExcludeId IS NULL OR id <> @ExcludeId);
            """;

        var command = new CommandDefinition(
            sql,
            new { Ma = ma, ExcludeId = excludeId },
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command) > 0;
    }

    public async Task<Response> CreateAsync(CreateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            INSERT INTO dbo.policy_types (ma, ten, mota, phicoban, boithuongtoida, thoihan)
            OUTPUT INSERTED.id AS Id,
                   INSERTED.ma AS Ma,
                   INSERTED.ten AS Ten,
                   INSERTED.mota AS MoTa,
                   INSERTED.phicoban AS PhiCoBan,
                   INSERTED.boithuongtoida AS BoiThuongToiDa,
                   INSERTED.thoihan AS ThoiHan,
                   INSERTED.trangthaihoatdong AS TrangThaiHoatDong,
                   INSERTED.taoluc AS TaoLuc
            VALUES (@Ma, @Ten, @MoTa, @PhiCoBan, @BoiThuongToiDa, @ThoiHan);
            """;

        var command = new CommandDefinition(
            sql,
            new
            {
                request.Ma,
                request.Ten,
                request.MoTa,
                request.PhiCoBan,
                request.BoiThuongToiDa,
                request.ThoiHan
            },
            cancellationToken: cancellationToken);

        return await connection.QuerySingleAsync<Response>(command);
    }

    public async Task<Response?> UpdateAsync(int id, UpdateRequest request, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            UPDATE dbo.policy_types
            SET ma = @Ma,
                ten = @Ten,
                mota = @MoTa,
                phicoban = @PhiCoBan,
                boithuongtoida = @BoiThuongToiDa,
                thoihan = @ThoiHan,
                trangthaihoatdong = @TrangThaiHoatDong
            OUTPUT INSERTED.id AS Id,
                   INSERTED.ma AS Ma,
                   INSERTED.ten AS Ten,
                   INSERTED.mota AS MoTa,
                   INSERTED.phicoban AS PhiCoBan,
                   INSERTED.boithuongtoida AS BoiThuongToiDa,
                   INSERTED.thoihan AS ThoiHan,
                   INSERTED.trangthaihoatdong AS TrangThaiHoatDong,
                   INSERTED.taoluc AS TaoLuc
            WHERE id = @Id;
            """;

        var command = new CommandDefinition(
            sql,
            new
            {
                Id = id,
                request.Ma,
                request.Ten,
                request.MoTa,
                request.PhiCoBan,
                request.BoiThuongToiDa,
                request.ThoiHan,
                request.TrangThaiHoatDong
            },
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Response>(command);
    }
}
