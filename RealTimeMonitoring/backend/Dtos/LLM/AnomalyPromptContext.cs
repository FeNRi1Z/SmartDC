using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.LLM
{
    public class AnomalyPromptContext
    {
        public string sensor_name { get; set; } = String.Empty;
        public string sensor_type { get; set; } = String.Empty;

        public float baseline_mean { get; set; }
        public float baseline_sigma { get; set; }
        public float ucl { get; set; }
        public float lcl { get; set; }

        public float cusum_uc_peak { get; set; }
        public float cusum_lc_peak { get; set; }

        public List<float> first_values { get; set; } = new();
        public List<float> last_values { get; set; } = new();
    }
}