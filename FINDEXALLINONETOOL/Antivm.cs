using System;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace FINDEXALLINONETOOL
{
    internal static class AntiVM
    {
        public static void RunAllChecks()
        {
            CheckBIOS();
            CheckComputerName();
            CheckMAC();
            CheckProcesses();
        }

        // ---------------- BIOS CHECK ----------------
        private static void CheckBIOS()
        {
            try
            {
                string manufacturer = GetRegistryValue(@"HARDWARE\DESCRIPTION\System\BIOS", "SystemManufacturer");
                string product = GetRegistryValue(@"HARDWARE\DESCRIPTION\System\BIOS", "SystemProductName");

                if (IsVMString(manufacturer) || IsVMString(product))
                    KillApp("VM Detected (BIOS)");
            }
            catch { }
        }

        // ---------------- COMPUTER NAME CHECK ----------------
        private static void CheckComputerName()
        {
            try
            {
                string name = Environment.MachineName.ToUpper();

                if (name.Contains("VBOX") ||
                    name.Contains("VMWARE") ||
                    name.Contains("QEMU"))
                {
                    KillApp("VM Detected (Computer Name)");
                }
            }
            catch { }
        }

        // ---------------- MAC CHECK ----------------
        private static void CheckMAC()
        {
            try
            {
                var mac = NetworkInterface
                    .GetAllNetworkInterfaces()
                    .Where(n => n.OperationalStatus == OperationalStatus.Up)
                    .Select(n => n.GetPhysicalAddress().ToString())
                    .FirstOrDefault();

                if (string.IsNullOrEmpty(mac)) return;

                string[] vmMacs =
                {
                    "000569",
                    "080027",
                    "001C42"
                };

                foreach (var prefix in vmMacs)
                {
                    if (mac.StartsWith(prefix))
                    {
                        KillApp("VM Detected (MAC)");
                        return;
                    }
                }
            }
            catch { }
        }

        // ---------------- PROCESS CHECK ----------------
        private static void CheckProcesses()
        {
            try
            {
                string[] vmProcesses =
                {
                    "VBoxService.exe",
                    "VBoxTray.exe",
                    "vmtoolsd.exe",
                    "vmwaretray.exe",
                    "vmwareuser.exe",
                    "qemu-ga.exe"
                };

                var running = Process.GetProcesses()
                    .Select(p => p.ProcessName.ToLower());

                foreach (string vmProc in vmProcesses)
                {
                    if (running.Contains(vmProc.Replace(".exe", "").ToLower()))
                    {
                        KillApp("VM Process Detected");
                        return;
                    }
                }
            }
            catch { }
        }

        // ---------------- HELPERS ----------------

        private static string GetRegistryValue(string path, string key)
        {
            using (RegistryKey rk = Registry.LocalMachine.OpenSubKey(path))
            {
                return rk?.GetValue(key)?.ToString() ?? "";
            }
        }

        private static bool IsVMString(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;

            input = input.ToLower();

            return input.Contains("vmware") ||
                   input.Contains("virtualbox") ||
                   input.Contains("qemu") ||
                   input.Contains("microsoft corporation");
        }

        private static void KillApp(string reason)
        {
            MessageBox.Show(reason, "Anti VM", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Environment.Exit(0);
        }
    }
}