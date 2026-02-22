using Dapper;
using MySql.Data.MySqlClient;
using leavemanagement.Models;

namespace leavemanagement.Repositories
{
    public class LeaveRepository : ILeaveRepository
    {
        private readonly string _connectionString;

        public LeaveRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        private MySqlConnection GetConnection() => new MySqlConnection(_connectionString);

        public async Task<List<LeaveEntry>> GetAllByUserIdAsync(int userId)
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<LeaveEntry>(
                "SELECT * FROM masterleave WHERE UserId = @UserId ORDER BY Id",
                new { UserId = userId });
            return result.ToList();
        }

        public async Task<LeaveEntry> AddLeaveAsync(LeaveEntry entry)
        {
            using var conn = GetConnection();
            var sql = @"INSERT INTO masterleave (UserId, MonthName, TotalLeave, PaidLeave, UnpaidLeave, RemainingLeave)
                        VALUES (@UserId, @MonthName, @TotalLeave, @PaidLeave, @UnpaidLeave, @RemainingLeave);
                        SELECT LAST_INSERT_ID();";
            entry.Id = await conn.ExecuteScalarAsync<int>(sql, entry);
            return entry;
        }

        public async Task<int> GetTotalPaidLeaveUsedAsync(int userId)
        {
            using var conn = GetConnection();
            var result = await conn.ExecuteScalarAsync<int>(
                "SELECT COALESCE(SUM(PaidLeave), 0) FROM masterleave WHERE UserId = @UserId",
                new { UserId = userId });
            return result;
        }

        public async Task<int> GetCurrentMonthIndexAsync(int userId)
        {
            using var conn = GetConnection();
            var count = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM masterleave WHERE UserId = @UserId",
                new { UserId = userId });
            return count; // 0 = January, 1 = February, etc.
        }
    }
}