using leavemanagement.Models;

namespace leavemanagement.Services
{
    public interface ILeaveService
    {
        Task<List<LeaveEntry>> GetLeaveHistoryAsync(int userId);
        Task<LeaveEntry> AddLeaveAsync(LeaveRequest request);
        Task<int> GetRemainingLeaveAsync(int userId);
        Task<string> GetCurrentMonthAsync(int userId);
    }
}