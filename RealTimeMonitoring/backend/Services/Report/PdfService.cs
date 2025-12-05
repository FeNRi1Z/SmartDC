using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace backend.Services.Report
{
    public class PdfService
    {
        public async Task<byte[]> GeneratePdfAsync(string html, int chartCount)
        {
            using var playwright = await Playwright.CreateAsync();

            var browser = await playwright.Chromium.LaunchAsync(new()
            {
                Headless = true,
                Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
            });

            var page = await browser.NewPageAsync();

            page.Console += (_, msg) =>
            {
                Console.WriteLine($"[BROWSER {msg.Type}] {msg.Text}");
            };

            page.PageError += (_, error) =>
            {
                Console.WriteLine($"[PAGE ERROR] {error}");
            };

            // ใช้ Load เพราะไม่มี network request
            await page.SetContentAsync(html, new PageSetContentOptions
            {
                WaitUntil = WaitUntilState.Load,
                Timeout = 30000
            });

            Console.WriteLine($"HTML loaded. Waiting for {chartCount} charts...");

            if (chartCount == 0)
            {
                Console.WriteLine("No charts to render");
            }
            else
            {
                // รอสัก 500ms ให้ script รัน
                await Task.Delay(500);

                try
                {
                    await page.WaitForFunctionAsync(
                        $"() => {{ console.log('Checking: ' + (window.__chartsRendered || 0) + ' >= {chartCount}'); return window.__chartsRendered >= {chartCount}; }}",
                        new PageWaitForFunctionOptions { Timeout = 30000, PollingInterval = 100 }
                    );

                    Console.WriteLine($"✓ All {chartCount} charts rendered");
                }
                catch (TimeoutException)
                {
                    var rendered = await page.EvaluateAsync<int>("window.__chartsRendered || 0");
                    var configs = await page.EvaluateAsync<int>("window.__chartConfigs?.length || 0");
                    var echartsExists = await page.EvaluateAsync<bool>("typeof echarts !== 'undefined'");

                    Console.WriteLine($"❌ TIMEOUT: Expected {chartCount}, Rendered {rendered}, Configs {configs}");
                    Console.WriteLine($"ECharts loaded: {echartsExists}");

                    throw new Exception($"Chart timeout: {rendered}/{chartCount} charts rendered");
                }
            }

            var pdf = await page.PdfAsync(new()
            {
                Format = "A4",
                PrintBackground = true
            });

            await browser.CloseAsync();
            return pdf;
        }
    }
}
