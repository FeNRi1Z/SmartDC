using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Renci.SshNet;

namespace backend.Services.SShService
{
    public class SShService : ISShService
    {

        // (ในคลาส SShService.cs)

        public async Task<ServiceResponse<string>> ExecuteSShCommand(string host, string username, string password, string description, string interfaceName)
        {
            var res = new ServiceResponse<string>();

            try
            {
                // 1. (แก้ CS1998) ใช้ await Task.Run เพื่อย้ายงานที่ "บล็อก" (เช่น I/O)
                //    ไปรันบน Background Thread ทำให้ API ของคุณไม่ค้าง
                await Task.Run(() =>
                {
                    // 2. ย้าย client เข้ามาใน using() เพื่อการันตีว่า Disconnect เสมอ
                    //    แม้ว่าจะเกิด Error (ทำให้เราลบ finally บล็อกได้)
                    using (var client = new SshClient(host, username, password))
                    {
                        Console.WriteLine($"Connecting to {host}");
                        client.Connect();
                        Console.WriteLine("Connected");

                        using (var stream = client.CreateShellStream("vt100", 80, 24, 800, 600, 1024))
                        {
                            // (แนะนำ) ปรับ Regex ให้อ่านง่ายขึ้น: [>#] ตามด้วย space 0 หรือ 1 ตัว
                            var promptRegex = new Regex(@"[>#]\s?$");

                            Console.WriteLine("Disabling paging (teminal length 0)");
                            stream.WriteLine("terminal length 0");
                            WaitForPrompt(stream, promptRegex);

                            Console.WriteLine("Enter Configuration Mode");
                            stream.WriteLine("conf t");
                            WaitForPrompt(stream, promptRegex);

                            Console.WriteLine($"Configuration interface {interfaceName}");
                            stream.WriteLine($"int {interfaceName}");
                            WaitForPrompt(stream, promptRegex);

                            Console.WriteLine($"Setting description to : {description}");
                            stream.WriteLine($"description {description}");
                            WaitForPrompt(stream, promptRegex);

                            Console.WriteLine("Exiting configuration mode");
                            stream.WriteLine("end");
                            WaitForPrompt(stream, promptRegex);

                            Console.WriteLine("Saving configuration");
                            stream.WriteLine("write memory");
                            WaitForPrompt(stream, promptRegex, TimeSpan.FromSeconds(30));

                            Console.WriteLine("Configuration updated and saved successfully!");
                        }
                    } // client.Disconnect() จะถูกเรียกอัตโนมัติตรงนี้
                });

                // 3. ถ้า Task.Run ทำงานสำเร็จ (ไม่โยน Exception)
                res.Data = "Configuration updated and saved successfully!";
                res.Success = true;
            }
            catch (Exception ex)
            {
                // 4. ถ้า Task.Run ล้มเหลว (โยน Exception)
                Console.WriteLine($"An error occured: {ex.Message}");
                res.Success = false;
                res.Message = ex.Message;
                res.Data = string.Empty; // (แก้ CS8600 - Nullable warning)
            }

            // 5. (แก้ CS0161) คืนค่า res กลับไป "เสมอ"
            //    ไม่ว่าจะสำเร็จ (try) หรือล้มเหลว (catch)
            return res;
        }

        // ... ฟังก์ชัน WaitForPrompt (เหมือนเดิม) ...
        private string WaitForPrompt(ShellStream stream, Regex promptRegex, TimeSpan? timeout = null)
        {
            timeout ??= TimeSpan.FromSeconds(10); // Default 10-second timeout

            string output = stream.Expect(promptRegex, timeout.Value);

            if (output == null)
            {
                throw new Exception($"Timeout waiting for prompt. Last output: {stream.Read()}");
            }

            return output;
        }

    }
}
