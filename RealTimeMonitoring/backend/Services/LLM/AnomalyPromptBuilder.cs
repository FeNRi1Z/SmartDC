using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Services.LLM
{
    public class AnomalyPromptBuilder
    {
        public static string Build(AnomalyPromptContext c)
        {
            var sb = new StringBuilder();

            sb.AppendLine("An anomaly event was detected in a data center sensor.");
            sb.AppendLine();

            sb.AppendLine($"Sensor: {c.sensor_name}");
            sb.AppendLine($"Type: {c.sensor_type}");
            sb.AppendLine();

            sb.AppendLine("Statistical summary:");
            sb.AppendLine($"- baseline mean: {c.baseline_mean}");
            sb.AppendLine($"- baseline sigma: {c.baseline_sigma}");
            sb.AppendLine($"- UCL: {c.ucl}");
            sb.AppendLine($"- LCL: {c.lcl}");
            sb.AppendLine($"- peak UC: {c.cusum_uc_peak}");
            sb.AppendLine($"- peak LC: {c.cusum_lc_peak}");
            sb.AppendLine();

            sb.AppendLine("Raw trend (first → last):");
            sb.AppendLine("First: " + string.Join(", ", c.first_values));
            sb.AppendLine("Last: " + string.Join(", ", c.last_values));
            sb.AppendLine();

            sb.AppendLine("Provide engineering root cause analysis and operational suggestion.");

            return sb.ToString();
        }

        public static string BuildInsufficientData(AnomalyPromptContext c)
        {
            var sb = new StringBuilder();

            sb.AppendLine("An anomaly was detected in a data center sensor.");
            sb.AppendLine();

            sb.AppendLine($"Sensor: {c.sensor_name}");
            sb.AppendLine($"Type: {c.sensor_type}");
            sb.AppendLine();

            sb.AppendLine("⚠ Data Limitation Notice:");
            sb.AppendLine("The time window data is incomplete or insufficient for full statistical trend analysis.");
            sb.AppendLine("However, partial system metrics are available.");
            sb.AppendLine();

            sb.AppendLine("Partial statistical hints:");
            sb.AppendLine($"- baseline mean (approx): {c.baseline_mean}");
            sb.AppendLine($"- baseline sigma (approx): {c.baseline_sigma}");
            sb.AppendLine($"- UCL (approx): {c.ucl}");
            sb.AppendLine($"- LCL (approx): {c.lcl}");
            sb.AppendLine();

            if (c.first_values != null && c.first_values.Any())
                sb.AppendLine("Partial raw signal (early window): " + string.Join(", ", c.first_values));

            if (c.last_values != null && c.last_values.Any())
                sb.AppendLine("Partial raw signal (late window): " + string.Join(", ", c.last_values));

            sb.AppendLine();
            sb.AppendLine("Task for you:");
            sb.AppendLine("- Infer probable root causes based on partial evidence");
            sb.AppendLine("- Provide conservative operational actions");
            sb.AppendLine("- Clearly mark any low-confidence assumptions");

            return sb.ToString();
        }

    }
}