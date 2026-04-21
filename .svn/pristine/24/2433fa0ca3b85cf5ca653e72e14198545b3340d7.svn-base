using Application.Common;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Application.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var smtpServer = _configuration["EmailSettings:SmtpServer"];
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
                var senderEmail = _configuration["EmailSettings:SenderEmail"];
                var senderPassword = _configuration["EmailSettings:SenderPassword"];
                var enableSsl = bool.Parse(_configuration["EmailSettings:EnableSsl"]);

                using (var client = new SmtpClient(smtpServer, smtpPort))
                {
                    client.EnableSsl = enableSsl;
                    client.Credentials = new NetworkCredential(senderEmail, senderPassword);

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(senderEmail, "招聘系统"),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(toEmail);

                    await client.SendMailAsync(mailMessage);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"邮件发送失败: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendApprovalResultEmailAsync(string toEmail, string userName, string position, string result, string comment)
        {
            var subject = $"【伯乐集团】您的录用申请审批结果通知";

            var resultColor = result == "通过" ? "#67C23A" : "#F56C6C";
            var resultText = result == "通过" ? "恭喜您！您的录用申请已通过审批" : "很遗憾，您的录用申请未通过审批";

            var body = $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='utf-8'>
                <style>
                    body {{ font-family: 'Microsoft YaHei', Arial, sans-serif; }}
                    .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                    .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; }}
                    .content {{ background: #f8f9fa; padding: 30px; border-radius: 0 0 8px 8px; }}
                    .info-item {{ margin: 15px 0; padding: 10px; background: white; border-radius: 4px; }}
                    .label {{ font-weight: bold; color: #606266; }}
                    .value {{ color: #303133; }}
                    .result {{ font-size: 20px; font-weight: bold; color: {resultColor}; text-align: center; margin: 20px 0; }}
                    .comment {{ background: #fff3e0; padding: 15px; border-radius: 4px; border-left: 4px solid #ff9800; margin: 20px 0; }}
                    .footer {{ text-align: center; margin-top: 30px; color: #909399; font-size: 12px; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h1>录用申请审批结果</h1>
                    </div>
                    <div class='content'>
                        <div class='result'>{resultText}</div>
                        
                        <div class='info-item'>
                            <div class='label'>申请人：</div>
                            <div class='value'>{userName}</div>
                        </div>
                        
                        <div class='info-item'>
                            <div class='label'>申请职位：</div>
                            <div class='value'>{position}</div>
                        </div>
                        
                        <div class='info-item'>
                            <div class='label'>审批结果：</div>
                            <div class='value' style='color: {resultColor}; font-weight: bold;'>{result}</div>
                        </div>
                        
                        <div class='comment'>
                            <div class='label'>审批意见：</div>
                            <div class='value'>{comment}</div>
                        </div>
                        
                        <div class='footer'>
                            <p>此邮件由系统自动发送，请勿回复。</p>
                            <p>如有疑问，请联系人力资源部门。</p>
                            <p>发送时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>
                        </div>
                    </div>
                </div>
            </body>
            </html>";

            return await SendEmailAsync(toEmail, subject, body);
        }
    }
}
