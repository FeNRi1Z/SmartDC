using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace backend.Services.LLM
{
    public class OpenRouterService
    {
        private readonly HttpClient _http;

        public OpenRouterService(HttpClient http)
        {
            _http = http;
        }

        public async Task<string> AskAsync(string prompt)
        {
            var request = new
            {
                model = "deepseek/deepseek-chat",
                messages = new[]
                {
                    new { role = "system", content = "You are a data center anomaly analysis assistant." },
                    new { role = "user", content = prompt },
                },
                max_tokens = 2000
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer",
                    Environment.GetEnvironmentVariable("OPENROUTER_API_KEY"));

            _http.DefaultRequestHeaders.Remove("HTTP-Referer");
            _http.DefaultRequestHeaders.Remove("X-Title");

            _http.DefaultRequestHeaders.Add("HTTP-Referer", "https://smartdc.local");
            _http.DefaultRequestHeaders.Add("X-Title", "SmartDC");


            var res = await _http.PostAsync("https://openrouter.ai/api/v1/chat/completions", content);
            var body = await res.Content.ReadAsStringAsync();

            if (!res.IsSuccessStatusCode)
            {
                Console.WriteLine("❌ LLM API FAILED: " + body);
            }
            Console.WriteLine("📦 LLM Raw Response: " + body);

            using var doc = JsonDocument.Parse(body);
            var msg = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return msg ?? "";
        }
    }
}