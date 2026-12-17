using app.DTOs.Register;
using app.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
namespace app.Services;
public class Register
{
    private readonly app.Repo.Register _repository;
    private readonly PasswordHasher<Request> _passwordHasher;
    public Register(app.Repo.Register repository)
    {
        _repository = repository;
        _passwordHasher = new PasswordHasher<Request>();
    }
    public async Task<Response> RegisterAsync(Request request, CancellationToken cancellationToken = default)
    {
        request.TenNguoiDung = request.TenNguoiDung.Trim();
        request.HoTen = request.HoTen.Trim();
        request.Email = request.Email.Trim();
        request.Sdt = string.IsNullOrWhiteSpace(request.Sdt) ? null : request.Sdt.Trim();
        bool exists = await _repository.ExistsAsync(request.TenNguoiDung, request.Email, cancellationToken);
        if (exists)
        {
            throw new ConflictException(
                "tên người dùng hoặc email đã được sử dụng.");
        }
        string passwordHash = _passwordHasher.HashPassword(request, request.MatKhau);
        try
        {
            return await _repository.CreateAsync(request, passwordHash, cancellationToken);
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            throw new ConflictException("tên người dùng hoặc email đã được sử dụng.", ex);
        }
    }
}