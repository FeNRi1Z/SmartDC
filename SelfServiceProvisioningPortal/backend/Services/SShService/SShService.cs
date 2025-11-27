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

        public async Task<ServiceResponse<string>> ExecuteSShCommand(SshCommandRequest request)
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
                    using (var client = new SshClient(request.Host, request.Username, request.Password))
                    {
                        Console.WriteLine($"Connecting to {request.Host}");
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

                            Console.WriteLine($"Configuration interface {request.InterfaceName}");
                            stream.WriteLine($"interface {request.InterfaceName}");
                            WaitForPrompt(stream, promptRegex);

                            Console.WriteLine($"Setting description to : {request.Description}");
                            stream.WriteLine($"description {request.Description}");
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

            // ใช้ StringBuilder เพื่อเก็บข้อความที่ Router ส่งมาเรื่อยๆ
            var outputBuffer = new System.Text.StringBuilder();
            var sw = System.Diagnostics.Stopwatch.StartNew();

            while (sw.Elapsed < timeout.Value)
            {
                // ตรวจสอบว่ามีข้อมูลใหม่ใน stream หรือไม่
                if (stream.DataAvailable)
                {
                    string data = stream.Read(); // อ่านข้อมูลใหม่
                    outputBuffer.Append(data);   // ต่อเข้า buffer

                    // --- นี่คือ DEBUG Line ที่สำคัญ ---
                    // พิมพ์ทุกอย่างที่ Router ส่งมาให้เราเห็นใน Console แบบ Real-time
                    // (ใช้ Console.Write เพื่อไม่ให้ขึ้นบรรทัดใหม่)
                    Console.Write(data);
                    // ---------------------------------

                    string currentOutput = outputBuffer.ToString();

                    // เช็กว่าเจอ Prompt (Regex) ที่เรารออยู่หรือยัง
                    if (promptRegex.IsMatch(currentOutput))
                    {
                        // ถ้าเจอ... ให้เช็ก Error ก่อนเป็นอันดับแรก
                        if (currentOutput.Contains("% Invalid input") ||
                            currentOutput.Contains("% Incomplete command") ||
                            currentOutput.Contains("% Ambiguous command"))
                        {
                            sw.Stop();
                            // ขึ้นบรรทัดใหม่เพื่อให้ log อ่านง่าย
                            Console.WriteLine($"\n--- DEBUG (Command Error) ---\n{currentOutput}\n--------------------------");
                            throw new Exception($"Cisco command failed. Router responded with: {currentOutput}");
                        }

                        // ถ้าไม่เจอ Error และเจอ Prompt ที่รอ... ถือว่าสำเร็จ
                        sw.Stop();
                        return currentOutput;
                    }
                }

                // หน่วงเวลาเล็กน้อยเพื่อไม่ให้ CPU ทำงานหนัก
                Task.Delay(100).Wait();
            }

            // ถ้าหลุดจาก Loop มาได้ แปลว่า Timeout
            sw.Stop();
            string finalOutput = outputBuffer.ToString();
            Console.WriteLine($"\n--- DEBUG (Timeout) ---\nLast output: {finalOutput}\n-----------------------");
            throw new Exception($"Timeout waiting for prompt ({promptRegex}). Last output: {finalOutput}");
        }

    }
}
