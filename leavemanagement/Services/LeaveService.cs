using leavemanagement.Models;
using leavemanagement.Repositories;

namespace leavemanagement.Services
{
    public class LeaveService : ILeaveService
    {
        private const int MONTHLY_LIMIT = 3;
        private const int YEARLY_LIMIT = 12;
        private const int WARN_THRESHOLD = 3; // 3 ya kam bachne pe email

        private readonly ILeaveRepository _leaveRepository;
        private readonly IAuthRepository _authRepository;   // user email ke liye
        private readonly IEmailService _emailService;

        private readonly string[] _monthNames = {
            "January","February","March","April","May","June",
            "July","August","September","October","November","December"
        };

        public LeaveService(
            ILeaveRepository leaveRepository,
            IAuthRepository authRepository,
            IEmailService emailService)
        {
            _leaveRepository = leaveRepository;
            _authRepository = authRepository;
            _emailService = emailService;
        }

        public async Task<List<LeaveEntry>> GetLeaveHistoryAsync(int userId)
            => await _leaveRepository.GetAllByUserIdAsync(userId);

        public async Task<int> GetRemainingLeaveAsync(int userId)
        {
            int paidUsed = await _leaveRepository.GetTotalPaidLeaveUsedAsync(userId);
            return YEARLY_LIMIT - paidUsed;
        }

        public async Task<string> GetCurrentMonthAsync(int userId)
        {
            int index = await _leaveRepository.GetCurrentMonthIndexAsync(userId);
            return index >= 12 ? "Year Completed" : _monthNames[index];
        }

        public async Task<LeaveEntry> AddLeaveAsync(LeaveRequest request)
        {
            int monthIndex = await _leaveRepository.GetCurrentMonthIndexAsync(request.UserId);
            if (monthIndex >= 12)
                throw new InvalidOperationException("Year completed! All 12 months already added.");

            int remaining = await GetRemainingLeaveAsync(request.UserId);
            int paid = Math.Min(MONTHLY_LIMIT, Math.Min(request.TotalLeave, remaining));
            int unpaid = request.TotalLeave - paid;
            int newRemaining = remaining - paid;

            var entry = new LeaveEntry
            {
                UserId = request.UserId,
                MonthName = _monthNames[monthIndex],
                TotalLeave = request.TotalLeave,
                PaidLeave = paid,
                UnpaidLeave = unpaid,
                RemainingLeave = newRemaining
            };

            await _leaveRepository.AddLeaveAsync(entry);

            // ── Email Notification ──
            // Agar remaining 3 ya kam ho toh email bhejo
            if (newRemaining <= WARN_THRESHOLD)
            {
                try
                {
                    var user = await _authRepository.GetUserByIdAsync(request.UserId);
                    if (user != null)
                    {
                        await _emailService.SendLeaveWarningEmailAsync(
                            user.Email,
                            user.Name,
                            newRemaining
                        );
                    }
                }
                catch (Exception ex)
                {
                    // Email fail ho toh leave entry block na ho
                    Console.WriteLine($"Email send failed: {ex.Message}");
                }
            }

            return entry;
        }
    }
}