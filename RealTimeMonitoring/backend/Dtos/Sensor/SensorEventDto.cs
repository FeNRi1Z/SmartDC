using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class SensorEventDto
    {
        public Guid id { get; set; }
        public string eventType { get; set; } = "";
        public string room { get; set; } = "";
        public string equipmentType { get; set; } = "";
        public string equipmentName { get; set; } = "";
        public string sensorType { get; set; } = "";
        public string sensorName { get; set; } = "";
        public string suggestion { get; set; } = "";
        public string floor { get; set; } = "";
        public DateTime timestamp { get; set; }
    }
}