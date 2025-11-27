using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Npgsql;

namespace backend.Repositories.Sensor
{
    public class SensorRepository : ISensorRepository
    {
        private readonly DataContext _context;
        public SensorRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LookupDto>> GetEquipmentTypesAsync()
        {
            return await _context.EquipmentTypes
                   .AsNoTracking()
                   .Select(x => new LookupDto
                   {
                       id = x.id,
                       name = x.type_name
                   })
                   .OrderBy(x => x.name)
                   .ToListAsync();
        }
        public async Task<IEnumerable<GetEquipments>> GetEquipmentsAsync()
        {
            return await _context.Equipments
                    .AsNoTracking()
                    .Include(e => e.equipment_type_)
                    .Include(e => e.room_)
                    .Where(e => e.deleted_at == null)
                    .OrderByDescending(e => e.updated_at)
                    .Select(e => new GetEquipments
                    {
                        id = e.id,
                        equipment_name = e.equipment_name,
                        equipment_type = e.equipment_type_ != null ? e.equipment_type_.type_name : "Unknown",
                        room = e.room_ != null ? e.room_.room_name : "N/A",
                        floor = e.room_ != null ? e.room_.floor : "-",
                        status = e.status.ToString().CapitalizeFirst(),
                        ip_address = e.ip_address,
                        unit_id = e.unit_id ?? String.Empty,
                    })
                    .ToListAsync();
        }
        public async Task<Equipments?> GetEquipmentByIdAsync(Guid id)
        {
            return await _context.Equipments
                .Include(e => e.equipment_type_)
                .Include(e => e.room_)
                .Include(e => e.sensors_.Where(s => s.deleted_at == null))
                    .ThenInclude(s => s.sensor_type_)
                .FirstOrDefaultAsync(e => e.id == id && e.deleted_at == null);
        }
        public async Task AddEquipmentAsync(Equipments equipment)
        {
            await _context.Equipments.AddAsync(equipment);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateEquipmentAsync(Equipments equipment)
        {
            _context.Equipments.Update(equipment);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateSensorAsync(Sensors sensor)
        {
            _context.Sensors.Update(sensor);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<LookupDto>> GetSensorTypesAsync()
        {
            return await _context.SensorTypes
                .AsNoTracking()
                .Select(x => new LookupDto
                {
                    id = x.id,
                    name = x.type_name,
                    more_data = x.data_unit
                })
                .OrderBy(x => x.name)
                .ToListAsync();
        }
        public async Task<Sensors?> GetSensorByIdAsync(Guid id)
        {
            return await _context.Sensors
                .FirstOrDefaultAsync(s => s.id == id && s.deleted_at == null);
        }
        public async Task<EquipmentTypes?> GetEquipmentTypeByIdAsync(Guid id)
        {
            return await _context.EquipmentTypes.FindAsync(id);
        }
        public async Task<SensorTypes?> GetSensorTypeByIdAsync(Guid id)
        {
            return await _context.SensorTypes.FindAsync(id);
        }

        // Event
        public async Task<List<SensorEventDto>> GetSensorEventsAsync()
        {
            return await _context.SensorEvents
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
                .OrderByDescending(e => e.timestamp)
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
        }
        public async Task<List<CusumPlotDto>> GetCusumPlotAsync(Guid eventId)
        {
            return await _context.SensorAnomalyWindows
                .AsNoTracking()
                .Where(w => w.anomaly_event_id == eventId)
                .OrderBy(w => w.timestamp)
                .Select(w => new CusumPlotDto
                {
                    timestamp = w.timestamp,
                    value = w.value,
                    bucket_value = (float)w.bucket_value!,
                    uc = w.uc_value,
                    lc = w.lc_value,
                    baseline_mean = w.baseline_mean,
                    ucl = w.ucl,
                    lcl = w.lcl
                })
                .ToListAsync();
        }

        // Monitoring
        public async Task<List<SensorHistoryPointDto>> GetSensorHistoryAsync(Guid id, SensorHistoryQueryDto dto)
        {
            var sql = @"
        SELECT 
            time_bucket(@bucket::interval, timestamp) AS bucket_time,
            AVG(value) AS avg_value
        FROM ""SensorData""
        WHERE sensor_id = @sensorId
          AND timestamp BETWEEN @start AND @end
        GROUP BY bucket_time
        ORDER BY bucket_time ASC;
    ";

            var result = new List<SensorHistoryPointDto>();

            using (var conn = _context.Database.GetDbConnection())
            {
                await conn.OpenAsync();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;

                    cmd.Parameters.Add(new NpgsqlParameter("bucket", dto.bucket));
                    cmd.Parameters.Add(new NpgsqlParameter("sensorId", id));
                    cmd.Parameters.Add(new NpgsqlParameter("start", dto.start));
                    cmd.Parameters.Add(new NpgsqlParameter("end", dto.end));

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            result.Add(new SensorHistoryPointDto
                            {
                                timestamp = reader.GetDateTime(0),
                                value = (float)Math.Round(reader.GetDouble(1), 2)
                            });
                        }
                    }
                }
            }

            return result;
        }

        // Alert
        public async Task<List<UsersAlertDto>> GetUsersAlertAsync()
        {
            var result = await _context.Users
                .Where(u => u.role == UserRole.admin)
                .Select(u => new UsersAlertDto
                {
                    id = u.id,
                    username = u.username,
                    name = u.first_name + " " + u.last_name,
                    email = u.email,
                    line_oa_id = u.line_oa_id,
                    telegram_id = u.telegram_id,
                    sensorTypes = _context.AlertUsers
                        .Where(a => a.user_!.id == u.id)
                        .Select(a => a.sensor_type_!.id)
                        .ToList()
                })
                .ToListAsync();

            return result;
        }
        public async Task UpdateUsersAlertAsync(List<UpdateUserAlertDto> dtoList)
        {
            foreach (var dto in dtoList)
            {
                var newTypes = dto.sensorTypes ?? new List<Guid>();

                var existing = await _context.AlertUsers
                    .Where(a => a.user_id == dto.userId)
                    .ToListAsync();

                var existingIds = existing
                    .Select(x => x.sensor_type_id)
                    .ToList();

                // delete removed ones
                var toDelete = existing
                    .Where(x => !newTypes.Contains(x.sensor_type_id))
                    .ToList();

                if (toDelete.Any())
                    _context.AlertUsers.RemoveRange(toDelete);

                // insert new ones
                var toAdd = newTypes
                    .Where(id => !existingIds.Contains(id))
                    .ToList();

                foreach (var sensorTypeId in toAdd)
                {
                    _context.AlertUsers.Add(new AlertUser
                    {
                        id = Guid.NewGuid(),
                        user_id = dto.userId,
                        sensor_type_id = sensorTypeId,
                        created_at = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

    }
}