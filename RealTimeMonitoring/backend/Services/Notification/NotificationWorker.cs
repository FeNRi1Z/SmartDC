using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Notification
{
    public class NotificationWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public NotificationWorker(IServiceScopeFactory scopeFactory)
        {
            Console.WriteLine("✅ Notification Worker Constructed");
            _scopeFactory = scopeFactory;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("✅ NotificationWorker STARTED");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessNotifications(stoppingToken);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[NOTI WORKER ERROR] {ex}");
                }

                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
        }

        private async Task ProcessNotifications(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DataContext>();
            var mail = scope.ServiceProvider.GetRequiredService<EmailService>();
            var line = scope.ServiceProvider.GetRequiredService<LineService>();
            var telegram = scope.ServiceProvider.GetRequiredService<TelegramService>();

            Console.WriteLine("⬇️ Fetching Not sent Notification Events");
            var events = await db.SensorEvents
                .Include(e => e.event_type_)
                .Include(e => e.sensor_)
                    .ThenInclude(s => s!.sensor_type_)
                .Include(e => e.sensor_)
                    .ThenInclude(s => s!.equipment_)
                        .ThenInclude(eq => eq!.room_)
                .Include(e => e.sensor_)
                    .ThenInclude(s => s!.equipment_)
                        .ThenInclude(eq => eq!.equipment_type_)
                .Where(e =>
                    e.event_type_!.type_name == "Anomaly" &&
                    e.notification_sent == false)
                .OrderBy(e => e.timestamp)
                .Take(5)
                .Select(e => new
                {
                    Event = e,
                    Dto = new SensorEventDto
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
                    }
                })
                .ToListAsync(ct);

            foreach (var item in events)
            {
                var ev = item.Event;
                var dto = item.Dto;

                var users = await db.AlertUsers
                    .Include(a => a.user_)
                    .Include(a => a.sensor_type_)
                    .Where(a => a.sensor_type_!.id == ev.sensor_!.sensor_type_!.id)
                    .ToListAsync(ct);

                foreach (var u in users)
                {
                    var user = u.user_;
                    if (user == null) continue;

                    // EMAIL
                    if (!string.IsNullOrWhiteSpace(user.email))
                    {
                        await mail.SendAnomalyAlert(user.email, dto);
                    }

                    // LINE OA
                    if (!string.IsNullOrWhiteSpace(user.line_oa_id))
                    {
                        await line.SendAnomalyAlert(user.line_oa_id, dto);
                    }

                    // Telgram
                    if (!string.IsNullOrWhiteSpace(u.user_?.telegram_id))
                    {
                        await telegram.PushAnomalyAsync(u.user_.telegram_id, dto);
                    }
                }

                // mark as sent
                ev.notification_sent = true;
            }

            await db.SaveChangesAsync(ct);
        }
    }
}