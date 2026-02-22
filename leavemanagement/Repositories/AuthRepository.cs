using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

public class AuthRepository : IAuthRepository
{
    private readonly IConfiguration _config;

    public AuthRepository(IConfiguration config)
    {
        _config = config;
    }

    private IDbConnection CreateConnection()
        => new MySqlConnection(_config.GetConnectionString("DefaultConnection"));

    // ✅ Get user by email
    public async Task<User?> GetUserByEmail(string email)
    {
        using var db = CreateConnection();
        var sql = "SELECT * FROM Users WHERE Email = @Email LIMIT 1";
        return await db.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
    }

    // ✅ Register new user
    public async Task Register(User user)
    {
        using var db = CreateConnection();
        var sql = @"INSERT INTO Users (Name, Email, PasswordHash) 
                    VALUES (@Name, @Email, @PasswordHash)";
        await db.ExecuteAsync(sql, user);
    }

    // ✅ Get user by ID (email notification ke liye)
    public async Task<User?> GetUserByIdAsync(int userId)
    {
        using var db = CreateConnection();
        var sql = "SELECT * FROM Users WHERE Id = @Id LIMIT 1";
        return await db.QueryFirstOrDefaultAsync<User>(sql, new { Id = userId });
    }
}