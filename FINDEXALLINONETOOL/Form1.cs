using FindexAimbotMEmory;
using Guna.UI2.WinForms;
using KhoaVuThemeCSharp;
using Memory;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace FINDEXALLINONETOOL
{
    public partial class Form1 : Form
    {
        // Mouse move variables
        private bool dragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;
        public Form1()
        {
            InitializeComponent();
            this.pnlTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseDown);
            this.lblMainTitle.MouseDown += pnlTop_MouseDown;
            tabMain.SelectedIndex = 0;
            UpdateSidebarColors(btnMenuAimbot);
            // Panel Top par mouse events add karo taaki wahan se move ho sake
            pnlTop.MouseDown += (s, e) => {
                dragging = true;
                dragCursorPoint = Cursor.Position;
                dragFormPoint = this.Location;
            };

            pnlTop.MouseMove += (s, e) => {
                if (dragging)
                {
                    Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                    this.Location = Point.Add(dragFormPoint, new Size(dif));
                }
            };

            pnlTop.MouseUp += (s, e) => dragging = false;
        }
        // Sidebar buttons ki look manage karne ke liye
        private void UpdateSidebarColors(Guna.UI2.WinForms.Guna2Button activeBtn)
        {
            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Guna.UI2.WinForms.Guna2Button btn)
                {
                    btn.FillColor = Color.FromArgb(18, 18, 18);
                    btn.ForeColor = Color.White;
                }
            }
            activeBtn.FillColor = Color.White; // Active button highlight
            activeBtn.ForeColor = Color.Black;
        }
        private void pnlTop_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
          
        }

        private void btnMenuCode_Click(object sender, EventArgs e)
        {
            tabMain.SelectedTab = tabPageCode;
            UpdateSidebarColors(btnMenuCode);
        }

        private void pnlBottom_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblMainTitle_Click(object sender, EventArgs e)
        {

        }
        private void ResetButtonColors()
        {
            // Saare sidebar buttons ko default dark color mein reset karega
            Color defaultDark = Color.FromArgb(18, 18, 18);

            btnMenuAimbot.FillColor = defaultDark;
            btnMenuCode.FillColor = defaultDark;
            btnMenuDll.FillColor = defaultDark;
            btnMenuConvert.FillColor = defaultDark;
            btnMenuAbout.FillColor = defaultDark;

            // Text color ko white rakhega
            btnMenuAimbot.ForeColor = Color.White;
            btnMenuCode.ForeColor = Color.White;
            btnMenuDll.ForeColor = Color.White;
            btnMenuConvert.ForeColor = Color.White;
            btnMenuAbout.ForeColor = Color.White;
        }
        private void btnMenuAimbot_Click(object sender, EventArgs e)
        {
            tabMain.SelectedTab = tabPageAimbot;
            UpdateSidebarColors(btnMenuAimbot);
        }

        private void btnMenuDll_Click(object sender, EventArgs e)
        {
            tabMain.SelectedTab = tabPageDll;
            UpdateSidebarColors(btnMenuDll);
        }

        private void btnMenuConvert_Click(object sender, EventArgs e)
        {
            tabMain.SelectedTab = tabPageConvert;
            UpdateSidebarColors(btnMenuConvert);
        }

        private void btnMenuAbout_Click(object sender, EventArgs e)
        {
            tabMain.SelectedTab = tabPageAbout;
            UpdateSidebarColors(btnMenuAbout);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private FindexAimbotMem mem = new FindexAimbotMem();
        private string[] emulators = { "HD-Player" };
        private async void btnAimbotInject_Click(object sender, EventArgs e)
        {
            // 1. Get values from your textboxes
            string aobPattern = txtAimbotAob.Text.Trim();
            string readOffsetStr = txtReadOffset.Text.Trim();
            string writeOffsetStr = txtWriteOffset.Text.Trim();

            // Validation check
            if (string.IsNullOrEmpty(aobPattern))
            {
                MessageBox.Show("Please enter an Aimbot AoB pattern.");
                return;
            }

            try
            {
                // 2. Parse Hex Offsets
                // Supports formats like "0xAB", "AB", or "171"
                long readOffset = long.Parse(readOffsetStr.Replace("0x", ""), NumberStyles.HexNumber);
                long writeOffset = long.Parse(writeOffsetStr.Replace("0x", ""), NumberStyles.HexNumber);

                // 3. Attach to Process
                if (!mem.SetProcess(emulators))
                {
                    MessageBox.Show("Emulator process not found!");
                    return;
                }

                // 4. Perform Scan
                var addresses = await mem.AoBScan(aobPattern);
                int count = 0;

                foreach (long baseAddress in addresses)
                {
                    long addressScan = baseAddress + readOffset;
                    long addressRep = baseAddress + writeOffset;

                    // 5. Swap Logic (Read then Cross-Write)
                    int valAtReadAddr = mem.ReadInt(addressScan);
                    int valAtWriteAddr = mem.ReadInt(addressRep);

                    // Apply the swap to memory
                    mem.AobReplace(addressRep, valAtReadAddr);
                    mem.AobReplace(addressScan, valAtWriteAddr);

                    count++;
                }
                Console.Beep(240, 300);
                txtStatusBox.Text=($"Injection Successful! Applied to {count} addresses.");
            }
            catch (Exception ex)
            {
                txtStatusBox.Text = "Error";
            }
        
        }
        public void ExecuteCommand(string command)
        {
            ProcessStartInfo psi = new ProcessStartInfo("cmd.exe")
            {
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (System.Diagnostics.Process process = new System.Diagnostics.Process { StartInfo = psi })
            {
                process.Start();

                // Write the command to the command prompt
                process.StandardInput.WriteLine(command);
                process.StandardInput.Flush();
                process.StandardInput.Close();

                // Wait for the command to finish
                process.WaitForExit();
            }
        }
        private void btnBlockInternet_Click(object sender, EventArgs e)
        {
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=in action=block profile=any program=\"C:\\Program Files\\BlueStacks_msi2\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=out action=block profile=any program=\"C:\\Program Files\\BlueStacks_msi2\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=in action=block profile=any program=\"C:\\Program Files\\BlueStacks_msi2\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=out action=block profile=any program=\"C:\\Program Files\\BlueStacks_msi2\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=in action=block profile=any program=\"C:\\Program Files\\BlueStacks_nxt\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=out action=block profile=any program=\"C:\\Program Files\\BlueStacks_nxt\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=in action=block profile=any program=\"C:\\Program Files\\BlueStacks_msi5\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=out action=block profile=any program=\"C:\\Program Files\\BlueStacks_msi5\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=in action=block profile=any program=\"C:\\Program Files\\BlueStacks_msi5\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=out action=block profile=any program=\"C:\\Program Files\\BlueStacks\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=in action=block profile=any program=\"C:\\Program Files\\BlueStacks_msi5\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=out action=block profile=any program=\"C:\\Program Files\\BlueStacks_msi5\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=in action=block profile=any program=\"C:\\Program Files\\BlueStacks_nxt\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall add rule name=\"TemporaryBlock2\" dir=out action=block profile=any program=\"C:\\Program Files\\BlueStacks_nxt\\HD-Player.exe\"");
            txtStatusBox.Text = "INTERNET BLOCKED";
        }

        private void btnUnblockInternet_Click(object sender, EventArgs e)
        {
            ExecuteCommand("netsh advfirewall firewall delete rule name=all program=\"C:\\Program Files\\BlueStacks_msi2\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall delete rule name=all program=\"C:\\Program Files\\BlueStacks_msi2\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall delete rule name=all program=\"C:\\Program Files\\BlueStacks_nxt\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall delete rule name=all program=\"C:\\Program Files\\BlueStacks_msi5\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall delete rule name=all program=\"C:\\Program Files\\BlueStacks\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall delete rule name=all program=\"C:\\Program Files\\BlueStacks_nxt\\HD-Player.exe\"");
            ExecuteCommand("netsh advfirewall firewall delete rule name=all program=\"C:\\Program Files\\BlueStacks_msi5\\HD-Player.exe\"");
            txtStatusBox.Text = "INTERNET ENABLED";
        }

        private void tabPageAimbot_Click(object sender, EventArgs e)
        {

        }

        private async void btnCodeInject_Click(object sender, EventArgs e)
        {
            string searchAob = txtSearchCode.Text.Trim();
            string replaceAob = txtReplaceCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchAob) || string.IsNullOrWhiteSpace(replaceAob))
            {
                txtStatusBox.Text = "Enter Search & Replace AOB!";
                return;
            }

            AobMem2 memoryfast = new AobMem2();
            string[] processNames = { "HD-Player" };

            if (!memoryfast.SetProcess(processNames))
            {
                txtStatusBox.Text = "Process not found!";
                return;
            }

            try
            {
                var results = await memoryfast.AoBScan(searchAob);

                int count = 0;

                foreach (long address in results)
                {
                    memoryfast.AobReplace(address, replaceAob);
                    count++;
                }

                txtStatusBox.Text = $"Done! Replaced: {count}";
                txtValueBox.Text = count.ToString();

                Console.Beep(400, 300);
            }
            catch (Exception ex)
            {
                txtStatusBox.Text = "Error!";
            }

            memoryfast = null;
        }

        private void btnSelectDll_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select DLL";
                ofd.Filter = "DLL Files (*.dll)|*.dll";
                ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                ofd.CheckFileExists = true;
                ofd.CheckPathExists = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string file = ofd.FileName;

                    // validation
                    if (!File.Exists(file) || !file.EndsWith(".dll"))
                    {
                        txtStatusBox.Text = "Invalid DLL!";
                        return;
                    }

                    txtDllPath.Text = file;

                    // file info (pro touch)
                    FileInfo info = new FileInfo(file);
                    txtValueBox.Text = $"{(info.Length / 1024)} KB";

                    txtStatusBox.Text = "DLL Loaded ✔";
                }
            }
        }
        private Timer refreshTimer;
        private List<Process> cachedProcesses = new List<Process>();
        Dictionary<string, Image> iconCache = new Dictionary<string, Image>();

        private Image GetProcessIcon(Process p)
        {
            try
            {
                string path = p.MainModule.FileName;

                if (iconCache.ContainsKey(path))
                    return iconCache[path];

                Icon ico = Icon.ExtractAssociatedIcon(path);
                Image img = ico.ToBitmap();

                iconCache[path] = img;
                return img;
            }
            catch
            {
                return null; // no crash
            }
        }

        private void btnSelectProcess_Click(object sender, EventArgs e)
        {
            Form picker = new Form();
            picker.Size = new Size(700, 520);
            picker.StartPosition = FormStartPosition.CenterScreen;
            picker.FormBorderStyle = FormBorderStyle.None;
            picker.BackColor = Color.FromArgb(18, 18, 18);
            picker.Opacity = 0;

            // 🔵 Rounded
            picker.Load += (s, ev) =>
            {
                var path = new System.Drawing.Drawing2D.GraphicsPath();
                int r = 20;
                path.AddArc(0, 0, r, r, 180, 90);
                path.AddArc(picker.Width - r, 0, r, r, 270, 90);
                path.AddArc(picker.Width - r, picker.Height - r, r, r, 0, 90);
                path.AddArc(0, picker.Height - r, r, r, 90, 90);
                path.CloseAllFigures();
                picker.Region = new Region(path);
            };

            // 🟣 FULL DRAG (anywhere)
            picker.MouseDown += (s, ev) =>
            {
                ReleaseCapture();
                SendMessage(picker.Handle, 0x112, 0xf012, 0);
            };

            // 🔝 Title
            Label title = new Label()
            {
                Text = "PROCESS SELECTOR",
                Dock = DockStyle.Top,
                Height = 40,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            // ❌ Close
            var btnClose = new Guna.UI2.WinForms.Guna2Button()
            {
                Text = "X",
                Size = new Size(40, 30),
                Location = new Point(650, 5),
                FillColor = Color.Transparent,
                ForeColor = Color.White
            };
            btnClose.Click += (s, ev) => picker.Close();

            // 🔍 Search
            var search = new Guna.UI2.WinForms.Guna2TextBox()
            {
                PlaceholderText = "Search process...",
                Location = new Point(20, 55),
                Size = new Size(660, 35),
                BorderRadius = 8
            };

            // 📊 Grid
            var grid = new Guna.UI2.WinForms.Guna2DataGridView()
            {
                Location = new Point(20, 100),
                Size = new Size(660, 320),
                BackgroundColor = Color.FromArgb(20, 20, 20),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            var imgCol = new DataGridViewImageColumn();
            imgCol.Width = 40;
            grid.Columns.Add(imgCol);
            grid.Columns.Add("Name", "Process");
            grid.Columns.Add("PID", "PID");
            grid.Columns.Add("RAM", "RAM (MB)");

            void LoadProcesses()
            {
                grid.Rows.Clear();

                foreach (var p in Process.GetProcesses())
                {
                    try
                    {
                        if (!p.ProcessName.ToLower().Contains(search.Text.ToLower()))
                            continue;

                        Image icon = GetProcessIcon(p);
                        long ram = p.WorkingSet64 / (1024 * 1024);

                        grid.Rows.Add(icon, p.ProcessName, p.Id, ram);
                    }
                    catch { }
                }
            }

            LoadProcesses();

            search.TextChanged += (s, ev) => LoadProcesses();

            // 🔄 Auto refresh
            Timer refresh = new Timer();
            refresh.Interval = 2000;
            refresh.Tick += (s, ev) => LoadProcesses();
            refresh.Start();

            // 🎯 Select
            var btnSelect = new Guna.UI2.WinForms.Guna2Button()
            {
                Text = "SELECT PROCESS",
                Size = new Size(660, 40),
                Location = new Point(20, 440),
                BorderRadius = 8,
                FillColor = Color.FromArgb(210, 105, 0),
                ForeColor = Color.White
            };

            btnSelect.Click += (s, ev) =>
            {
                if (grid.SelectedRows.Count == 0) return;

                txtProcessName.Text = grid.SelectedRows[0].Cells[1].Value.ToString();
                txtValueBox.Text = grid.SelectedRows[0].Cells[2].Value.ToString();
                txtStatusBox.Text = "Selected ✔";

                refresh.Stop();
                picker.Close();
            };

            grid.DoubleClick += (s, ev) => btnSelect.PerformClick();

            // ✨ Fade in
            Timer fade = new Timer();
            fade.Interval = 10;
            fade.Tick += (s, ev) =>
            {
                if (picker.Opacity < 1)
                    picker.Opacity += 0.05;
                else
                    fade.Stop();
            };
            fade.Start();

            // Add controls
            picker.Controls.Add(title);
            picker.Controls.Add(btnClose);
            picker.Controls.Add(search);
            picker.Controls.Add(grid);
            picker.Controls.Add(btnSelect);

            picker.ShowDialog();
        }
        #region WinAPI

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress,
            uint dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
            byte[] lpBuffer, uint nSize, out UIntPtr lpNumberOfBytesWritten);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes,
            uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter,
            uint dwCreationFlags, IntPtr lpThreadId);

        const int PROCESS_CREATE_THREAD = 0x0002;
        const int PROCESS_QUERY_INFORMATION = 0x0400;
        const int PROCESS_VM_OPERATION = 0x0008;
        const int PROCESS_VM_WRITE = 0x0020;
        const int PROCESS_VM_READ = 0x0010;
        const uint MEM_COMMIT = 0x00001000;
        const uint MEM_RESERVE = 0x00002000;
        const uint PAGE_READWRITE = 4;

        #endregion
        private void btnDllInject_Click(object sender, EventArgs e)
        {
            try
            {
                string processName = txtProcessName.Text.Trim();
                string dllPath = txtDllPath.Text.Trim();

                if (string.IsNullOrEmpty(processName))
                {
                    txtStatusBox.Text = "Select Process First!";
                    return;
                }

                if (string.IsNullOrEmpty(dllPath) || !File.Exists(dllPath))
                {
                    txtStatusBox.Text = "Select valid DLL!";
                    return;
                }

                var processes = Process.GetProcessesByName(processName);

                if (processes.Length == 0)
                {
                    txtStatusBox.Text = "Process Not Found!";
                    Console.Beep(240, 300);
                    return;
                }

                Process targetProcess = processes.FirstOrDefault();

                IntPtr procHandle = OpenProcess(
                    PROCESS_CREATE_THREAD | PROCESS_QUERY_INFORMATION |
                    PROCESS_VM_OPERATION | PROCESS_VM_WRITE | PROCESS_VM_READ,
                    false,
                    targetProcess.Id);

                if (procHandle == IntPtr.Zero)
                {
                    txtStatusBox.Text = "Failed to open process!";
                    return;
                }

                IntPtr loadLibraryAddr = GetProcAddress(
                    GetModuleHandle("kernel32.dll"),
                    "LoadLibraryA");

                IntPtr allocMemAddress = VirtualAllocEx(
                    procHandle,
                    IntPtr.Zero,
                    (uint)((dllPath.Length + 1) * Marshal.SizeOf(typeof(char))),
                    MEM_COMMIT | MEM_RESERVE,
                    PAGE_READWRITE);

                if (allocMemAddress == IntPtr.Zero)
                {
                    txtStatusBox.Text = "Memory allocation failed!";
                    return;
                }

                UIntPtr bytesWritten;

                WriteProcessMemory(
                    procHandle,
                    allocMemAddress,
                    Encoding.ASCII.GetBytes(dllPath),
                    (uint)((dllPath.Length + 1)),
                    out bytesWritten);

                IntPtr threadHandle = CreateRemoteThread(
                    procHandle,
                    IntPtr.Zero,
                    0,
                    loadLibraryAddr,
                    allocMemAddress,
                    0,
                    IntPtr.Zero);

                if (threadHandle == IntPtr.Zero)
                {
                    txtStatusBox.Text = "Injection failed!";
                    return;
                }

                txtStatusBox.Text = "DLL Injected Successfully ✔";
                Console.Beep(400, 300);
            }
            catch
            {
                txtStatusBox.Text = "Already Injected / Error!";
                Console.Beep(240, 300);
            }
        }

        private void btnConvertNow_Click(object sender, EventArgs e)
        {
            txtStatusBox.Text = "Converting...";
            txtStatusBox.ForeColor = Color.White;

            string input = txtInputAob.Text.Trim().ToUpper();

            Regex regex = new Regex(@"^((?:[0-9A-F]{2}|\?\?))( (?:[0-9A-F]{2}|\?\?))*$");

            if (!regex.IsMatch(input))
            {
                txtStatusBox.Text = "Invalid format!";
                txtStatusBox.ForeColor = Color.Yellow;
                txtValueBox.Text = "0";
                return;
            }

            string[] values = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // 🔥 Array style output
            string result = "{ " + string.Join(", ", values.Select(v =>
                v == "??" ? "??" : "0x" + v
            )) + " }";

            txtOutputConverted.Text = result;

            int realBytes = values.Count(v => v != "??");

            txtValueBox.Text = realBytes.ToString();
            txtStatusBox.Text = $"Converted ✔ ({realBytes} bytes)";
            txtStatusBox.ForeColor = Color.Lime;
        }

        private void btnDiscord_Click(object sender, EventArgs e)
        {
            Process.Start("https://discord.gg/sU3SqZVMzD");
        }

        private void btnYoutube_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.youtube.com/@FINDEX_CORPORATION");
        }

        private void btnMenuHexDec_Click(object sender, EventArgs e)
        {
            tabMain.SelectedTab = tabPageHexDec;
            UpdateSidebarColors(btnMenuHexDec);
        }

        private void btnHexToDec_Click(object sender, EventArgs e)
        {
            try
            {
                string hexInput = txtHexInput.Text;
                int decimalValue = Convert.ToInt32(hexInput, 16); // Convert hex to decimal
                txtDecOutput.Text = decimalValue.ToString();
            }
            catch (Exception ex)
            {
                txtStatusBox.Text = "Invalid hexadecimal input.";
                txtStatusBox.ForeColor = Color.Red;

            }
        }

        private void btnDecToHex_Click(object sender, EventArgs e)
        {
            try
            {
                int decimalInput = int.Parse(txtHexInput.Text);
                string hexValue = decimalInput.ToString("X"); // Convert decimal to hex
                txtDecOutput.Text = hexValue;
            }
            catch (Exception ex)
            {
                txtStatusBox.Text = "Invalid decimal input.";
                txtStatusBox.ForeColor = Color.Red;

            }
        }
    }
}
