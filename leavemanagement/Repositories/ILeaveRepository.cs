using leavemanagement.Models;

namespace leavemanagement.Repositories
{
    public interface ILeaveRepository
    {
        Task<List<LeaveEntry>> GetAllByUserIdAsync(int userId);
        Task<LeaveEntry> AddLeaveAsync(LeaveEntry entry);
        Task<int> GetTotalPaidLeaveUsedAsync(int userId);
        Task<int> GetCurrentMonthIndexAsync(int userId); // returns 0-11
    }
}