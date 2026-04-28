using KhoaVuThemeCSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FINDEXALLINONETOOL
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AntiDebug.NotifyIfDebugging();
            AntiDllInjection.CheckAndReportDebugger();
            AntiVM.RunAllChecks();
            AntiProgramName.RunCheck();
            Application.Run(new SplashForm());
        }
    }
}
