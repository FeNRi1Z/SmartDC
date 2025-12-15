using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Sockets; // เพิ่ม: สำหรับ Telnet
using System.Text;        // เพิ่ม: สำหรับ Encoding ข้อความ

namespace backend.Services.WorkerService
{
    public class WorkerService : BackgroundService
    {
        private readonly ILogger<WorkerService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHubContext<ChatHub> _hubContext;
        
        public WorkerService(ILogger<WorkerService> logger, IServiceProvider serviceProvider, IHttpClientFactory httpClientFactory, IHubContext<ChatHub> hubContext)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _httpClientFactory = httpClientFactory;
            _hubContext = hubContext;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running ...");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<DataContext>();
                        var _emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                        
                        _logger.LogInformation("Finding Task ...");
                        var eventInProgress = await dbContext.SelfServiceEvents
                            .Where(e => e.status == EventStatus.InProgress && e.to_package_.service_type_.type_name == "Bandwidth")
                            .Include(e => e.rack_)
                                .ThenInclude(r => r.user_)
                            .Include(e => e.from_package_)
                                .ThenInclude(p => p.service_type_)
                            .Include(e => e.to_package_)
                                .ThenInclude(p => p.service_type_)
                            .ToListAsync();

                        if (eventInProgress.Any())
                        {
                            _logger.LogInformation("Found {count} pending tasks", eventInProgress.Count);
                            foreach (var ev in eventInProgress)
                            {
                                _logger.LogInformation("Processing Event Id: {eventId}", ev.id);

                                // --- ส่วนที่แก้ไข: เริ่มต้นการส่งคำสั่งผ่าน Telnet ---
                                bool isSuccess = false;
                                try 
                                {
                                    // การตั้งค่าการเชื่อมต่อ (ควรดึง Port จาก DB ถ้า Router แต่ละตัวใช้ Port ไม่เหมือนกัน)
                                    string eveNgIp = "10.168.101.100";
                                    int routerConsolePort = 32770; // Port Console ของ Router ใน EVE-NG

                                    using (TcpClient client = new TcpClient())
                                    {
                                        _logger.LogInformation("Connecting Telnet to {ip}:{port}...", eveNgIp, routerConsolePort);
                                        // เชื่อมต่อ
                                        await client.ConnectAsync(eveNgIp, routerConsolePort);

                                        using (NetworkStream stream = client.GetStream())
                                        {
                                            // ฟังก์ชันช่วยส่งคำสั่งและรอ
                                            async Task SendCommand(string cmd)
                                            {
                                                byte[] data = Encoding.ASCII.GetBytes(cmd + "\r\n");
                                                await stream.WriteAsync(data, 0, data.Length);
                                                await Task.Delay(500); // หน่วงเวลาเล็กน้อยเพื่อให้ Router ประมวลผลทัน
                                            }

                                            // ส่งชุดคำสั่ง Cisco
                                            await SendCommand(""); // เคาะ Enter 1 ครั้งเพื่อปลุก Terminal
                                            await SendCommand("enable");
                                            await SendCommand("configure terminal");
                                            await SendCommand("interface Ethernet0/0");
                                            
                                            // สร้างคำสั่ง Description ตาม Logic เดิมของคุณ
                                            string desc = $"Now using package: {ev.to_package_.package_name} with value {ev.to_package_.value} {ev.to_package_.service_type_!.unit}";
                                            await SendCommand($"description {desc}");
                                            
                                            await SendCommand("end");
                                            await SendCommand("write memory"); // บันทึกค่าลง Router
                                            
                                            _logger.LogInformation("Telnet commands sent successfully for Event Id: {eventId}", ev.id);
                                            isSuccess = true;
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError(ex, "Telnet failed for Event Id: {eventId}", ev.id);
                                    isSuccess = false;
                                }
                                // --- จบส่วนที่แก้ไข ---

                                // ดึงข้อมูล Email ลูกค้า
                                var clientEmail = await dbContext.ClientEmails
                                    .FirstOrDefaultAsync(c => c.user_.id == ev.rack_.user_.id && c.is_selected == true);

                                // ตรวจสอบผลลัพธ์ (ใช้ตัวแปร isSuccess แทน response.IsSuccessStatusCode เดิม)
                                if (isSuccess)
                                {
                                    ev.status = EventStatus.Success;
                                    ev.timestamp = DateTime.Now;
                                    ev.is_read = false;
                                    await dbContext.SaveChangesAsync();
                                    
                                    _logger.LogInformation("Event Id: {eventId} completed successfully", ev.id);
                                    
                                    // Logic การส่ง Email กรณีสำเร็จ (เหมือนเดิม)
                                    if (ev.from_package_ == null)
                                    {
                                        if (clientEmail != null)
                                        {
                                            var subject = $"Congratulations! your request to change package at rack {ev.rack_.rack_name} is successful";
                                            var body = $"Dear {ev.rack_.user_!.email},\n\n" +
                                                       $"Your request to change your {ev.to_package_.service_type_.type_name} package at rack {ev.rack_.rack_name} has been proceed.\n\n" +
                                                       $"Details of your request:\n" +
                                                       $"You are asking to change package to {ev.to_package_!.package_name} with value {ev.to_package_!.value} {ev.to_package_!.service_type_!.unit}.\n\n" +
                                                       $"Now the status of your request is {ev.status}." +
                                                       $"You can use this package from now on.\n\n";
                                            await _emailService.SendEmailAsync(new SendEmailRequest(clientEmail.email, subject, body));
                                            _logger.LogInformation("Success email sent to {email}", clientEmail.email);
                                            await _hubContext.Clients.All.SendAsync("StatusUpdated");
                                            await _hubContext.Clients.All.SendAsync("RackUpdated");
                                        }
                                    }
                                    else
                                    {
                                        if (clientEmail != null)
                                        {
                                            var subject = $"Congratulations! your request to change package at rack {ev.rack_.rack_name} is successful";
                                            var body = $"Dear {ev.rack_.user_!.email},\n\n" +
                                                       $"Your request to change your {ev.to_package_.service_type_.type_name} package at rack {ev.rack_.rack_name} has been proceed.\n\n" +
                                                       $"Details of your request:\n" +
                                                       $"You are asking to change package from {ev.from_package_?.package_name} with value {ev.from_package_?.value} {ev.from_package_?.service_type_?.unit}" +
                                                       $" to {ev.to_package_!.package_name} with value {ev.to_package_!.value} {ev.to_package_!.service_type_!.unit}.\n\n" +
                                                       $"Now the status of your request is {ev.status}." +
                                                       $"You can use this package from now on.\n\n";
                                            await _emailService.SendEmailAsync(new SendEmailRequest(clientEmail.email, subject, body));
                                            _logger.LogInformation("Success email sent to {email}", clientEmail.email);
                                            await _hubContext.Clients.All.SendAsync("StatusUpdated");
                                            await _hubContext.Clients.All.SendAsync("RackUpdated");
                                        }
                                    }
                                }
                                else // กรณีไม่สำเร็จ (Telnet error หรืออื่นๆ)
                                {
                                    ev.status = EventStatus.Unsuccess;
                                    ev.timestamp = DateTime.Now;
                                    ev.is_read = false;
                                    await dbContext.SaveChangesAsync();
                                    
                                    var dbRackPackage = await dbContext.RackPackages
                                        .FirstOrDefaultAsync(rp => rp.rack_id == ev.rack_.id && rp.packages_id == ev.to_package_.id);
                                    
                                    _logger.LogWarning("Event Id: {eventId} failed to complete", ev.id);
                                    
                                    // Revert Package Logic (เหมือนเดิม)
                                    if (dbRackPackage != null)
                                    {
                                        _logger.LogInformation("Reverting package change for RackPackage Id: {rackPackageId}", dbRackPackage.id);
                                        if (ev.from_package_ != null)
                                        {
                                            dbRackPackage.packages_id = ev.from_package_.id;
                                        }
                                        else
                                        {
                                            dbContext.RackPackages.Remove(dbRackPackage);
                                        }
                                        await dbContext.SaveChangesAsync();
                                        
                                        if (clientEmail != null)
                                        {
                                            var subject = $"Unfortunately, your request to change package at rack {ev.rack_.rack_name} was not successful";
                                            var body = $"Dear {ev.rack_.user_!.email},\n\n" +
                                                       $"Your request to change your {ev.to_package_.service_type_.type_name} package at rack {ev.rack_.rack_name} has been proceed.\n\n" +
                                                       $"But we are sorry to infrom that your request could not be completed successfully.\n\n"+
                                                       $"Details of your request:\n" +
                                                       $"You are asking to change package from {ev.from_package_?.package_name} with value {ev.from_package_?.value} {ev.from_package_?.service_type_?.unit}" +
                                                       $" to {ev.to_package_!.package_name} with value {ev.to_package_!.value} {ev.to_package_!.service_type_!.unit}.\n\n" +
                                                       $"Now the status of your request is {ev.status}." +
                                                       $"You can contact support for further assistance.\n\n";
                                            await _emailService.SendEmailAsync(new SendEmailRequest(clientEmail.email, subject, body));
                                            _logger.LogInformation("Failure email sent to {email}", clientEmail.email);
                                            await _hubContext.Clients.All.SendAsync("StatusUpdated");
                                            await _hubContext.Clients.All.SendAsync("RackUpdated");
                                        }
                                    }
                                    else
                                    {
                                        // กรณี dbRackPackage เป็น null แต่ต้องส่งเมลแจ้ง (copy logic เดิมมา)
                                        if (clientEmail != null)
                                        {
                                            var subject = $"Unfortunately, your request to change package at rack {ev.rack_.rack_name} was not successful";
                                            var body = $"Dear {ev.rack_.user_!.email},\n\n" +
                                                       $"Your request to change your {ev.to_package_.service_type_.type_name} package at rack {ev.rack_.rack_name} has been proceed.\n\n" +
                                                       $"But we are sorry to infrom that your request could not be completed successfully.\n\n"+
                                                       $"Details of your request:\n" +
                                                       $"You are asking to change package from {ev.from_package_?.package_name} with value {ev.from_package_?.value} {ev.from_package_?.service_type_?.unit}" +
                                                       $" to {ev.to_package_!.package_name} with value {ev.to_package_!.value} {ev.to_package_!.service_type_!.unit}.\n\n" +
                                                       $"Now the status of your request is {ev.status}." +
                                                       $"You can contact support for further assistance.\n\n";
                                            await _emailService.SendEmailAsync(new SendEmailRequest(clientEmail.email, subject, body));
                                            _logger.LogInformation("Failure email sent to {email}", clientEmail.email);
                                            await _hubContext.Clients.All.SendAsync("StatusUpdated");
                                            await _hubContext.Clients.All.SendAsync("RackUpdated");
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            _logger.LogInformation("No pending tasks found");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while processing tasks");
                }
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}