using System.Text;

namespace backend.Services.LLM
{
    public static class AnomalyPromptBuilder
    {
        public static string Build(AnomalyPromptContext ctx)
        {
            return BuildInternal(ctx, limited: false);
        }

        public static string BuildInsufficientData(AnomalyPromptContext ctx)
        {
            return BuildInternal(ctx, limited: true);
        }

        private static string BuildInternal(AnomalyPromptContext ctx, bool limited)
        {
            var sb = new StringBuilder();

            sb.AppendLine("You are an expert data center AI specialized in real-time sensor anomaly analysis.");
            sb.AppendLine("Your task is to analyze anomaly data and generate a structured, professional incident report and output STRICT JSON ONLY.");
            sb.AppendLine("Use a clear, technical tone. Avoid speculation. Be factual.");
            sb.AppendLine("Do NOT include explanation, markdown, or text outside JSON.");
            sb.AppendLine("User will parse your response with JSON.parse().");
            sb.AppendLine("RETURN ONLY VALID JSON.");

            if (limited)
            {
                sb.AppendLine("Data is incomplete. Use cautious wording such as 'may' or 'could'.");
            }

            sb.AppendLine();
            sb.AppendLine("===== CONTEXT =====");
            sb.AppendLine($"sensor_name: {ctx.sensor_name}");
            sb.AppendLine($"sensor_type: {ctx.sensor_type}");
            sb.AppendLine($"baseline_mean: {ctx.baseline_mean}");
            sb.AppendLine($"baseline_sigma: {ctx.baseline_sigma}");
            sb.AppendLine($"ucl: {ctx.ucl}");
            sb.AppendLine($"lcl: {ctx.lcl}");
            sb.AppendLine($"cusum_uc_peak: {ctx.cusum_uc_peak}");
            sb.AppendLine($"cusum_lc_peak: {ctx.cusum_lc_peak}");

            sb.AppendLine("5 first_values: [" + string.Join(", ", ctx.first_values) + "]");
            sb.AppendLine("5 last_values: [" + string.Join(", ", ctx.last_values) + "]");

            sb.AppendLine();
            sb.AppendLine("===== JSON FORMAT (STRICT) =====");
            sb.AppendLine(@"{
  ""title"": ""short title"",
  ""summary"": ""2-3 sentence summary"",
  ""possible_causes"": [""cause1"", ""cause2"", ""cause3""],
  ""impact"": ""impact analysis"",
  ""severity"": ""Low | Medium | High | Critical"",
  ""actions_immediate"": [""step1"", ""step2"", ""step3""],
  ""actions_preventive"": [""step1"", ""step2"", ""step3""],
  ""confidence"": ""Low | Medium | High"",
  ""data_quality"": ""brief comment on completeness and reliability of data""
}");
            sb.AppendLine();
            sb.AppendLine("OUTPUT STRICT JSON ONLY — NO EXTRA TEXT.");

            return sb.ToString();
        }
    }
}