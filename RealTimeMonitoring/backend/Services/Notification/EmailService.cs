using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MimeKit;

namespace backend.Services.Notification
{
    public class EmailService
    {
        private readonly string _smtpHost = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _smtpUser = "smartdc.thix@gmail.com";
        private readonly string _smtpPass = "isoj xrmr eoch zahi";

        public async Task SendAnomalyAlert(string toEmail, SensorEventDto dto)
        {
            string text = Utilities.FormatAnomalyMessage(dto);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("SmartDC Alert", _smtpUser));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "🚨 SmartDC - Anomaly Alert";
            message.Body = new TextPart("plain") { Text = text };

            try
            {
                using var client = new SmtpClient();
                await client.ConnectAsync(_smtpHost, _smtpPort, false);
                await client.AuthenticateAsync(_smtpUser, _smtpPass);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Email error: " + ex.Message);
            }
        }

        public async Task SendPdfReportAsync(string toEmail, string reportName, DateTime start, DateTime end, byte[] pdf)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("SmartDC Report", _smtpUser));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = $"📄 SmartDC Auto Report - {reportName}";

            // ✅ สร้างข้อความรายละเอียดในเมล
            string textBody = $@"
SmartDC Automatic Report

Report Name : {reportName}
Time Range  : {start:dd MMM yyyy HH:mm}  →  {end:dd MMM yyyy HH:mm}

This email contains your scheduled report in PDF format.

If you have any questions, please contact the system administrator.

---
SmartDC System
";

            var body = new BodyBuilder
            {
                TextBody = textBody
            };

            // ✅ แนบไฟล์ PDF
            body.Attachments.Add($"{reportName}.pdf", pdf);

            message.Body = body.ToMessageBody();

            try
            {
                using var client = new SmtpClient();
                await client.ConnectAsync(_smtpHost, _smtpPort, false);
                await client.AuthenticateAsync(_smtpUser, _smtpPass);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                Console.WriteLine($"✅ PDF Report sent to {toEmail}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Send PDF Email error: " + ex.Message);
            }
        }
    }
}