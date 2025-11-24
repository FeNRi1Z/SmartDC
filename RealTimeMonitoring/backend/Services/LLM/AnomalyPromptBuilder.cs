using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Services.LLM
{
    public static class AnomalyPromptBuilder
    {
        // =========================
        // PROMPT FOR NORMAL CASE
        // (Enough Data)
        // =========================
        public static string Build(AnomalyPromptContext ctx)
        {
            var sb = new StringBuilder();

            sb.AppendLine("You are an expert data center AI specialized in real-time sensor anomaly analysis.");
            sb.AppendLine("Your task is to analyze anomaly data and generate a structured, professional incident report.");
            sb.AppendLine("Use a clear, technical tone. Avoid speculation. Be factual.");

            sb.AppendLine();
            sb.AppendLine("=== SENSOR CONTEXT ===");
            sb.AppendLine($"Sensor Name: {ctx.sensor_name}");
            sb.AppendLine($"Sensor Type: {ctx.sensor_type}");
            sb.AppendLine($"Baseline Mean: {ctx.baseline_mean}");
            sb.AppendLine($"Baseline Sigma: {ctx.baseline_sigma}");
            sb.AppendLine($"UCL: {ctx.ucl}");
            sb.AppendLine($"LCL: {ctx.lcl}");
            sb.AppendLine($"CUSUM UC Peak: {ctx.cusum_uc_peak}");
            sb.AppendLine($"CUSUM LC Peak: {ctx.cusum_lc_peak}");

            sb.AppendLine();
            sb.AppendLine("Recent Values (First 5):");
            sb.AppendLine(string.Join(", ", ctx.first_values));

            sb.AppendLine("Recent Values (Last 5):");
            sb.AppendLine(string.Join(", ", ctx.last_values));

            sb.AppendLine();
            sb.AppendLine("=== RESPONSE FORMAT (STRICT) ===");
            sb.AppendLine("Title:");
            sb.AppendLine("<short, clear anomaly title>");

            sb.AppendLine();
            sb.AppendLine("Summary:");
            sb.AppendLine("<2–3 sentences summarizing what happened and why it matters>");

            sb.AppendLine();
            sb.AppendLine("Possible Causes:");
            sb.AppendLine("- <cause 1 with short explanation>");
            sb.AppendLine("- <cause 2 with short explanation>");
            sb.AppendLine("- <cause 3 if applicable>");

            sb.AppendLine();
            sb.AppendLine("Impact Analysis:");
            sb.AppendLine("<describe potential risks to system, hardware, safety, or service>");

            sb.AppendLine();
            sb.AppendLine("Severity Level:");
            sb.AppendLine("<Low | Medium | High | Critical>");

            sb.AppendLine();
            sb.AppendLine("Recommended Actions (Immediate):");
            sb.AppendLine("- <step 1>");
            sb.AppendLine("- <step 2>");
            sb.AppendLine("- <step 3>");

            sb.AppendLine();
            sb.AppendLine("Recommended Actions (Preventive):");
            sb.AppendLine("- <long-term improvement 1>");
            sb.AppendLine("- <monitoring or policy recommendation>");

            sb.AppendLine();
            sb.AppendLine("Confidence Level:");
            sb.AppendLine("<High | Medium | Low>");

            sb.AppendLine();
            sb.AppendLine("Data Quality Assessment:");
            sb.AppendLine("<brief comment on completeness and reliability of data>");

            sb.AppendLine();
            sb.AppendLine("=== END OF RESPONSE ===");

            return sb.ToString();
        }

        // =========================
        // PROMPT FOR LIMITED DATA
        // (Insufficient Data)
        // =========================
        public static string BuildInsufficientData(AnomalyPromptContext ctx)
        {
            var sb = new StringBuilder();

            sb.AppendLine("You are an expert data center AI analyzing sensor anomalies.");
            sb.AppendLine("The data provided is LIMITED and INCOMPLETE.");
            sb.AppendLine("You MUST be conservative and avoid speculation.");
            sb.AppendLine("Use cautious language such as 'may indicate' or 'could be related'.");

            sb.AppendLine();
            sb.AppendLine("=== SENSOR CONTEXT ===");
            sb.AppendLine($"Sensor Name: {ctx.sensor_name}");
            sb.AppendLine($"Sensor Type: {ctx.sensor_type}");
            sb.AppendLine($"Baseline Mean: {ctx.baseline_mean}");
            sb.AppendLine($"Baseline Sigma: {ctx.baseline_sigma}");
            sb.AppendLine($"UCL: {ctx.ucl}");
            sb.AppendLine($"LCL: {ctx.lcl}");

            sb.AppendLine();
            sb.AppendLine("Recent Values (Limited):");
            sb.AppendLine(string.Join(", ", ctx.first_values));

            sb.AppendLine();
            sb.AppendLine("=== RESPONSE FORMAT (STRICT) ===");
            sb.AppendLine("Title:");
            sb.AppendLine("<short, clear anomaly title>");

            sb.AppendLine();
            sb.AppendLine("Summary:");
            sb.AppendLine("<2–3 sentences summarizing what happened and why it matters>");

            sb.AppendLine();
            sb.AppendLine("Possible Causes:");
            sb.AppendLine("- <cause 1 with short explanation>");
            sb.AppendLine("- <cause 2 with short explanation>");
            sb.AppendLine("- <cause 3 if applicable>");

            sb.AppendLine();
            sb.AppendLine("Impact Analysis:");
            sb.AppendLine("<describe potential risks to system, hardware, safety, or service>");

            sb.AppendLine();
            sb.AppendLine("Severity Level:");
            sb.AppendLine("<Low | Medium | High | Critical>");

            sb.AppendLine();
            sb.AppendLine("Recommended Actions (Immediate):");
            sb.AppendLine("- <step 1>");
            sb.AppendLine("- <step 2>");
            sb.AppendLine("- <step 3>");

            sb.AppendLine();
            sb.AppendLine("Recommended Actions (Preventive):");
            sb.AppendLine("- <long-term improvement 1>");
            sb.AppendLine("- <monitoring or policy recommendation>");

            sb.AppendLine();
            sb.AppendLine("Confidence Level:");
            sb.AppendLine("<High | Medium | Low>");

            sb.AppendLine();
            sb.AppendLine("Data Quality Assessment:");
            sb.AppendLine("<brief comment on completeness and reliability of data>");

            sb.AppendLine();
            sb.AppendLine("=== END OF RESPONSE ===");

            return sb.ToString();
        }
    }
}
