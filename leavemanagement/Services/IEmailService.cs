namespace leavemanagement.Services
{
    public interface IEmailService
    {
        Task SendLeaveWarningEmailAsync(string toEmail, string userName, int remaining);
    }
}