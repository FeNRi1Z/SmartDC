using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using backend.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/line")]
    public class LineWebhookController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly LineService _lineService;

        public LineWebhookController(DataContext context, LineService lineService)
        {
            _lineService = lineService;
            _context = context;
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook([FromBody] JsonElement body)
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

                string lineUserId =
                    evt.TryGetProperty("source", out var src) &&
                    src.TryGetProperty("userId", out var uid)
                        ? uid.GetString() ?? ""
                        : "";

                if (string.IsNullOrWhiteSpace(text) ||
                    string.IsNullOrWhiteSpace(replyToken) ||
                    string.IsNullOrWhiteSpace(lineUserId))
                    continue;

                if (text.StartsWith("/register"))
                {
                    await HandleRegisterCommand(text, lineUserId, replyToken);
                }
            }

            return Ok();
        }
        private async Task HandleRegisterCommand(string text, string lineUserId, string replyToken)
        {
            var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 3)
            {
                await _lineService.ReplyAsync(replyToken, "⚠️ Format: /register email password");
                return;
            }

            string email = parts[1];
            string password = parts[2];

            var user = await _context.Users.FirstOrDefaultAsync(u => u.email == email);

            if (user == null)
            {
                await _lineService.ReplyAsync(replyToken, "❌ Invalid email or password");
                return;
            }

            if (!VerifyPasswordHash(password, user.password_hash, user.password_salt))
            {
                await _lineService.ReplyAsync(replyToken, "❌ Invalid password");
                return;
            }

            user.line_oa_id = lineUserId;
            user.updated_at = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);

            await _context.SaveChangesAsync();

            await _lineService.ReplyAsync(replyToken, "✅ Register success!");
        }

        private bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var hmac = new System.Security.Cryptography.HMACSHA512(passwordSalt))
            {
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return computedHash.SequenceEqual(passwordHash);
            }
        }
    }
}
