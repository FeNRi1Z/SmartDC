using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers.Sensor
{
    [ApiController]
    [Route("api/admin/")]
    public class SensorAdminController : ControllerBase
    {
        private readonly ISensorEventService _sensorEventService;

        public SensorAdminController(ISensorEventService sensorEventService)
        {
            _sensorEventService = sensorEventService;
        }

        [HttpPost("events/threshold/backfill")]
        public async Task<IActionResult> BackfillThresholdEvents(Guid? sensorId = null, DateTime? start = null, DateTime? end = null, bool clearExisting = false)
        {
            var created = await _sensorEventService.BackfillThresholdEventsAsync(sensorId, start, end, clearExisting);

            return Ok(new
            {
                message = "Threshold backfill completed.",
                eventsCreated = created
            });
        }

        [HttpPost("events/anomaly/backfill")]
        public async Task<IActionResult> BackfillAnomalyEvents(Guid? sensorId = null, DateTime? start = null, DateTime? end = null, bool clearExisting = false)
        {
            var result = await _sensorEventService.BackfillAnomalyEventsAsync(
                sensorId, start, end, clearExisting);

            return Ok(result);
        }
    }
}