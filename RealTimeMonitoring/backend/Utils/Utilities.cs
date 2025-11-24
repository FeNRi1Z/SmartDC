using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace backend.Utils
{
    public static class Utilities
    {
        public static string CapitalizeFirst(this string str)
        {
            if (string.IsNullOrEmpty(str)) return str;
            return char.ToUpper(str[0]) + str.Substring(1);
        }

        public static float? GetFloat(Dictionary<string, object>? dict, string key)
        {
            if (dict == null) return null;
            if (!dict.ContainsKey(key)) return null;

            var val = dict[key];

            if (val is JsonElement je)
            {
                if (je.ValueKind == JsonValueKind.Number && je.TryGetSingle(out float f))
                    return f;
                if (je.ValueKind == JsonValueKind.String && float.TryParse(je.GetString(), out f))
                    return f;
            }
            else if (val is float f1)
                return f1;
            else if (val is double d1)
                return (float)d1;
            else if (val is int i1)
                return i1;

            return null;
        }

        public static int? GetInt(Dictionary<string, object>? dict, string key)
        {
            if (dict == null || !dict.ContainsKey(key)) return null;

            var val = dict[key];

            if (val is JsonElement je)
            {
                if (je.ValueKind == JsonValueKind.Number && je.TryGetInt32(out int i))
                    return i;
                if (je.ValueKind == JsonValueKind.String && int.TryParse(je.GetString(), out i))
                    return i;
            }
            else if (val is int i1)
                return i1;

            return null;
        }

        public static string FormatAnomalyMessage(SensorEventDto dto)
        {
            return
$@"‼️[ANOMALY DETECTED]‼️
Eqpt: {dto.equipmentName} ({dto.equipmentType})
Sensor: {dto.sensorName} ({dto.sensorType})
Room: {dto.room} (Floor {dto.floor})
Time: {dto.timestamp:yyyy-MM-dd HH:mm:ss}";
        }
    }
}