using Microsoft.Data.SqlClient;

namespace app;

public class Connect
{
    private readonly string _connectionString;

    public Connect(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException(
                "Chuỗi kết nối không được để trống.",
                nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
