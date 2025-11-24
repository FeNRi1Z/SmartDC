using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace backend.Controllers.Sensor
{
    [ApiController]
    [Route("api/admin/")]
    public class SensorAdminController : ControllerBase
    {
        private readonly ISensorEventService _sensorEventService;
        private readonly DataContext _context;
        private readonly IHubContext<SensorEventHub> _hub;

        public SensorAdminController(ISensorEventService sensorEventService, DataContext context, IHubContext<SensorEventHub> hub)
        {
            _sensorEventService = sensorEventService;
            _context = context;
            _hub = hub;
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

        [HttpPost("events/backfill-all")]
        public async Task<IActionResult> BackfillAll(Guid? sensorId = null, DateTime? start = null, DateTime? end = null, bool clearExisting = false)
        {
            await _sensorEventService.BackfillThresholdEventsAsync(sensorId, start, end, clearExisting);

            await _sensorEventService.BackfillAnomalyEventsAsync(sensorId, start, end, clearExisting);

            var eventsQuery = _context.SensorEvents
                                    .AsNoTracking()
                                    .Include(e => e.event_type_)
                                    .Include(e => e.sensor_)
                                        .ThenInclude(s => s!.sensor_type_)
                                    .Include(e => e.sensor_)
                                        .ThenInclude(s => s!.equipment_)
                                            .ThenInclude(eq => eq!.room_)
                                    .Include(e => e.sensor_)
                                        .ThenInclude(s => s!.equipment_)
                                            .ThenInclude(eq => eq!.equipment_type_)
                                    .AsQueryable();

            // ✅ filter by sensor
            if (sensorId.HasValue)
                eventsQuery = eventsQuery.Where(e => e.sensor_id == sensorId.Value);

            // ✅ filter by time range
            if (start.HasValue)
                eventsQuery = eventsQuery.Where(e => e.timestamp >= start.Value);

            if (end.HasValue)
                eventsQuery = eventsQuery.Where(e => e.timestamp <= end.Value);

            // ✅ get ordered result
            var events = await eventsQuery
                .OrderBy(e => e.timestamp)
                .Select(e => new SensorEventDto
                {
                    id = e.id,
                    eventType = e.event_type_!.type_name,
                    room = e.sensor_!.equipment_!.room_!.room_name,
                    floor = e.sensor_!.equipment_!.room_!.floor,
                    equipmentType = e.sensor_!.equipment_!.equipment_type_!.type_name,
                    equipmentName = e.sensor_!.equipment_!.equipment_name,
                    sensorType = e.sensor_!.sensor_type_!.type_name,
                    sensorName = e.sensor_!.sensor_name,
                    suggestion = e.suggestion ?? "",
                    timestamp = e.timestamp
                })
                .ToListAsync();

            foreach (var ev in events)
            {
                await _hub.Clients.All.SendAsync("event-created", ev);
                await Task.Delay(50);
            }

            return Ok(new
            {
                message = "Backfill completed + realtime replay",
                newEventTotal = events.Count
            });
        }
    }
}