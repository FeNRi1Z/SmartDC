using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace backend.Services.Report
{
    public class ReportHtmlRenderer
    {
        private readonly string _echartsScript;

        public ReportHtmlRenderer(IWebHostEnvironment env)
        {
            // อ่าน ECharts script ตอน startup
            var echartsPath = Path.Combine(env.WebRootPath, "echarts.min.js");
            _echartsScript = File.ReadAllText(echartsPath);
        }

        public string RenderHtml(RenderedReportDto dto)
        {
            var sb = new StringBuilder();

            sb.Append(@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='utf-8'>
  <style>
    body { 
      position: relative; 
      width: 794px; 
      height: 1123px; 
      margin: 0;
      font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
    }
    .element { 
      position: absolute; 
      overflow: hidden; 
      box-sizing: border-box;
    }
    .text-content { 
      width: 100%; 
      height: 100%; 
    }
    .avg-sensor-box {
      width: 100%;
      height: 100%;
      display: flex;
      flex-direction: column;
      justify-content: center;
      align-items: center;
      padding: 12px;
      box-sizing: border-box;
    }
    .avg-sensor-label {
      font-size: 14px;
      font-weight: 600;
      color: #333;
      margin-bottom: 8px;
    }
    .avg-sensor-value {
      font-size: 28px;
      font-weight: 700;
      color: #000;
    }
    .pie-wrapper {
      display: flex;
      justify-content: center;
      align-items: center;
    }
    .pie-inner {
      width: 90%;
      height: 90%;
      aspect-ratio: 1 / 1 !important; /* Fix circle */
    }
  </style>
</head>
<body>
");
            // Render Elements
            foreach (var el in dto.Elements)
                sb.Append(RenderElement(el));

            // Inline ECharts script
            sb.Append("<script>");
            sb.Append(_echartsScript);
            sb.Append("</script>");

            sb.Append(@"
<script>
// Initialize immediately after ECharts loads
window.__chartsRendered = 0;
window.__chartConfigs = window.__chartConfigs || [];

console.log('ECharts version:', echarts.version);
console.log('Total chart configs:', window.__chartConfigs.length);

// Helper function to get unit
function getUnit(sensorType) {
  switch(sensorType) {
    case 'Temp.': return '°C';
    case 'Humid.': return '%RH';
    case 'Power': return 'W.';
    default: return '';
  }
}

function initCharts() {
    console.log(""Initializing charts..."");

    if (!window.echarts) {
        console.error(""ECharts not available!"");
        return;
    }

    if (!window.__chartConfigs || window.__chartConfigs.length === 0) {
        console.log(""No charts to render"");
        window.__chartsRendered = 0;
        return;
    }

    for (var i = 0; i < window.__chartConfigs.length; i++) {
        var cfg = window.__chartConfigs[i];
        console.log(""Rendering chart "" + (i+1) + ""/"" + window.__chartConfigs.length + "": "", cfg.id);

        var el = document.getElementById(cfg.id);
        if (!el) {
            console.error(""Element not found:"", cfg.id);
            continue;
        }

        try {
            var chart = echarts.init(el);

            // ============ PIE ============
            if (cfg.type === ""pie"") {
                console.log(""→ Rendering PIE chart: "", cfg.id);

                chart.setOption({
                    animation: false,
                    tooltip: { trigger: ""item"" },
                    legend: { top: 0, left: ""center"" },

                    series: [{
                        type: ""pie"",
                        radius: ""60%"",

                        label: {
                            show: true,
                            fontSize: 12,
                            formatter: function(p) {
                                return p.name + ""\n"" + p.percent + ""%"" + ""\n("" + p.value + "")"";
                            }
                        },

                        data: cfg.data.map(function(d) {
                            return {
                                value: d.value,
                                name: d.name,
                                itemStyle: { color: d.color }
                            };
                        })
                    }]
                });

                window.__chartsRendered++;
                continue;
            }

            // ============ BAR ============
            console.log(""→ Rendering BAR chart:"", cfg.id);

            var unit = getUnit(cfg.sensorType);

            chart.setOption({
                animation: false,
                tooltip: { trigger: ""axis"" },
                legend: { top: 0, data: [cfg.sensorType] },
                grid: { left: 50, right: 20, top: 40, bottom: 30 },
                xAxis: { type: ""category"", data: [""Min"", ""Max""] },
                yAxis: {
                    type: ""value"",
                    name: unit,
                    nameLocation: ""end"",
                    nameGap: 10,
                    axisLabel: {
                        formatter: function(v) {
                            return Number(v).toFixed(cfg.decimals);
                        }
                    }
                },
                series: [{
                    name: cfg.sensorType,
                    type: ""bar"",
                    data: [cfg.min, cfg.max],
                    itemStyle: { color: cfg.barColor || ""#3b82f6"" },
                    label: {
                        show: true,
                        position: ""top"",
                        formatter: function(p) {
                            return Number(p.value).toFixed(cfg.decimals);
                        }
                    }
                }]
            });

            window.__chartsRendered++;

        } catch (e) {
            console.error(""Chart render error:"", e);
        }
    }

    console.log(""Charts finished. Rendered:"", window.__chartsRendered);
}

// Run immediately since ECharts is already loaded inline
initCharts();
</script>
</body>
</html>
");
            return sb.ToString();
        }

        private string RenderElement(RenderedElementDto el)
        {
            // ===================== TEXT ELEMENT =====================
            if (el.Type == "text")
            {
                var fontSize = el.Data!.ContainsKey("fontSize") ? el.Data["fontSize"] : 14;
                var align = el.Data.ContainsKey("align") ? el.Data["align"] : "left";
                var html = el.Data.ContainsKey("html") ? el.Data["html"] : "";

                return $@"
<div class='element' style='left:{el.X}px; top:{el.Y}px; width:{el.Width}px; height:{el.Height}px;'>
   <div class='text-content' style='font-size:{fontSize}px; text-align:{align};'>
      {html}
   </div>
</div>";
            }

            // ===================== AVG SENSOR ELEMENT =====================
            if (el.Type == "avg-sensor")
            {
                var value = el.Data!.ContainsKey("value") ? el.Data["value"] : "N/A";
                var sensorType = el.Data.ContainsKey("sensorType") ? el.Data["sensorType"]?.ToString() : "Sensor";
                var unit = GetUnit(sensorType!);

                return $@"
<div class='element' style='left:{el.X}px; top:{el.Y}px; width:{el.Width}px; height:{el.Height}px;'>
    <div class='avg-sensor-box'>
        <div class='avg-sensor-label'>Avg {sensorType} Value</div>
        <div class='avg-sensor-value'>{value} {unit}</div>
    </div>
</div>";
            }

            // ===================== MIN-MAX SENSOR (ECHART) =====================
            if (el.Type == "minmax-sensor")
            {
                var chartId = $"chart_{Guid.NewGuid().ToString("N")}";
                var min = el.Data!.ContainsKey("min") ? el.Data["min"] : 0;
                var max = el.Data!.ContainsKey("max") ? el.Data["max"] : 0;
                var sensorType = el.Data.ContainsKey("sensorType") ? el.Data["sensorType"]?.ToString() : "Temp.";
                var decimals = el.Data.ContainsKey("decimals") ? el.Data["decimals"] : 2;
                var barColor = el.Data.ContainsKey("barColor") ? el.Data["barColor"]?.ToString() : "#3b82f6";

                return $@"
<div id='{chartId}' class='element'
    style='left:{el.X}px; top:{el.Y}px; width:{el.Width}px; height:{el.Height}px;'>
</div>

<script>
window.__chartConfigs = window.__chartConfigs || [];
window.__chartConfigs.push({{
    id: '{chartId}',
    min: {min},
    max: {max},
    sensorType: '{sensorType}',
    decimals: {decimals},
    barColor: '{barColor}'
}});
</script>
";
            }

            if (el.Type == "event-summary")
            {
                string chartId = "chart_" + el.Id;

                dynamic summary = el.Data!["summary"]!;
                Dictionary<string, string>? colors = null;

                if (el.Data.TryGetValue("colors", out var rawColors) && rawColors != null)
                    colors = JsonSerializer.Deserialize<Dictionary<string, string>>(rawColors.ToString()!)!;

                string cHigh = colors?.GetValueOrDefault("CriticalHigh", "#ef4444")!;
                string cLow = colors?.GetValueOrDefault("CriticalLow", "#f97316")!;
                string cNormal = colors?.GetValueOrDefault("Normal", "#22c55e")!;
                string cAnom = colors?.GetValueOrDefault("Anomaly", "#a855f7")!;

                return $@"
<div class='element pie-wrapper'
     style='left:{el.X}px; top:{el.Y}px; width:{el.Width}px; height:{el.Height}px;'>

    <div id='{chartId}' class='pie-inner'></div>
</div>

<script>
window.__chartConfigs = window.__chartConfigs || [];

window.__chartConfigs.push({{
    id: '{chartId}',
    type: 'pie',
    data: [
      {{ name:'Critical High', value:{summary.CriticalHigh}, color:'{cHigh}' }},
      {{ name:'Critical Low',  value:{summary.CriticalLow},  color:'{cLow}' }},
      {{ name:'Normal',        value:{summary.Normal},       color:'{cNormal}' }},
      {{ name:'Anomaly',       value:{summary.Anomaly},      color:'{cAnom}' }}
    ]
}});
</script>
";
            }

            if (el.Type == "information-range")
            {
                string text = el.Data?.GetValueOrDefault("text")?.ToString() ?? "";
                string align = el.Data?.GetValueOrDefault("align")?.ToString() ?? "left";
                int fontSize = Convert.ToInt32(el.Data?.GetValueOrDefault("fontSize") ?? 14);

                return $@"
<div class='element'
     style='left:{el.X}px; top:{el.Y}px; width:{el.Width}px; height:{el.Height}px;
            display:flex; align-items:center; justify-content:{CssAlign(align)};
            font-size:{fontSize}px; color:#333; font-weight:500;'>
    {text}
</div>";
            }

            return "";
        }

        private string GetUnit(string sensorType)
        {
            return sensorType switch
            {
                "Temp." => "°C",
                "Humid." => "%RH",
                "Power" => "W.",
                _ => ""
            };
        }

        private string CssAlign(string al) => al switch
        {
            "right" => "flex-end",
            "center" => "center",
            _ => "flex-start"
        };
    }
}