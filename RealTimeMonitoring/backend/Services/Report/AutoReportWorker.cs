using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using backend.Services.Reports;

namespace backend.Services.Report
{
    public class AutoReportWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public AutoReportWorker(IServiceScopeFactory scopeFactory)
        {
            Console.WriteLine("✅ AutoReportWorker Constructed");
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("✅ AutoReportWorker STARTED");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessAutoReports(stoppingToken);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("[AUTO REPORT ERROR] " + ex);
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // ✅ เช็คทุก 1 นาที
            }
        }

        private async Task ProcessAutoReports(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<DataContext>();
            var email = scope.ServiceProvider.GetRequiredService<EmailService>();
            var htmlRenderer = scope.ServiceProvider.GetRequiredService<ReportHtmlRenderer>();
            var pdfService = scope.ServiceProvider.GetRequiredService<PdfService>();
            var reportRender = scope.ServiceProvider.GetRequiredService<IReportRenderService>();

            var schedules = await db.ReportSchedules
                .Include(x => x.report_)
                .Include(x => x.user_)
                .ToListAsync(ct);

            var grouped = schedules
                .GroupBy(x => new { ReportId = x.report_!.id, x.schedule });

            foreach (var group in grouped)
            {
                var scheduleMinutes = group.Key.schedule;
                var first = group.First();

                var shouldSend = !first.last_sent_at.HasValue || (DateTime.Now - first.last_sent_at.Value).TotalMinutes >= scheduleMinutes;

                if (!shouldSend) continue;

                Console.WriteLine($"📄 Generating report: {first.report_!.report_name}");

                // ✅ สร้างช่วงเวลาอัตโนมัติ
                var req = new RenderRequestDto
                {
                    Start = DateTime.Now.AddMinutes(-scheduleMinutes),
                    End = DateTime.Now
                };

                // ✅ Load Template JSON
                var template = first.report_;

                var raw = template.layout_json!["elements"];
                var layout = JsonSerializer.Deserialize<List<ReportElement>>(raw.ToString()!);

                var rendered = new RenderedReportDto
                {
                    ReportName = template.report_name,
                    Elements = new()
                };

                foreach (var el in layout!)
                {
                    var result = new RenderedElementDto
                    {
                        Id = el.id,
                        Type = el.type,
                        X = el.x,
                        Y = el.y,
                        Width = el.width,
                        Height = el.height,
                        Data = new()
                    };

                    string? sensorType =
                        el.config.ContainsKey("sensorType")
                            ? el.config["sensorType"]?.ToString()
                            : null;

                    if (el.type == "avg-sensor" && sensorType != null)
                    {
                        var avg = await reportRender.GetAvgAsync(sensorType, req.Start, req.End);
                        result.Data["value"] = avg;
                    }

                    rendered.Elements.Add(result);
                }

                var html = htmlRenderer.RenderHtml(rendered);
                var pdfBytes = await pdfService.GeneratePdfAsync(html, 0);

                foreach (var r in group)
                {
                    if (r.user_ != null && !string.IsNullOrWhiteSpace(r.user_.email))
                    {
                        await email.SendPdfReportAsync(
                            r.user_.email,
                            rendered.ReportName,
                            req.Start,
                            req.End,
                            pdfBytes
                        );
                    }

                    r.last_sent_at = DateTime.Now;
                }
            }

            await db.SaveChangesAsync(ct);
        }
    }

    public static class JsonExtensions
    {
        public static int GetInt32Safe(this object obj, int fallback = 0)
        {
            try
            {
                if (obj is JsonElement el && el.ValueKind == JsonValueKind.Number)
                    return el.GetInt32();
                return Convert.ToInt32(obj);
            }
            catch { return fallback; }
        }
    }

    public class ReportElement
    {
        public string id { get; set; } = "";
        public string type { get; set; } = "";
        public int x { get; set; }
        public int y { get; set; }
        public int width { get; set; }
        public int height { get; set; }

        public Dictionary<string, object?> config { get; set; } = new();
    }
}