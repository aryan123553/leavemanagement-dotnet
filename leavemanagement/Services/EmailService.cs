using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace leavemanagement.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendLeaveWarningEmailAsync(string toEmail, string userName, int remaining)
        {
            var settings = _config.GetSection("EmailSettings");

            // ── Email Content ──
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                settings["SenderName"],
                settings["SenderEmail"]
            ));
            message.To.Add(new MailboxAddress(userName, toEmail));
            message.Subject = $"⚠️ Leave Warning — Only {remaining} Leave(s) Remaining";

            // HTML Email Body
            message.Body = new TextPart("html")
            {
                Text = $@"
                <!DOCTYPE html>
                <html>
                <head>
                  <style>
                    body {{ font-family: 'Segoe UI', sans-serif; background: #f4f4f4; margin: 0; padding: 0; }}
                    .container {{ max-width: 520px; margin: 40px auto; background: #ffffff; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.1); }}
                    .header {{ background: #0a0f1e; padding: 32px; text-align: center; }}
                    .header h1 {{ color: #c9a84c; font-size: 22px; margin: 0; letter-spacing: 1px; }}
                    .header p {{ color: #8892a4; font-size: 13px; margin: 6px 0 0; }}
                    .body {{ padding: 32px; }}
                    .body p {{ color: #444; font-size: 15px; line-height: 1.7; }}
                    .alert-box {{ background: #fff8e6; border: 1px solid #c9a84c; border-radius: 10px; padding: 20px; text-align: center; margin: 24px 0; }}
                    .alert-box .number {{ font-size: 48px; font-weight: bold; color: #c9a84c; line-height: 1; }}
                    .alert-box .label {{ font-size: 13px; color: #888; margin-top: 4px; text-transform: uppercase; letter-spacing: 1px; }}
                    .warning {{ background: #fff3f3; border-left: 4px solid #e05c5c; padding: 12px 16px; border-radius: 6px; color: #c0392b; font-size: 14px; }}
                    .footer {{ background: #f9f9f9; padding: 20px 32px; text-align: center; border-top: 1px solid #eee; }}
                    .footer p {{ color: #aaa; font-size: 12px; margin: 0; }}
                  </style>
                </head>
                <body>
                  <div class='container'>
                    <div class='header'>
                      <h1>🏢 LeaveMS</h1>
                      <p>Leave Management System</p>
                    </div>
                    <div class='body'>
                      <p>Hello <strong>{userName}</strong>,</p>
                      <p>This is an important notice regarding your remaining annual leave balance.</p>

                      <div class='alert-box'>
                        <div class='number'>{remaining}</div>
                        <div class='label'>Paid Leave(s) Remaining</div>
                      </div>

                      <div class='warning'>
                        ⚠️ Your remaining paid leaves are critically low. Any additional leaves may be marked as <strong>Unpaid</strong>.
                      </div>

                      <p style='margin-top: 24px;'>Please plan your leaves accordingly. Contact HR if you have any questions.</p>
                    </div>
                    <div class='footer'>
                      <p>This is an automated message from LeaveMS. Please do not reply.</p>
                    </div>
                  </div>
                </body>
                </html>"
            };

            // ── Send via Gmail SMTP ──
            using var client = new SmtpClient();
            await client.ConnectAsync(
                settings["SmtpHost"],
                int.Parse(settings["SmtpPort"]!),
                SecureSocketOptions.StartTls
            );
            await client.AuthenticateAsync(
                settings["SenderEmail"],
                settings["SenderPassword"]
            );
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}