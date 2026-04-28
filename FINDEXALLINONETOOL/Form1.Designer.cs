using System.Windows.Forms;

namespace FINDEXALLINONETOOL
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Guna.UI2.WinForms.Guna2Panel pnlSidebar;
        private Guna.UI2.WinForms.Guna2Panel pnlBottom;
        private Guna.UI2.WinForms.Guna2TabControl tabMain;

        // Menu Buttons
        private Guna.UI2.WinForms.Guna2Button btnMenuAimbot;
        private Guna.UI2.WinForms.Guna2Button btnMenuCode;
        private Guna.UI2.WinForms.Guna2Button btnMenuDll;
        private Guna.UI2.WinForms.Guna2Button btnMenuConvert;
        private Guna.UI2.WinForms.Guna2Button btnMenuAbout;
        private Guna.UI2.WinForms.Guna2Button btnMenuHexDec;

        // Tab Pages
        private System.Windows.Forms.TabPage tabPageAimbot;
        private System.Windows.Forms.TabPage tabPageCode;
        private System.Windows.Forms.TabPage tabPageDll;
        private System.Windows.Forms.TabPage tabPageConvert;
        private System.Windows.Forms.TabPage tabPageAbout;
        private System.Windows.Forms.TabPage tabPageHexDec;

        // Aimbot Tab Controls
        private System.Windows.Forms.Label lblAimbotHeader;
        private System.Windows.Forms.Label lblAimbotInfo;
        private Guna.UI2.WinForms.Guna2TextBox txtAimbotAob;
        private Guna.UI2.WinForms.Guna2TextBox txtReadOffset;
        private Guna.UI2.WinForms.Guna2TextBox txtWriteOffset;
        private Guna.UI2.WinForms.Guna2Button btnAimbotInject;
        private Guna.UI2.WinForms.Guna2Button btnBlockInternet;
        private Guna.UI2.WinForms.Guna2Button btnUnblockInternet;

        // Code Tab Controls
        private System.Windows.Forms.Label lblCodeHeader;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchCode;
        private Guna.UI2.WinForms.Guna2TextBox txtReplaceCode;
        private Guna.UI2.WinForms.Guna2Button btnCodeInject;

        // DLL Tab Controls
        private System.Windows.Forms.Label lblDllHeader;
        private Guna.UI2.WinForms.Guna2TextBox txtDllPath;
        private Guna.UI2.WinForms.Guna2Button btnSelectDll;
        private Guna.UI2.WinForms.Guna2TextBox txtProcessName;
        private Guna.UI2.WinForms.Guna2Button btnSelectProcess;
        private Guna.UI2.WinForms.Guna2Button btnDllInject;

        // Converter Tab Controls
        private System.Windows.Forms.Label lblConvertHeader;
        private Guna.UI2.WinForms.Guna2TextBox txtInputAob;
        private Guna.UI2.WinForms.Guna2TextBox txtOutputConverted;
        private Guna.UI2.WinForms.Guna2Button btnConvertNow;

        // About Tab Controls
        private System.Windows.Forms.Label lblAboutHeader;
        private System.Windows.Forms.Label lblDevInfo;
        private Guna.UI2.WinForms.Guna2Button btnDiscord;
        private Guna.UI2.WinForms.Guna2Button btnYoutube;
        //Hex dec controls
        private Guna.UI2.WinForms.Guna2TextBox txtHexInput;
        private Guna.UI2.WinForms.Guna2TextBox txtDecOutput;
        private Guna.UI2.WinForms.Guna2Button btnHexToDec;
        private Guna.UI2.WinForms.Guna2Button btnDecToHex;
        private System.Windows.Forms.Label lblHexHeader;
        
        // Footer Controls
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblValue;
        private Guna.UI2.WinForms.Guna2TextBox txtStatusBox;
        private Guna.UI2.WinForms.Guna2TextBox txtValueBox;
        private Guna.UI2.WinForms.Guna2Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.resize = new Guna.UI2.WinForms.Guna2ResizeForm(this.components);
            this.pnlSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.btnMenuAimbot = new Guna.UI2.WinForms.Guna2Button();
            this.btnMenuCode = new Guna.UI2.WinForms.Guna2Button();
            this.btnMenuDll = new Guna.UI2.WinForms.Guna2Button();
            this.btnMenuConvert = new Guna.UI2.WinForms.Guna2Button();
            this.btnMenuAbout = new Guna.UI2.WinForms.Guna2Button();
            this.btnMenuHexDec = new Guna.UI2.WinForms.Guna2Button();
            this.tabMain = new Guna.UI2.WinForms.Guna2TabControl();
            this.tabPageAimbot = new System.Windows.Forms.TabPage();
            this.lblAimbotHeader = new System.Windows.Forms.Label();
            this.lblAimbotInfo = new System.Windows.Forms.Label();
            this.txtAimbotAob = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtReadOffset = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtWriteOffset = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnAimbotInject = new Guna.UI2.WinForms.Guna2Button();
            this.btnBlockInternet = new Guna.UI2.WinForms.Guna2Button();
            this.btnUnblockInternet = new Guna.UI2.WinForms.Guna2Button();
            this.tabPageCode = new System.Windows.Forms.TabPage();
            this.lblCodeHeader = new System.Windows.Forms.Label();
            this.txtSearchCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtReplaceCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnCodeInject = new Guna.UI2.WinForms.Guna2Button();
            this.tabPageDll = new System.Windows.Forms.TabPage();
            this.lblDllHeader = new System.Windows.Forms.Label();
            this.txtDllPath = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSelectDll = new Guna.UI2.WinForms.Guna2Button();
            this.txtProcessName = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSelectProcess = new Guna.UI2.WinForms.Guna2Button();
            this.btnDllInject = new Guna.UI2.WinForms.Guna2Button();
            this.tabPageConvert = new System.Windows.Forms.TabPage();
            this.lblConvertHeader = new System.Windows.Forms.Label();
            this.txtInputAob = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtOutputConverted = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnConvertNow = new Guna.UI2.WinForms.Guna2Button();
            this.tabPageAbout = new System.Windows.Forms.TabPage();
            this.lblAboutHeader = new System.Windows.Forms.Label();
            this.lblDevInfo = new System.Windows.Forms.Label();
            this.btnDiscord = new Guna.UI2.WinForms.Guna2Button();
            this.btnYoutube = new Guna.UI2.WinForms.Guna2Button();
            this.tabPageHexDec = new System.Windows.Forms.TabPage();
            this.lblHexHeader = new System.Windows.Forms.Label();
            this.txtHexInput = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtDecOutput = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnHexToDec = new Guna.UI2.WinForms.Guna2Button();
            this.btnDecToHex = new Guna.UI2.WinForms.Guna2Button();
            this.pnlBottom = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtStatusBox = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblValue = new System.Windows.Forms.Label();
            this.txtValueBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.pnlTop = new Guna.UI2.WinForms.Guna2Panel();
            this.lblMainTitle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlSidebar.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabPageAimbot.SuspendLayout();
            this.tabPageCode.SuspendLayout();
            this.tabPageDll.SuspendLayout();
            this.tabPageConvert.SuspendLayout();
            this.tabPageAbout.SuspendLayout();
            this.tabPageHexDec.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // resize
            // 
            this.resize.TargetForm = this;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlSidebar.BorderThickness = 1;
            this.pnlSidebar.Controls.Add(this.btnMenuAimbot);
            this.pnlSidebar.Controls.Add(this.btnMenuCode);
            this.pnlSidebar.Controls.Add(this.btnMenuDll);
            this.pnlSidebar.Controls.Add(this.btnMenuConvert);
            this.pnlSidebar.Controls.Add(this.btnMenuAbout);
            this.pnlSidebar.Controls.Add(this.btnMenuHexDec);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.pnlSidebar.Location = new System.Drawing.Point(0, 62);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(145, 300);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnMenuAimbot
            // 
            this.btnMenuAimbot.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnMenuAimbot.BorderRadius = 7;
            this.btnMenuAimbot.BorderThickness = 1;
            this.btnMenuAimbot.FillColor = System.Drawing.Color.White;
            this.btnMenuAimbot.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMenuAimbot.ForeColor = System.Drawing.Color.Black;
            this.btnMenuAimbot.Location = new System.Drawing.Point(15, 18);
            this.btnMenuAimbot.Name = "btnMenuAimbot";
            this.btnMenuAimbot.Size = new System.Drawing.Size(113, 34);
            this.btnMenuAimbot.TabIndex = 0;
            this.btnMenuAimbot.Text = "Aimbot injector";
            this.btnMenuAimbot.Click += new System.EventHandler(this.btnMenuAimbot_Click);
            // 
            // btnMenuCode
            // 
            this.btnMenuCode.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnMenuCode.BorderRadius = 7;
            this.btnMenuCode.BorderThickness = 1;
            this.btnMenuCode.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnMenuCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMenuCode.ForeColor = System.Drawing.Color.White;
            this.btnMenuCode.Location = new System.Drawing.Point(15, 65);
            this.btnMenuCode.Name = "btnMenuCode";
            this.btnMenuCode.Size = new System.Drawing.Size(113, 34);
            this.btnMenuCode.TabIndex = 1;
            this.btnMenuCode.Text = "Code injector";
            this.btnMenuCode.Click += new System.EventHandler(this.btnMenuCode_Click);
            // 
            // btnMenuDll
            // 
            this.btnMenuDll.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnMenuDll.BorderRadius = 7;
            this.btnMenuDll.BorderThickness = 1;
            this.btnMenuDll.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnMenuDll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMenuDll.ForeColor = System.Drawing.Color.White;
            this.btnMenuDll.Location = new System.Drawing.Point(15, 112);
            this.btnMenuDll.Name = "btnMenuDll";
            this.btnMenuDll.Size = new System.Drawing.Size(113, 34);
            this.btnMenuDll.TabIndex = 2;
            this.btnMenuDll.Text = "DLL injector";
            this.btnMenuDll.Click += new System.EventHandler(this.btnMenuDll_Click);
            // 
            // btnMenuConvert
            // 
            this.btnMenuConvert.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnMenuConvert.BorderRadius = 7;
            this.btnMenuConvert.BorderThickness = 1;
            this.btnMenuConvert.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnMenuConvert.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMenuConvert.ForeColor = System.Drawing.Color.White;
            this.btnMenuConvert.Location = new System.Drawing.Point(15, 159);
            this.btnMenuConvert.Name = "btnMenuConvert";
            this.btnMenuConvert.Size = new System.Drawing.Size(113, 34);
            this.btnMenuConvert.TabIndex = 3;
            this.btnMenuConvert.Text = "Code converter";
            this.btnMenuConvert.Click += new System.EventHandler(this.btnMenuConvert_Click);
            // 
            // btnMenuAbout
            // 
            this.btnMenuAbout.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnMenuAbout.BorderRadius = 7;
            this.btnMenuAbout.BorderThickness = 1;
            this.btnMenuAbout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnMenuAbout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMenuAbout.ForeColor = System.Drawing.Color.White;
            this.btnMenuAbout.Location = new System.Drawing.Point(15, 257);
            this.btnMenuAbout.Name = "btnMenuAbout";
            this.btnMenuAbout.Size = new System.Drawing.Size(113, 34);
            this.btnMenuAbout.TabIndex = 4;
            this.btnMenuAbout.Text = "About";
            this.btnMenuAbout.Click += new System.EventHandler(this.btnMenuAbout_Click);
            // 
            // btnMenuHexDec
            // 
            this.btnMenuHexDec.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnMenuHexDec.BorderRadius = 7;
            this.btnMenuHexDec.BorderThickness = 1;
            this.btnMenuHexDec.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnMenuHexDec.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMenuHexDec.ForeColor = System.Drawing.Color.White;
            this.btnMenuHexDec.Location = new System.Drawing.Point(15, 209);
            this.btnMenuHexDec.Name = "btnMenuHexDec";
            this.btnMenuHexDec.Size = new System.Drawing.Size(113, 34);
            this.btnMenuHexDec.TabIndex = 4;
            this.btnMenuHexDec.Text = "Hex Converter";
            this.btnMenuHexDec.Click += new System.EventHandler(this.btnMenuHexDec_Click);
            // 
            // tabMain
            // 
            this.tabMain.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.tabMain.Controls.Add(this.tabPageAimbot);
            this.tabMain.Controls.Add(this.tabPageCode);
            this.tabMain.Controls.Add(this.tabPageDll);
            this.tabMain.Controls.Add(this.tabPageConvert);
            this.tabMain.Controls.Add(this.tabPageAbout);
            this.tabMain.Controls.Add(this.tabPageHexDec);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.ItemSize = new System.Drawing.Size(0, 1);
            this.tabMain.Location = new System.Drawing.Point(145, 62);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(675, 300);
            this.tabMain.TabButtonHoverState.BorderColor = System.Drawing.Color.Empty;
            this.tabMain.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.tabMain.TabButtonHoverState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabMain.TabButtonHoverState.ForeColor = System.Drawing.Color.White;
            this.tabMain.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.tabMain.TabButtonIdleState.BorderColor = System.Drawing.Color.Empty;
            this.tabMain.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.tabMain.TabButtonIdleState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabMain.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(160)))), ((int)(((byte)(167)))));
            this.tabMain.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.tabMain.TabButtonSelectedState.BorderColor = System.Drawing.Color.Empty;
            this.tabMain.TabButtonSelectedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(37)))), ((int)(((byte)(49)))));
            this.tabMain.TabButtonSelectedState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabMain.TabButtonSelectedState.ForeColor = System.Drawing.Color.White;
            this.tabMain.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(132)))), ((int)(((byte)(255)))));
            this.tabMain.TabButtonSize = new System.Drawing.Size(0, 1);
            this.tabMain.TabIndex = 2;
            this.tabMain.TabMenuBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(42)))), ((int)(((byte)(57)))));
            this.tabMain.TabMenuVisible = false;
            // 
            // tabPageAimbot
            // 
            this.tabPageAimbot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.tabPageAimbot.Controls.Add(this.lblAimbotHeader);
            this.tabPageAimbot.Controls.Add(this.lblAimbotInfo);
            this.tabPageAimbot.Controls.Add(this.txtAimbotAob);
            this.tabPageAimbot.Controls.Add(this.txtReadOffset);
            this.tabPageAimbot.Controls.Add(this.txtWriteOffset);
            this.tabPageAimbot.Controls.Add(this.btnAimbotInject);
            this.tabPageAimbot.Controls.Add(this.btnBlockInternet);
            this.tabPageAimbot.Controls.Add(this.btnUnblockInternet);
            this.tabPageAimbot.Location = new System.Drawing.Point(5, 4);
            this.tabPageAimbot.Name = "tabPageAimbot";
            this.tabPageAimbot.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAimbot.Size = new System.Drawing.Size(666, 292);
            this.tabPageAimbot.TabIndex = 0;
            this.tabPageAimbot.Text = "Aimbot";
            this.tabPageAimbot.Click += new System.EventHandler(this.tabPageAimbot_Click);
            // 
            // lblAimbotHeader
            // 
            this.lblAimbotHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblAimbotHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAimbotHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(130)))), ((int)(((byte)(0)))));
            this.lblAimbotHeader.Location = new System.Drawing.Point(12, 6);
            this.lblAimbotHeader.Name = "lblAimbotHeader";
            this.lblAimbotHeader.Size = new System.Drawing.Size(648, 36);
            this.lblAimbotHeader.TabIndex = 0;
            this.lblAimbotHeader.Text = "AIMBOT INJECTOR";
            this.lblAimbotHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAimbotInfo
            // 
            this.lblAimbotInfo.AutoSize = true;
            this.lblAimbotInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAimbotInfo.ForeColor = System.Drawing.Color.White;
            this.lblAimbotInfo.Location = new System.Drawing.Point(18, 61);
            this.lblAimbotInfo.Name = "lblAimbotInfo";
            this.lblAimbotInfo.Size = new System.Drawing.Size(295, 21);
            this.lblAimbotInfo.TabIndex = 1;
            this.lblAimbotInfo.Text = "Enter Aimbot Code And Offsets Here !";
            // 
            // txtAimbotAob
            // 
            this.txtAimbotAob.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtAimbotAob.BorderRadius = 6;
            this.txtAimbotAob.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAimbotAob.DefaultText = "";
            this.txtAimbotAob.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtAimbotAob.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtAimbotAob.ForeColor = System.Drawing.Color.White;
            this.txtAimbotAob.Location = new System.Drawing.Point(18, 98);
            this.txtAimbotAob.Name = "txtAimbotAob";
            this.txtAimbotAob.PlaceholderText = "Aimbot Aob";
            this.txtAimbotAob.SelectedText = "";
            this.txtAimbotAob.Size = new System.Drawing.Size(612, 36);
            this.txtAimbotAob.TabIndex = 2;
            // 
            // txtReadOffset
            // 
            this.txtReadOffset.BorderRadius = 6;
            this.txtReadOffset.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtReadOffset.DefaultText = "";
            this.txtReadOffset.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtReadOffset.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtReadOffset.ForeColor = System.Drawing.Color.White;
            this.txtReadOffset.Location = new System.Drawing.Point(18, 139);
            this.txtReadOffset.Name = "txtReadOffset";
            this.txtReadOffset.PlaceholderText = "Read Offset";
            this.txtReadOffset.SelectedText = "";
            this.txtReadOffset.Size = new System.Drawing.Size(300, 36);
            this.txtReadOffset.TabIndex = 3;
            // 
            // txtWriteOffset
            // 
            this.txtWriteOffset.BorderRadius = 6;
            this.txtWriteOffset.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtWriteOffset.DefaultText = "";
            this.txtWriteOffset.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtWriteOffset.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtWriteOffset.ForeColor = System.Drawing.Color.White;
            this.txtWriteOffset.Location = new System.Drawing.Point(328, 139);
            this.txtWriteOffset.Name = "txtWriteOffset";
            this.txtWriteOffset.PlaceholderText = "Write Offset";
            this.txtWriteOffset.SelectedText = "";
            this.txtWriteOffset.Size = new System.Drawing.Size(302, 36);
            this.txtWriteOffset.TabIndex = 4;
            // 
            // btnAimbotInject
            // 
            this.btnAimbotInject.BorderRadius = 6;
            this.btnAimbotInject.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(105)))), ((int)(((byte)(0)))));
            this.btnAimbotInject.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAimbotInject.ForeColor = System.Drawing.Color.White;
            this.btnAimbotInject.Location = new System.Drawing.Point(18, 185);
            this.btnAimbotInject.Name = "btnAimbotInject";
            this.btnAimbotInject.Size = new System.Drawing.Size(612, 30);
            this.btnAimbotInject.TabIndex = 5;
            this.btnAimbotInject.Text = "INJECT";
            this.btnAimbotInject.Click += new System.EventHandler(this.btnAimbotInject_Click);
            // 
            // btnBlockInternet
            // 
            this.btnBlockInternet.BorderRadius = 6;
            this.btnBlockInternet.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.btnBlockInternet.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnBlockInternet.ForeColor = System.Drawing.Color.White;
            this.btnBlockInternet.Location = new System.Drawing.Point(18, 231);
            this.btnBlockInternet.Name = "btnBlockInternet";
            this.btnBlockInternet.Size = new System.Drawing.Size(300, 30);
            this.btnBlockInternet.TabIndex = 6;
            this.btnBlockInternet.Text = "Block Internet";
            this.btnBlockInternet.Click += new System.EventHandler(this.btnBlockInternet_Click);
            // 
            // btnUnblockInternet
            // 
            this.btnUnblockInternet.BorderRadius = 6;
            this.btnUnblockInternet.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.btnUnblockInternet.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnUnblockInternet.ForeColor = System.Drawing.Color.White;
            this.btnUnblockInternet.Location = new System.Drawing.Point(328, 231);
            this.btnUnblockInternet.Name = "btnUnblockInternet";
            this.btnUnblockInternet.Size = new System.Drawing.Size(302, 30);
            this.btnUnblockInternet.TabIndex = 7;
            this.btnUnblockInternet.Text = "Unblock Internet";
            this.btnUnblockInternet.Click += new System.EventHandler(this.btnUnblockInternet_Click);
            // 
            // tabPageCode
            // 
            this.tabPageCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.tabPageCode.Controls.Add(this.lblCodeHeader);
            this.tabPageCode.Controls.Add(this.txtSearchCode);
            this.tabPageCode.Controls.Add(this.txtReplaceCode);
            this.tabPageCode.Controls.Add(this.btnCodeInject);
            this.tabPageCode.Location = new System.Drawing.Point(5, 4);
            this.tabPageCode.Name = "tabPageCode";
            this.tabPageCode.Size = new System.Drawing.Size(666, 292);
            this.tabPageCode.TabIndex = 1;
            this.tabPageCode.Text = "Code";
            // 
            // lblCodeHeader
            // 
            this.lblCodeHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblCodeHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCodeHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(130)))), ((int)(((byte)(0)))));
            this.lblCodeHeader.Location = new System.Drawing.Point(12, 6);
            this.lblCodeHeader.Name = "lblCodeHeader";
            this.lblCodeHeader.Size = new System.Drawing.Size(648, 36);
            this.lblCodeHeader.TabIndex = 0;
            this.lblCodeHeader.Text = "CODE INJECTOR";
            this.lblCodeHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSearchCode
            // 
            this.txtSearchCode.BorderRadius = 6;
            this.txtSearchCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchCode.DefaultText = "";
            this.txtSearchCode.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtSearchCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchCode.ForeColor = System.Drawing.Color.White;
            this.txtSearchCode.Location = new System.Drawing.Point(28, 70);
            this.txtSearchCode.Name = "txtSearchCode";
            this.txtSearchCode.PlaceholderText = "Search Code";
            this.txtSearchCode.SelectedText = "";
            this.txtSearchCode.Size = new System.Drawing.Size(604, 42);
            this.txtSearchCode.TabIndex = 1;
            // 
            // txtReplaceCode
            // 
            this.txtReplaceCode.BorderRadius = 6;
            this.txtReplaceCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtReplaceCode.DefaultText = "";
            this.txtReplaceCode.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtReplaceCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtReplaceCode.ForeColor = System.Drawing.Color.White;
            this.txtReplaceCode.Location = new System.Drawing.Point(28, 128);
            this.txtReplaceCode.Name = "txtReplaceCode";
            this.txtReplaceCode.PlaceholderText = "Replace Code";
            this.txtReplaceCode.SelectedText = "";
            this.txtReplaceCode.Size = new System.Drawing.Size(604, 42);
            this.txtReplaceCode.TabIndex = 2;
            // 
            // btnCodeInject
            // 
            this.btnCodeInject.BorderRadius = 6;
            this.btnCodeInject.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(105)))), ((int)(((byte)(0)))));
            this.btnCodeInject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCodeInject.ForeColor = System.Drawing.Color.White;
            this.btnCodeInject.Location = new System.Drawing.Point(28, 194);
            this.btnCodeInject.Name = "btnCodeInject";
            this.btnCodeInject.Size = new System.Drawing.Size(604, 36);
            this.btnCodeInject.TabIndex = 3;
            this.btnCodeInject.Text = "INJECT";
            this.btnCodeInject.Click += new System.EventHandler(this.btnCodeInject_Click);
            // 
            // tabPageDll
            // 
            this.tabPageDll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.tabPageDll.Controls.Add(this.lblDllHeader);
            this.tabPageDll.Controls.Add(this.txtDllPath);
            this.tabPageDll.Controls.Add(this.btnSelectDll);
            this.tabPageDll.Controls.Add(this.txtProcessName);
            this.tabPageDll.Controls.Add(this.btnSelectProcess);
            this.tabPageDll.Controls.Add(this.btnDllInject);
            this.tabPageDll.Location = new System.Drawing.Point(5, 4);
            this.tabPageDll.Name = "tabPageDll";
            this.tabPageDll.Size = new System.Drawing.Size(666, 292);
            this.tabPageDll.TabIndex = 2;
            this.tabPageDll.Text = "DLL";
            // 
            // lblDllHeader
            // 
            this.lblDllHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblDllHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDllHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(130)))), ((int)(((byte)(0)))));
            this.lblDllHeader.Location = new System.Drawing.Point(12, 6);
            this.lblDllHeader.Name = "lblDllHeader";
            this.lblDllHeader.Size = new System.Drawing.Size(648, 36);
            this.lblDllHeader.TabIndex = 0;
            this.lblDllHeader.Text = "DLL INJECTOR";
            this.lblDllHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtDllPath
            // 
            this.txtDllPath.BorderRadius = 6;
            this.txtDllPath.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDllPath.DefaultText = "";
            this.txtDllPath.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtDllPath.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDllPath.Location = new System.Drawing.Point(28, 70);
            this.txtDllPath.Name = "txtDllPath";
            this.txtDllPath.PlaceholderText = "";
            this.txtDllPath.ReadOnly = true;
            this.txtDllPath.SelectedText = "";
            this.txtDllPath.Size = new System.Drawing.Size(460, 40);
            this.txtDllPath.TabIndex = 1;
            // 
            // btnSelectDll
            // 
            this.btnSelectDll.BorderRadius = 6;
            this.btnSelectDll.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.btnSelectDll.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSelectDll.ForeColor = System.Drawing.Color.White;
            this.btnSelectDll.Location = new System.Drawing.Point(500, 70);
            this.btnSelectDll.Name = "btnSelectDll";
            this.btnSelectDll.Size = new System.Drawing.Size(132, 40);
            this.btnSelectDll.TabIndex = 2;
            this.btnSelectDll.Text = "Select DLL";
            this.btnSelectDll.Click += new System.EventHandler(this.btnSelectDll_Click);
            // 
            // txtProcessName
            // 
            this.txtProcessName.BorderRadius = 6;
            this.txtProcessName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtProcessName.DefaultText = "";
            this.txtProcessName.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtProcessName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtProcessName.Location = new System.Drawing.Point(28, 130);
            this.txtProcessName.Name = "txtProcessName";
            this.txtProcessName.PlaceholderText = "";
            this.txtProcessName.ReadOnly = true;
            this.txtProcessName.SelectedText = "";
            this.txtProcessName.Size = new System.Drawing.Size(460, 40);
            this.txtProcessName.TabIndex = 3;
            // 
            // btnSelectProcess
            // 
            this.btnSelectProcess.BorderRadius = 6;
            this.btnSelectProcess.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.btnSelectProcess.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSelectProcess.ForeColor = System.Drawing.Color.White;
            this.btnSelectProcess.Location = new System.Drawing.Point(500, 130);
            this.btnSelectProcess.Name = "btnSelectProcess";
            this.btnSelectProcess.Size = new System.Drawing.Size(132, 40);
            this.btnSelectProcess.TabIndex = 4;
            this.btnSelectProcess.Text = "Select Process";
            this.btnSelectProcess.Click += new System.EventHandler(this.btnSelectProcess_Click);
            // 
            // btnDllInject
            // 
            this.btnDllInject.BorderRadius = 6;
            this.btnDllInject.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(105)))), ((int)(((byte)(0)))));
            this.btnDllInject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDllInject.ForeColor = System.Drawing.Color.White;
            this.btnDllInject.Location = new System.Drawing.Point(28, 196);
            this.btnDllInject.Name = "btnDllInject";
            this.btnDllInject.Size = new System.Drawing.Size(604, 36);
            this.btnDllInject.TabIndex = 5;
            this.btnDllInject.Text = "INJECT";
            this.btnDllInject.Click += new System.EventHandler(this.btnDllInject_Click);
            // 
            // tabPageConvert
            // 
            this.tabPageConvert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.tabPageConvert.Controls.Add(this.lblConvertHeader);
            this.tabPageConvert.Controls.Add(this.txtInputAob);
            this.tabPageConvert.Controls.Add(this.txtOutputConverted);
            this.tabPageConvert.Controls.Add(this.btnConvertNow);
            this.tabPageConvert.Location = new System.Drawing.Point(5, 4);
            this.tabPageConvert.Name = "tabPageConvert";
            this.tabPageConvert.Size = new System.Drawing.Size(666, 292);
            this.tabPageConvert.TabIndex = 3;
            this.tabPageConvert.Text = "Converter";
            // 
            // lblConvertHeader
            // 
            this.lblConvertHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblConvertHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblConvertHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(130)))), ((int)(((byte)(0)))));
            this.lblConvertHeader.Location = new System.Drawing.Point(12, 6);
            this.lblConvertHeader.Name = "lblConvertHeader";
            this.lblConvertHeader.Size = new System.Drawing.Size(648, 36);
            this.lblConvertHeader.TabIndex = 0;
            this.lblConvertHeader.Text = "CODE CONVERTER";
            this.lblConvertHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtInputAob
            // 
            this.txtInputAob.BorderRadius = 6;
            this.txtInputAob.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtInputAob.DefaultText = "";
            this.txtInputAob.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtInputAob.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.txtInputAob.Location = new System.Drawing.Point(28, 60);
            this.txtInputAob.Multiline = true;
            this.txtInputAob.Name = "txtInputAob";
            this.txtInputAob.PlaceholderText = "Enter Array Of Byte Code Example: 00 89 78";
            this.txtInputAob.SelectedText = "";
            this.txtInputAob.Size = new System.Drawing.Size(604, 75);
            this.txtInputAob.TabIndex = 1;
            // 
            // txtOutputConverted
            // 
            this.txtOutputConverted.BorderRadius = 6;
            this.txtOutputConverted.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtOutputConverted.DefaultText = "";
            this.txtOutputConverted.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtOutputConverted.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.txtOutputConverted.Location = new System.Drawing.Point(28, 148);
            this.txtOutputConverted.Multiline = true;
            this.txtOutputConverted.Name = "txtOutputConverted";
            this.txtOutputConverted.PlaceholderText = "Converted Hook Output";
            this.txtOutputConverted.SelectedText = "";
            this.txtOutputConverted.Size = new System.Drawing.Size(604, 75);
            this.txtOutputConverted.TabIndex = 2;
            // 
            // btnConvertNow
            // 
            this.btnConvertNow.BorderRadius = 6;
            this.btnConvertNow.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(105)))), ((int)(((byte)(0)))));
            this.btnConvertNow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConvertNow.ForeColor = System.Drawing.Color.White;
            this.btnConvertNow.Location = new System.Drawing.Point(28, 237);
            this.btnConvertNow.Name = "btnConvertNow";
            this.btnConvertNow.Size = new System.Drawing.Size(604, 32);
            this.btnConvertNow.TabIndex = 3;
            this.btnConvertNow.Text = "CONVERT";
            this.btnConvertNow.Click += new System.EventHandler(this.btnConvertNow_Click);
            // 
            // tabPageAbout
            // 
            this.tabPageAbout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.tabPageAbout.Controls.Add(this.pictureBox1);
            this.tabPageAbout.Controls.Add(this.lblAboutHeader);
            this.tabPageAbout.Controls.Add(this.lblDevInfo);
            this.tabPageAbout.Controls.Add(this.btnDiscord);
            this.tabPageAbout.Controls.Add(this.btnYoutube);
            this.tabPageAbout.Location = new System.Drawing.Point(5, 4);
            this.tabPageAbout.Name = "tabPageAbout";
            this.tabPageAbout.Size = new System.Drawing.Size(666, 292);
            this.tabPageAbout.TabIndex = 4;
            this.tabPageAbout.Text = "About";
            // 
            // lblAboutHeader
            // 
            this.lblAboutHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblAboutHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAboutHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(130)))), ((int)(((byte)(0)))));
            this.lblAboutHeader.Location = new System.Drawing.Point(12, 6);
            this.lblAboutHeader.Name = "lblAboutHeader";
            this.lblAboutHeader.Size = new System.Drawing.Size(648, 36);
            this.lblAboutHeader.TabIndex = 0;
            this.lblAboutHeader.Text = "ABOUT";
            this.lblAboutHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDevInfo
            // 
            this.lblDevInfo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblDevInfo.ForeColor = System.Drawing.Color.White;
            this.lblDevInfo.Location = new System.Drawing.Point(27, 51);
            this.lblDevInfo.Name = "lblDevInfo";
            this.lblDevInfo.Size = new System.Drawing.Size(604, 45);
            this.lblDevInfo.TabIndex = 1;
            this.lblDevInfo.Text = "The Tool was developed by FINDEX";
            this.lblDevInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDiscord
            // 
            this.btnDiscord.BorderRadius = 6;
            this.btnDiscord.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.btnDiscord.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDiscord.ForeColor = System.Drawing.Color.White;
            this.btnDiscord.Location = new System.Drawing.Point(117, 219);
            this.btnDiscord.Name = "btnDiscord";
            this.btnDiscord.Size = new System.Drawing.Size(160, 42);
            this.btnDiscord.TabIndex = 2;
            this.btnDiscord.Text = "Discord";
            this.btnDiscord.Click += new System.EventHandler(this.btnDiscord_Click);
            // 
            // btnYoutube
            // 
            this.btnYoutube.BorderRadius = 6;
            this.btnYoutube.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(105)))), ((int)(((byte)(0)))));
            this.btnYoutube.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnYoutube.ForeColor = System.Drawing.Color.White;
            this.btnYoutube.Location = new System.Drawing.Point(356, 219);
            this.btnYoutube.Name = "btnYoutube";
            this.btnYoutube.Size = new System.Drawing.Size(160, 42);
            this.btnYoutube.TabIndex = 3;
            this.btnYoutube.Text = "YouTube";
            this.btnYoutube.Click += new System.EventHandler(this.btnYoutube_Click);
            // 
            // tabPageHexDec
            // 
            this.tabPageHexDec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.tabPageHexDec.Controls.Add(this.lblHexHeader);
            this.tabPageHexDec.Controls.Add(this.txtHexInput);
            this.tabPageHexDec.Controls.Add(this.txtDecOutput);
            this.tabPageHexDec.Controls.Add(this.btnHexToDec);
            this.tabPageHexDec.Controls.Add(this.btnDecToHex);
            this.tabPageHexDec.Location = new System.Drawing.Point(5, 4);
            this.tabPageHexDec.Name = "tabPageHexDec";
            this.tabPageHexDec.Size = new System.Drawing.Size(666, 292);
            this.tabPageHexDec.TabIndex = 5;
            this.tabPageHexDec.Text = "HexDec";
            // 
            // lblHexHeader
            // 
            this.lblHexHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHexHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHexHeader.ForeColor = System.Drawing.Color.Orange;
            this.lblHexHeader.Location = new System.Drawing.Point(0, 0);
            this.lblHexHeader.Name = "lblHexHeader";
            this.lblHexHeader.Size = new System.Drawing.Size(666, 40);
            this.lblHexHeader.TabIndex = 0;
            this.lblHexHeader.Text = "HEX ↔ DECIMAL CONVERTER";
            this.lblHexHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtHexInput
            // 
            this.txtHexInput.BorderRadius = 6;
            this.txtHexInput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtHexInput.DefaultText = "";
            this.txtHexInput.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtHexInput.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtHexInput.ForeColor = System.Drawing.Color.White;
            this.txtHexInput.Location = new System.Drawing.Point(30, 70);
            this.txtHexInput.Name = "txtHexInput";
            this.txtHexInput.PlaceholderText = "Enter HEX or DEC value...";
            this.txtHexInput.SelectedText = "";
            this.txtHexInput.Size = new System.Drawing.Size(600, 40);
            this.txtHexInput.TabIndex = 1;
            // 
            // txtDecOutput
            // 
            this.txtDecOutput.BorderRadius = 6;
            this.txtDecOutput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDecOutput.DefaultText = "";
            this.txtDecOutput.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtDecOutput.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDecOutput.ForeColor = System.Drawing.Color.White;
            this.txtDecOutput.Location = new System.Drawing.Point(30, 130);
            this.txtDecOutput.Name = "txtDecOutput";
            this.txtDecOutput.PlaceholderText = "Result...";
            this.txtDecOutput.SelectedText = "";
            this.txtDecOutput.Size = new System.Drawing.Size(600, 40);
            this.txtDecOutput.TabIndex = 2;
            // 
            // btnHexToDec
            // 
            this.btnHexToDec.BorderRadius = 6;
            this.btnHexToDec.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(105)))), ((int)(((byte)(0)))));
            this.btnHexToDec.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnHexToDec.ForeColor = System.Drawing.Color.White;
            this.btnHexToDec.Location = new System.Drawing.Point(30, 190);
            this.btnHexToDec.Name = "btnHexToDec";
            this.btnHexToDec.Size = new System.Drawing.Size(290, 40);
            this.btnHexToDec.TabIndex = 3;
            this.btnHexToDec.Text = "HEX → DEC";
            this.btnHexToDec.Click += new System.EventHandler(this.btnHexToDec_Click);
            // 
            // btnDecToHex
            // 
            this.btnDecToHex.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnDecToHex.BorderRadius = 6;
            this.btnDecToHex.BorderThickness = 1;
            this.btnDecToHex.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.btnDecToHex.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDecToHex.ForeColor = System.Drawing.Color.White;
            this.btnDecToHex.Location = new System.Drawing.Point(340, 190);
            this.btnDecToHex.Name = "btnDecToHex";
            this.btnDecToHex.Size = new System.Drawing.Size(290, 40);
            this.btnDecToHex.TabIndex = 4;
            this.btnDecToHex.Text = "DEC → HEX";
            this.btnDecToHex.Click += new System.EventHandler(this.btnDecToHex_Click);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlBottom.BorderThickness = 1;
            this.pnlBottom.Controls.Add(this.lblStatus);
            this.pnlBottom.Controls.Add(this.txtStatusBox);
            this.pnlBottom.Controls.Add(this.lblValue);
            this.pnlBottom.Controls.Add(this.txtValueBox);
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.pnlBottom.Location = new System.Drawing.Point(0, 362);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(820, 48);
            this.pnlBottom.TabIndex = 3;
            this.pnlBottom.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBottom_Paint);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(14, 13);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(65, 21);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Status :";
            // 
            // txtStatusBox
            // 
            this.txtStatusBox.BorderRadius = 6;
            this.txtStatusBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtStatusBox.DefaultText = "N/A";
            this.txtStatusBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtStatusBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStatusBox.Location = new System.Drawing.Point(85, 8);
            this.txtStatusBox.Name = "txtStatusBox";
            this.txtStatusBox.PlaceholderText = "";
            this.txtStatusBox.ReadOnly = true;
            this.txtStatusBox.SelectedText = "";
            this.txtStatusBox.Size = new System.Drawing.Size(170, 32);
            this.txtStatusBox.TabIndex = 1;
            txtStatusBox.ReadOnly = true;
            txtValueBox.ReadOnly = true;

            txtStatusBox.TabStop = false;
            txtValueBox.TabStop = false;

            txtStatusBox.Cursor = Cursors.Default;
            txtValueBox.Cursor = Cursors.Default;
            // 
            // lblValue
            // 
            this.lblValue.AutoSize = true;
            this.lblValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblValue.ForeColor = System.Drawing.Color.White;
            this.lblValue.Location = new System.Drawing.Point(263, 13);
            this.lblValue.Name = "lblValue";
            this.lblValue.Size = new System.Drawing.Size(61, 21);
            this.lblValue.TabIndex = 2;
            this.lblValue.Text = "Value :";
            // 
            // txtValueBox
            // 
            this.txtValueBox.BorderRadius = 6;
            this.txtValueBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtValueBox.DefaultText = "0";
            this.txtValueBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.txtValueBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtValueBox.Location = new System.Drawing.Point(327, 8);
            this.txtValueBox.Name = "txtValueBox";
            this.txtValueBox.PlaceholderText = "";
            this.txtValueBox.ReadOnly = true;
            this.txtValueBox.SelectedText = "";
            this.txtValueBox.Size = new System.Drawing.Size(58, 32);
            this.txtValueBox.TabIndex = 3;
            // 
            // btnClose
            // 
            this.btnClose.BorderRadius = 6;
            this.btnClose.FillColor = System.Drawing.Color.Transparent;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(772, 8);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(36, 32);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "×";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.Transparent;
            this.pnlTop.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlTop.BorderThickness = 1;
            this.pnlTop.Controls.Add(this.lblMainTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(820, 62);
            this.pnlTop.TabIndex = 0;
            // 
            // lblMainTitle
            // 
            this.lblMainTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMainTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblMainTitle.ForeColor = System.Drawing.Color.White;
            this.lblMainTitle.Location = new System.Drawing.Point(0, 0);
            this.lblMainTitle.Name = "lblMainTitle";
            this.lblMainTitle.Size = new System.Drawing.Size(820, 62);
            this.lblMainTitle.TabIndex = 0;
            this.lblMainTitle.Text = "FINDEX CORPORATION";
            this.lblMainTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMainTitle.Click += new System.EventHandler(this.lblMainTitle_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::FINDEXALLINONETOOL.Properties.Resources.findex_qr_code;
            this.pictureBox1.Location = new System.Drawing.Point(210, 91);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(202, 122);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.ClientSize = new System.Drawing.Size(820, 410);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FINDEX CORPORATION";
            this.pnlSidebar.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tabPageAimbot.ResumeLayout(false);
            this.tabPageAimbot.PerformLayout();
            this.tabPageCode.ResumeLayout(false);
            this.tabPageDll.ResumeLayout(false);
            this.tabPageConvert.ResumeLayout(false);
            this.tabPageAbout.ResumeLayout(false);
            this.tabPageHexDec.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2ResizeForm resize;
        private Guna.UI2.WinForms.Guna2Panel pnlTop;
        private System.Windows.Forms.Label lblMainTitle;
        private PictureBox pictureBox1;
    }
}