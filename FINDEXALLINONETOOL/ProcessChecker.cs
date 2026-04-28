using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace KhoaVuThemeCSharp
{
    internal static class AntiDebug
    {
        // Hàm kiểm tra xem có trình gỡ lỗi hay không
        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool IsDebuggerPresent();

        [DllImport("kernel32.dll")]
        static extern bool CheckRemoteDebuggerPresent(IntPtr hProcess, ref bool isDebuggerPresent);

        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        public static bool IsDebuggerAttached()
        {
            // Kiểm tra xem có trình gỡ lỗi đang chạy trên tiến trình hiện tại
            if (IsDebuggerPresent())
                return true;

            bool debuggerPresent = false;
            CheckRemoteDebuggerPresent(Process.GetCurrentProcess().Handle, ref debuggerPresent);
            return debuggerPresent;
        }

        public static bool IsAnyDebuggingToolPresent()
        {
            string[] debuggingTools = new string[]
            {
                "The Wireshark Network Analyzer",
                "Progress Telerik Fiddler Web Debugger",
                "Fiddler",
                "HTTP Debugger",
                "x64dbg",
                "dnSpy",
                "FolderChangesView",
                "BinaryNinja",
                "HxD",
                "Cheat Engine 7.2",
                "Cheat Engine 7.1",
                "Cheat Engine 7.4",
                "Cheat Engine 7.5",
                "Cheat Engine 7.0",
                "Cheat Engine 6.9",
                "Cheat Engine 6.8",
                "GameFuqr 0.0.2",
                "GameFuqr",
                "gamerfuqr-x86_64",
                "gamerfuqr-i386",
                "gamefuqr-x86_64-SSE4-AVX2",
                "Ida",
                "Ida Pro",
                "Ida Freeware",
                "HTTP Debugger Pro",
                "Process Hacker",
                "Process Hacker 2",
                "OllyDbg",
                "ollydbg.exe",
                "ProcessHacker.exe",
                "Dump-Fixer.exe",
                "kdstinker.exe",
                "tcpview.exe",
                "autoruns.exe",
                "autorunsc.exe",
                "filemon.exe",
                "procmon.exe",
                "regmon.exe",
                "procexp.exe",
                "ImmunityDebugger.exe",
                "Wireshark.exe",
                "dumpcap.exe",
                "HookExplorer.exe",
                "ImportREC.exe",
                "PETools.exe",
                "LordPE.exe",
                "SysInspector.exe",
                "proc_analyzer.exe",
                "sysAnalyzer.exe",
                "sniff_hit.exe",
                "windbg.exe",
                "joeboxcontrol.exe",
                "Fiddler.exe",
                "joeboxserver.exe",
                "ida64.exe",
                "ida.exe",
                "idaq64.exe"
            };

            foreach (var tool in debuggingTools)
            {
                if (FindWindow(null, tool) != IntPtr.Zero) // Kiểm tra xem cửa sổ có tồn tại không
                {
                    return true; // Công cụ gỡ lỗi đang mở
                }
            }
            return false; // Không có công cụ gỡ lỗi nào đang mở
        }

        // Hàm thông báo khi phát hiện gỡ lỗi hoặc công cụ gỡ lỗi
        public static void NotifyIfDebugging()
        {
            if (IsDebuggerAttached() || IsAnyDebuggingToolPresent())
            {
                MessageBox.Show("Debugger or debugging tool detected! Exiting application.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Environment.Exit(0); // Thoát khỏi ứng dụng
            }
        }
    }


}
