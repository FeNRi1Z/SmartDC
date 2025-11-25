using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers.Sensor
{
    [ApiController]
    [Route("api/webhook")]
    public class NotificationWebhookController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly LineService _line;
        private readonly TelegramService _telegram;

        public NotificationWebhookController(
            DataContext context,
            LineService line,
            TelegramService telegram)
        {
            _context = context;
            _line = line;
            _telegram = telegram;
        }

        // ===============================
        // LINE WEBHOOK
        // ===============================
        [HttpPost("line")]
        public async Task<IActionResult> LineWebhook([FromBody] JsonElement body)
        {
            if (!body.TryGetProperty("events", out var eventsElement))
                return Ok();

            foreach (var evt in eventsElement.EnumerateArray())
            {
                string text =
                    evt.TryGetProperty("message", out var msg) &&
                    msg.TryGetProperty("text", out var txt)
                        ? txt.GetString() ?? ""
                        : "";

                string replyToken =
                    evt.TryGetProperty("replyToken", out var rt)
                        ? rt.GetString() ?? ""
                        : "";

                string userId =
                    evt.TryGetProperty("source", out var src) &&
                    src.TryGetProperty("userId", out var uid)
                        ? uid.GetString() ?? ""
                        : "";

                if (string.IsNullOrWhiteSpace(text) ||
                    string.IsNullOrWhiteSpace(replyToken) ||
                    string.IsNullOrWhiteSpace(userId))
                    continue;

                if (text.StartsWith("/register"))
                {
                    await HandleRegisterLine(text, userId, replyToken);
                }
            }

            return Ok();
        }

        // ===============================
        // TELEGRAM WEBHOOK
        // ===============================
        [HttpPost("telegram")]
        public async Task<IActionResult> TelegramWebhook([FromBody] JsonElement body)
        {
            try
            {
                var message = body.GetProperty("message");

                var text = message.GetProperty("text").GetString();
                var chatId = message.GetProperty("chat").GetProperty("id").GetInt64().ToString();

                if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(chatId))
                    return Ok();

                if (text.StartsWith("/register"))
                {
                    await HandleRegisterTelegram(text, chatId);
                }

                return Ok();
            }
            catch
            {
                return Ok();
            }
        }

        // ===============================
        // Shared Register Logic (LINE)
        // ===============================
        private async Task HandleRegisterLine(string text, string lineUserId, string replyToken)
        {
            var (email, password) = ParseRegister(text);
            if (email == null)
            {
                await _line.ReplyAsync(replyToken, "⚠️ Format: /register email password");
                return;
            }

            var user = await ValidateUser(email ?? "", password ?? "", replyToken, isLine: true);
            if (user == null) return;

            user.line_oa_id = lineUserId;
            user.updated_at = DateTime.Now;
            await _context.SaveChangesAsync();

            await _line.ReplyAsync(replyToken, "✅ LINE linked successfully!");
        }

        // ===============================
        // Shared Register Logic (TELEGRAM)
        // ===============================
        private async Task HandleRegisterTelegram(string text, string chatId)
        {
            var (email, password) = ParseRegister(text);
            if (email == null)
            {
                await _telegram.ReplyAsync(chatId, "⚠️ Format: /register email password");
                return;
            }

            var user = await ValidateUser(email ?? "", password ?? "", chatId, isLine: false);
            if (user == null) return;

            user.telegram_id = chatId;
            user.updated_at = DateTime.Now;
            await _context.SaveChangesAsync();

            await _telegram.ReplyAsync(chatId, "✅ Telegram linked successfully!");
        }

        // ===============================
        // Helpers
        // ===============================
        private (string? email, string? password) ParseRegister(string text)
        {
            var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3) return (null, null);
            return (parts[1], parts[2]);
        }

        private async Task<backend.Models.Users?> ValidateUser(string email, string password, string replyTo, bool isLine)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.email == email);

            if (user == null)
            {
                if (isLine)
                    await _line.ReplyAsync(replyTo, "❌ Invalid email");
                else
                    await _telegram.ReplyAsync(replyTo, "❌ Invalid email");

                return null;
            }

            if (!VerifyPasswordHash(password, user.password_hash, user.password_salt))
            {
                if (isLine)
                    await _line.ReplyAsync(replyTo, "❌ Invalid password");
                else
                    await _telegram.ReplyAsync(replyTo, "❌ Invalid password");

                return null;
            }

            return user;
        }

        private bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using var hmac = new System.Security.Cryptography.HMACSHA512(passwordSalt);
            var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return computedHash.SequenceEqual(passwordHash);
        }
    }
}