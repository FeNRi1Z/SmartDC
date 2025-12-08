using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using backend.Services.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers.Report
{
    [Authorize]
    [ApiController]
    [Route("api/")]
    public class ReportController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly IReportService _reportService;
        private readonly IReportRenderService _reportRenderService;
        public ReportController(DataContext context, IReportService reportService, IReportRenderService reportRenderService)
        {
            _context = context;
            _reportService = reportService;
            _reportRenderService = reportRenderService;
        }

        [HttpGet("reports")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _reportService.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("reports/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _reportService.GetByIdAsync(id);

            if (result == null)
                return NotFound(new { message = "Report template not found" });

            return Ok(result);
        }

        [HttpPost("reports")]
        public async Task<IActionResult> Create([FromBody] CreateReportTemplateDto dto)
        {
            var created = await _reportService.CreateAsync(dto);
            return Ok(created);
        }

        [HttpPut("reports/{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReportTemplateDto dto)
        {
            var updated = await _reportService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound(new { message = "Report template not found" });

            return Ok(updated);
        }

        [HttpDelete("reports/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _reportService.DeleteAsync(id);

            if (!ok)
                return NotFound(new { message = "Report template not found" });

            return Ok();
        }

        [HttpPost("reports/{id:guid}/render")]
        public async Task<ActionResult<RenderedReportDto>> RenderReport(Guid id, [FromBody] RenderRequestDto req)
        {
            var template = await _context.ReportTemplate
                .FirstOrDefaultAsync(t => t.id == id);

            if (template == null)
                return NotFound("Template not found");

            // --- SAFE PARSE LAYOUT JSON ----
            List<ReportElement>? layout = null;

            try
            {
                object raw = template.layout_json!["elements"];
                layout = JsonSerializer.Deserialize<List<ReportElement>>(raw.ToString()!);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Invalid layout_json format", detail = ex.Message });
            }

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

                // Extract configuration
                string? sensorType = el.config.ContainsKey("sensorType")
                    ? el.config["sensorType"]?.ToString()
                    : null;

                switch (el.type)
                {
                    case "text":
                        result.Data["html"] = el.config.GetValueOrDefault("html");
                        result.Data["fontSize"] = el.config.GetValueOrDefault("fontSize");
                        result.Data["align"] = el.config.GetValueOrDefault("align");
                        break;

                    case "avg-sensor":
                        if (sensorType != null)
                        {
                            var avg = await _reportRenderService.GetAvgAsync(sensorType, req.Start, req.End);
                            if (avg != null)
                            {
                                result.Data["value"] = avg;
                                result.Data["sensorType"] = sensorType;
                            }
                            else
                            {
                                result.Data["value"] = 0;
                                result.Data["sensorType"] = sensorType;
                            }

                            // Pass config
                            result.Data["decimals"] = el.config.GetValueOrDefault("decimals", 2);
                            result.Data["showUnit"] = el.config.GetValueOrDefault("showUnit", true);
                        }
                        break;

                    case "minmax-sensor":
                        if (sensorType != null)
                        {
                            var mm = await _reportRenderService.GetMinMaxAsync(sensorType, req.Start, req.End);
                            if (mm.Min.HasValue || mm.Max.HasValue)
                            {
                                result.Data["min"] = mm.Min;
                                result.Data["max"] = mm.Max;
                                result.Data["sensorType"] = sensorType;
                            }
                            else
                            {
                                result.Data["min"] = 0;
                                result.Data["max"] = 0;
                                result.Data["sensorType"] = sensorType;
                            }

                            // Pass config from frontend
                            result.Data["decimals"] = el.config.GetValueOrDefault("decimals", 2);
                            result.Data["barColor"] = el.config.GetValueOrDefault("barColor", "#3b82f6");
                        }
                        break;

                    case "event-summary":
                        var summary = await _reportRenderService.GetEventSummaryAsync(req.Start, req.End);

                        if (summary != null && (summary.CriticalHigh > 0 || summary.CriticalLow > 0 || summary.Normal > 0 || summary.Anomaly > 0))
                        {
                            result.Data["summary"] = summary;
                        }
                        else
                        {
                            result.Data["summary"] = new EventSummaryResult
                            {
                                CriticalHigh = 0,
                                CriticalLow = 0,
                                Normal = 0,
                                Anomaly = 0
                            };
                        }

                        // Config สี
                        if (el.config.ContainsKey("colors"))
                            result.Data["colors"] = el.config["colors"];

                        break;

                    case "information-range":
                        {
                            string fmt = el.config.GetValueOrDefault("format", "full")?.ToString() ?? "full";
                            string align = el.config.GetValueOrDefault("align", "left")?.ToString() ?? "left";
                            int fontSize = el.config.GetValueOrDefault("fontSize", 14)!.GetInt32Safe(14);
                            string label = el.config.GetValueOrDefault("label", "")?.ToString() ?? "";

                            string formatted = _reportRenderService.FormatRange(req.Start, req.End, fmt);

                            result.Data["text"] = $"{label}: {formatted}";
                            result.Data["align"] = align;
                            result.Data["fontSize"] = fontSize;

                            break;
                        }

                    default:
                        result.Data["error"] = "Unknown element type";
                        break;
                }

                rendered.Elements.Add(result);
            }

            return Ok(rendered);
        }

        [HttpPost("reports/{id:guid}/pdf")]
        public async Task<IActionResult> GeneratePdf(Guid id, [FromBody] RenderRequestDto req, [FromServices] ReportHtmlRenderer htmlRenderer, [FromServices] PdfService pdfService)
        {
            // 1) Load rendered data (reuse logic)
            var rendered = await RenderReport(id, req);
            if (rendered.Result is NotFoundObjectResult) return rendered.Result;

            var body = (RenderedReportDto)((OkObjectResult)rendered.Result!).Value!;

            // 2) Convert to HTML
            var html = htmlRenderer.RenderHtml(body);
            int chartCount = body.Elements.Count(e => e.Type == "minmax-sensor");

            // 3) Convert HTML → PDF
            var pdfBytes = await pdfService.GeneratePdfAsync(html, chartCount);

            // 4) Return file
            return File(pdfBytes, "application/pdf", $"{body.ReportName}.pdf");
        }

        [HttpPost("reports/{id:guid}/test-send-mail")]
        public async Task<IActionResult> TestSendReportMail(Guid id, [FromBody] TestSendReportMailDto req, [FromServices] ReportHtmlRenderer htmlRenderer, [FromServices] PdfService pdfService, [FromServices] EmailService emailService)
        {
            // 1) Render report (reuse logic เดิม)
            var renderedResult = await RenderReport(id, new RenderRequestDto
            {
                Start = req.Start,
                End = req.End
            });

            if (renderedResult.Result is NotFoundObjectResult)
                return NotFound("Report template not found");

            if (renderedResult.Result is BadRequestObjectResult badReq)
                return BadRequest(badReq.Value);

            var body = (RenderedReportDto)((OkObjectResult)renderedResult.Result!).Value!;

            // ✅ กันกรณีไม่มีข้อมูลเลย
            if (body.Elements == null || body.Elements.Count == 0)
                return BadRequest("No report elements found");

            // 2) Convert to HTML
            var html = htmlRenderer.RenderHtml(body);
            int chartCount = body.Elements.Count(e => e.Type == "minmax-sensor");

            // 3) Convert HTML → PDF
            var pdfBytes = await pdfService.GeneratePdfAsync(html, chartCount);

            // 4) Send Mail
            await emailService.SendPdfReportAsync(req.Email, body.ReportName, req.Start, req.End, pdfBytes);

            return Ok(new
            {
                message = "✅ Test report email sent successfully",
                reportName = body.ReportName,
                to = req.Email
            });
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