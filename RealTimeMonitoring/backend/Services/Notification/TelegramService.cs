using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace backend.Services.Notification
{
    public class TelegramService
    {
        private readonly string _token = Environment.GetEnvironmentVariable("TELEGRAM_ACCESS_TOKEN") ?? "";

        public async Task ReplyAsync(string chatId, string message)
        {
            using var client = new HttpClient();

            var url = $"https://api.telegram.org/bot{_token}/sendMessage";

            var body = new
            {
                chat_id = chatId,
                text = message
            };

            var json = JsonSerializer.Serialize(body);

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var res = await client.PostAsync(url, content);

            var result = await res.Content.ReadAsStringAsync();
            Console.WriteLine($"[TELEGRAM Token] {_token}");
            Console.WriteLine($"[TELEGRAM] {res.StatusCode} : {result}");
        }

        public async Task PushAnomalyAsync(string chatId, SensorEventDto dto)
        {
            string text = Utilities.FormatAnomalyMessage(dto);
            await ReplyAsync(chatId, text);
        }
    }
}