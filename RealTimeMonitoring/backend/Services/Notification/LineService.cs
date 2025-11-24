using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace backend.Services.Notification
{
    public class LineService
    {
        private readonly string _token = Environment.GetEnvironmentVariable("CHANNEL_ACCESS_TOKEN") ?? "";

        // =================== ของเดิม (ห้ามลบ) ===================

        public async Task ReplyAsync(string replyToken, string message)
        {
            using var client = new HttpClient();

            var body = new
            {
                replyToken = replyToken,
                messages = new[]
                {
                    new { type = "text", text = message }
                }
            };

            var json = JsonSerializer.Serialize(body);

            var req = new HttpRequestMessage(HttpMethod.Post, "https://api.line.me/v2/bot/message/reply");
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            req.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var res = await client.SendAsync(req);
            var respText = await res.Content.ReadAsStringAsync();

            Console.WriteLine($"[LINE Reply] {res.StatusCode} : {respText}");
        }

        public async Task PushAsync(string userId, string message)
        {
            using var client = new HttpClient();

            var body = new
            {
                to = userId,
                messages = new[]
                {
                    new { type = "text", text = message }
                }
            };

            var json = JsonSerializer.Serialize(body);

            var req = new HttpRequestMessage(HttpMethod.Post, "https://api.line.me/v2/bot/message/push");
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            req.Content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.SendAsync(req);
        }

        public async Task SendAnomalyAlert(string userId, SensorEventDto dto)
        {
            string message = Utilities.FormatAnomalyMessage(dto);

            await PushAsync(userId, message);
        }
    }
}