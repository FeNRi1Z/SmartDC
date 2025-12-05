using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.SignalR;
using System.Text.Json;

namespace backend.Services.LLM
{
    public class AnomalySuggestionWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public AnomalySuggestionWorker(IServiceScopeFactory scopeFactory)
        {
            Console.WriteLine("✅ LLM Worker Constructed");
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("✅ AnomalySuggestionWorker STARTED");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessPendingSuggestions(stoppingToken);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[LLM Worker Error] {ex}");
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        private async Task ProcessPendingSuggestions(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DataContext>();
            var llm = scope.ServiceProvider.GetRequiredService<OpenRouterService>();
            var hub = scope.ServiceProvider.GetRequiredService<IHubContext<SensorEventHub>>();

            Console.WriteLine("⬇️ Fetching Pending... Events");
            var pendingEvents = await db.SensorEvents
                .AsNoTracking()
                .Include(e => e.sensor_)
                    .ThenInclude(s => s!.sensor_type_)
                .Where(e => e.suggestion == "PENDING...")
                .OrderBy(e => e.timestamp)
                .Take(10)
                .ToListAsync(ct);

            Console.WriteLine("✅ " + "Found " + pendingEvents.Count() + " Pending... Events");
            if (!pendingEvents.Any())
                return;

            var eventIds = pendingEvents.Select(e => e.id).ToList();

            Console.WriteLine("⬇️ Fetching CUSUM Windows");
            var windows = await db.SensorAnomalyWindows
                .AsNoTracking()
                .Where(w => eventIds.Contains(w.anomaly_event_id))
                .OrderBy(w => w.timestamp)
                .ToListAsync(ct);

            var windowsMap = windows
                .GroupBy(x => x.anomaly_event_id)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var ev in pendingEvents)
            {
                if (!windowsMap.TryGetValue(ev.id, out var evWindows) || evWindows.Count == 0)
                {
                    // update แบบ minimal
                    await UpdateSuggestion(db, ev.id, "NO DATA", ct);
                    continue;
                }

                var ctx = new AnomalyPromptContext
                {
                    sensor_name = ev.sensor_?.sensor_name ?? "Unknown",
                    sensor_type = ev.sensor_?.sensor_type_?.type_name ?? "Unknown",
                    baseline_mean = evWindows[0].baseline_mean,
                    baseline_sigma = evWindows[0].baseline_sigma,
                    ucl = evWindows[0].ucl,
                    lcl = evWindows[0].lcl,
                    cusum_uc_peak = evWindows.Max(x => x.uc_value),
                    cusum_lc_peak = evWindows.Min(x => x.lc_value),
                    first_values = evWindows.Take(5).Select(x => x.value).ToList(),
                    last_values = evWindows.TakeLast(5).Select(x => x.value).ToList()
                };

                string prompt = evWindows.Count < 10
                    ? AnomalyPromptBuilder.BuildInsufficientData(ctx)
                    : AnomalyPromptBuilder.Build(ctx);

                // ✅ ป้องกัน LLM ค้างนานเกิน
                string raw = await AskWithTimeout(llm, prompt, 20, ct);
                string cleanJson = FixToValidJson(raw);

                await UpdateSuggestion(db, ev.id, cleanJson, ct);

                await hub.Clients.All.SendAsync("event-updated", new
                {
                    id = ev.id,
                    suggestion = cleanJson
                });
            }
        }

        private async Task<string> AskWithTimeout(OpenRouterService llm, string prompt, int seconds, CancellationToken ct)
        {
            var askTask = llm.AskAsync(prompt);
            var delayTask = Task.Delay(TimeSpan.FromSeconds(seconds), ct);

            var finished = await Task.WhenAny(askTask, delayTask);

            if (finished == askTask)
                return await askTask;

            return "LLM TIMEOUT";
        }

        private async Task UpdateSuggestion(DataContext db, Guid id, string text, CancellationToken ct)
        {
            await db.SensorEvents
                .Where(e => e.id == id)
                .ExecuteUpdateAsync(x => x.SetProperty(p => p.suggestion, text), ct);
        }

        private static string FixToValidJson(string input)
        {
            // ลบ markdown ```json ... ```
            input = input.Trim();
            if (input.StartsWith("```"))
            {
                int first = input.IndexOf('{');
                int last = input.LastIndexOf('}');
                if (first >= 0 && last >= 0)
                    input = input.Substring(first, last - first + 1);
            }

            // Trim whitespace
            input = input.Trim();

            // Try parse
            try
            {
                using var doc = JsonDocument.Parse(input);
                return input; // valid
            }
            catch
            {
                // ถ้า parse ไม่ได้ → wrap เป็น JSON error
                return "{\"title\":\"Invalid JSON from LLM\",\"summary\":\"LLM returned malformed JSON.\",\"possible_causes\":[],\"impact\":\"\",\"severity\":\"Low\",\"actions_immediate\":[],\"actions_preventive\":[],\"confidence\":\"Low\",\"data_quality\":\"Invalid JSON received.\"}";
            }
        }
    }
}
