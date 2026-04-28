using System;
using System.IO;
using System.Diagnostics;

namespace FINDEXALLINONETOOL
{
    internal static class AntiProgramName
    {
        private const string EXPECTED = "FINDEXALLINONETOOL.exe";

        public static void RunCheck()
        {
            string exePath = Process.GetCurrentProcess().MainModule.FileName;
            string fileName = Path.GetFileName(exePath);

            if (!fileName.Equals(EXPECTED, StringComparison.OrdinalIgnoreCase))
            {
                Environment.Exit(0);
            }
        }
    }
}