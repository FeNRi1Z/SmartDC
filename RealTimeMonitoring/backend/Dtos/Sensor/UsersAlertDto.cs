using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class UsersAlertDto
    {
        public Guid id { get; set; }
        public string username { get; set; } = "";
        public string name { get; set; } = "";
        public string email { get; set; } = "";
        public string line_oa_id { get; set; } = "";
        public string telegram_id { get; set; } = "";
        public List<Guid> sensorTypes { get; set; } = new();
    }
}