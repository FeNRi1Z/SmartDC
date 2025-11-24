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

    }
}