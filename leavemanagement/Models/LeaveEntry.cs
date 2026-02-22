namespace leavemanagement.Models
{
    public class LeaveEntry
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int TotalLeave { get; set; }
        public int PaidLeave { get; set; }
        public int UnpaidLeave { get; set; }
        public int RemainingLeave { get; set; }
    }

    public class LeaveRequest
    {
        public int UserId { get; set; }
        public int TotalLeave { get; set; }
    }
}