namespace Modul14_GudangOOP;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.GroupBox grpConnection;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.ComboBox cmbPort;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.Label lblBaud;
    private System.Windows.Forms.ComboBox cmbBaud;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnSimulasi;

    private System.Windows.Forms.GroupBox grpMonitoring;
    private System.Windows.Forms.Label lblSuhuTitle;
    private System.Windows.Forms.Label lblSuhu;
    private System.Windows.Forms.Label lblKlasifikasiTitle;
    private System.Windows.Forms.Label lblKlasifikasi;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Button btnStartLogging;
    private System.Windows.Forms.Label lblLogStatus;

    private System.Windows.Forms.GroupBox grpAktuator;
    private System.Windows.Forms.CheckBox chkOtomatis;
    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Label lblAktuator;
    private System.Windows.Forms.Button btnManualOn;
    private System.Windows.Forms.Button btnManualOff;
    private System.Windows.Forms.Label lblPwmTitle;
    private System.Windows.Forms.TrackBar trackPWM;
    private System.Windows.Forms.Label lblPWM;

    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.TextBox txtLog;
    private System.Windows.Forms.Button btnClearLog;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        grpConnection = new GroupBox();
        lblPort = new Label();
        cmbPort = new ComboBox();
        btnRefresh = new Button();
        lblBaud = new Label();
        cmbBaud = new ComboBox();
        btnConnect = new Button();
        btnSimulasi = new Button();

        grpMonitoring = new GroupBox();
        lblSuhuTitle = new Label();
        lblSuhu = new Label();
        lblKlasifikasiTitle = new Label();
        lblKlasifikasi = new Label();
        lblStatus = new Label();
        btnStartLogging = new Button();
        lblLogStatus = new Label();

        grpAktuator = new GroupBox();
        chkOtomatis = new CheckBox();
        lblMode = new Label();
        lblAktuator = new Label();
        btnManualOn = new Button();
        btnManualOff = new Button();
        lblPwmTitle = new Label();
        trackPWM = new TrackBar();
        lblPWM = new Label();

        grpLog = new GroupBox();
        txtLog = new TextBox();
        btnClearLog = new Button();

        grpConnection.SuspendLayout();
        grpMonitoring.SuspendLayout();
        grpAktuator.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trackPWM).BeginInit();
        grpLog.SuspendLayout();
        SuspendLayout();

        // 
        // grpConnection
        // 
        grpConnection.Controls.Add(lblPort);
        grpConnection.Controls.Add(cmbPort);
        grpConnection.Controls.Add(btnRefresh);
        grpConnection.Controls.Add(lblBaud);
        grpConnection.Controls.Add(cmbBaud);
        grpConnection.Controls.Add(btnConnect);
        grpConnection.Controls.Add(btnSimulasi);
        grpConnection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpConnection.Location = new Point(12, 12);
        grpConnection.Name = "grpConnection";
        grpConnection.Size = new Size(700, 85);
        grpConnection.TabIndex = 0;
        grpConnection.TabStop = false;
        grpConnection.Text = "Koneksi Serial ESP32 (Bi-Directional)";

        // lblPort
        lblPort.AutoSize = true;
        lblPort.Font = new Font("Segoe UI", 9F);
        lblPort.Location = new Point(15, 28);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(62, 15);
        lblPort.TabIndex = 0;
        lblPort.Text = "Port COM:";

        // cmbPort
        cmbPort.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPort.Font = new Font("Segoe UI", 9F);
        cmbPort.FormattingEnabled = true;
        cmbPort.Location = new Point(15, 48);
        cmbPort.Name = "cmbPort";
        cmbPort.Size = new Size(110, 23);
        cmbPort.TabIndex = 1;

        // btnRefresh
        btnRefresh.Font = new Font("Segoe UI", 9F);
        btnRefresh.Location = new Point(131, 47);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(65, 25);
        btnRefresh.TabIndex = 2;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;

        // lblBaud
        lblBaud.AutoSize = true;
        lblBaud.Font = new Font("Segoe UI", 9F);
        lblBaud.Location = new Point(210, 28);
        lblBaud.Name = "lblBaud";
        lblBaud.Size = new Size(63, 15);
        lblBaud.TabIndex = 3;
        lblBaud.Text = "Baud Rate:";

        // cmbBaud
        cmbBaud.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBaud.Font = new Font("Segoe UI", 9F);
        cmbBaud.FormattingEnabled = true;
        cmbBaud.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
        cmbBaud.Location = new Point(210, 48);
        cmbBaud.Name = "cmbBaud";
        cmbBaud.Size = new Size(90, 23);
        cmbBaud.TabIndex = 4;

        // btnConnect
        btnConnect.BackColor = Color.FromArgb(40, 167, 69);
        btnConnect.FlatStyle = FlatStyle.Flat;
        btnConnect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnConnect.ForeColor = Color.White;
        btnConnect.Location = new Point(315, 44);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(110, 30);
        btnConnect.TabIndex = 5;
        btnConnect.Text = "Hubungkan";
        btnConnect.UseVisualStyleBackColor = false;
        btnConnect.Click += btnConnect_Click;

        // btnSimulasi
        btnSimulasi.BackColor = Color.FromArgb(108, 117, 125);
        btnSimulasi.FlatStyle = FlatStyle.Flat;
        btnSimulasi.Font = new Font("Segoe UI", 9F);
        btnSimulasi.ForeColor = Color.White;
        btnSimulasi.Location = new Point(440, 44);
        btnSimulasi.Name = "btnSimulasi";
        btnSimulasi.Size = new Size(165, 30);
        btnSimulasi.TabIndex = 6;
        btnSimulasi.Text = "Mulai Simulasi Sensor";
        btnSimulasi.UseVisualStyleBackColor = false;
        btnSimulasi.Click += btnSimulasi_Click;

        // 
        // grpMonitoring
        // 
        grpMonitoring.Controls.Add(lblSuhuTitle);
        grpMonitoring.Controls.Add(lblSuhu);
        grpMonitoring.Controls.Add(lblKlasifikasiTitle);
        grpMonitoring.Controls.Add(lblKlasifikasi);
        grpMonitoring.Controls.Add(lblStatus);
        grpMonitoring.Controls.Add(btnStartLogging);
        grpMonitoring.Controls.Add(lblLogStatus);
        grpMonitoring.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpMonitoring.Location = new Point(12, 105);
        grpMonitoring.Name = "grpMonitoring";
        grpMonitoring.Size = new Size(700, 150);
        grpMonitoring.TabIndex = 1;
        grpMonitoring.TabStop = false;
        grpMonitoring.Text = "Monitoring & Prediksi Suhu (ML.NET)";

        // lblSuhuTitle
        lblSuhuTitle.AutoSize = true;
        lblSuhuTitle.Font = new Font("Segoe UI", 9.5F);
        lblSuhuTitle.Location = new Point(20, 25);
        lblSuhuTitle.Name = "lblSuhuTitle";
        lblSuhuTitle.Size = new Size(135, 17);
        lblSuhuTitle.TabIndex = 0;
        lblSuhuTitle.Text = "Suhu Terbaca (ESP32):";

        // lblSuhu
        lblSuhu.AutoSize = true;
        lblSuhu.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        lblSuhu.ForeColor = Color.FromArgb(0, 122, 255);
        lblSuhu.Location = new Point(18, 48);
        lblSuhu.Name = "lblSuhu";
        lblSuhu.Size = new Size(136, 47);
        lblSuhu.TabIndex = 1;
        lblSuhu.Text = "-- °C";

        // lblKlasifikasiTitle
        lblKlasifikasiTitle.AutoSize = true;
        lblKlasifikasiTitle.Font = new Font("Segoe UI", 9.5F);
        lblKlasifikasiTitle.Location = new Point(240, 25);
        lblKlasifikasiTitle.Name = "lblKlasifikasiTitle";
        lblKlasifikasiTitle.Size = new Size(110, 17);
        lblKlasifikasiTitle.TabIndex = 2;
        lblKlasifikasiTitle.Text = "Prediksi ML.NET:";

        // lblKlasifikasi
        lblKlasifikasi.AutoSize = true;
        lblKlasifikasi.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblKlasifikasi.ForeColor = Color.Gray;
        lblKlasifikasi.Location = new Point(238, 48);
        lblKlasifikasi.Name = "lblKlasifikasi";
        lblKlasifikasi.Size = new Size(100, 45);
        lblKlasifikasi.TabIndex = 3;
        lblKlasifikasi.Text = "--";

        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.ForeColor = Color.Gray;
        lblStatus.Location = new Point(20, 115);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(200, 19);
        lblStatus.TabIndex = 4;
        lblStatus.Text = "Status: Belum Terhubung";

        // btnStartLogging
        btnStartLogging.BackColor = Color.FromArgb(0, 123, 255);
        btnStartLogging.FlatStyle = FlatStyle.Flat;
        btnStartLogging.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnStartLogging.ForeColor = Color.White;
        btnStartLogging.Location = new Point(460, 48);
        btnStartLogging.Name = "btnStartLogging";
        btnStartLogging.Size = new Size(190, 34);
        btnStartLogging.TabIndex = 5;
        btnStartLogging.Text = "Mulai Logging CSV";
        btnStartLogging.UseVisualStyleBackColor = false;
        btnStartLogging.Click += btnStartLogging_Click;

        // lblLogStatus
        lblLogStatus.AutoSize = true;
        lblLogStatus.Font = new Font("Segoe UI", 8.5F);
        lblLogStatus.ForeColor = Color.Gray;
        lblLogStatus.Location = new Point(460, 90);
        lblLogStatus.Name = "lblLogStatus";
        lblLogStatus.Size = new Size(165, 15);
        lblLogStatus.TabIndex = 6;
        lblLogStatus.Text = "Logging: Tidak Aktif (data_suhu.csv)";

        // 
        // grpAktuator
        // 
        grpAktuator.Controls.Add(chkOtomatis);
        grpAktuator.Controls.Add(lblMode);
        grpAktuator.Controls.Add(lblAktuator);
        grpAktuator.Controls.Add(btnManualOn);
        grpAktuator.Controls.Add(btnManualOff);
        grpAktuator.Controls.Add(lblPwmTitle);
        grpAktuator.Controls.Add(trackPWM);
        grpAktuator.Controls.Add(lblPWM);
        grpAktuator.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpAktuator.Location = new Point(12, 263);
        grpAktuator.Name = "grpAktuator";
        grpAktuator.Size = new Size(700, 130);
        grpAktuator.TabIndex = 2;
        grpAktuator.TabStop = false;
        grpAktuator.Text = "Kendali Aktuator Fan & Alarm (Bab 14: Otomatis & Manual)";

        // chkOtomatis
        chkOtomatis.AutoSize = true;
        chkOtomatis.Checked = true;
        chkOtomatis.CheckState = CheckState.Checked;
        chkOtomatis.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        chkOtomatis.Location = new Point(20, 28);
        chkOtomatis.Name = "chkOtomatis";
        chkOtomatis.Size = new Size(185, 21);
        chkOtomatis.TabIndex = 0;
        chkOtomatis.Text = "Mode Otomatis (ML.NET)";
        chkOtomatis.UseVisualStyleBackColor = true;
        chkOtomatis.CheckedChanged += chkOtomatis_CheckedChanged;

        // lblMode
        lblMode.AutoSize = true;
        lblMode.Font = new Font("Segoe UI", 9F);
        lblMode.ForeColor = Color.FromArgb(0, 123, 255);
        lblMode.Location = new Point(20, 56);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(215, 15);
        lblMode.TabIndex = 1;
        lblMode.Text = "Mode Aktif: OTOMATIS (Prediksi ML)";

        // lblAktuator
        lblAktuator.AutoSize = true;
        lblAktuator.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAktuator.ForeColor = Color.Gray;
        lblAktuator.Location = new Point(20, 88);
        lblAktuator.Name = "lblAktuator";
        lblAktuator.Size = new Size(150, 19);
        lblAktuator.TabIndex = 2;
        lblAktuator.Text = "Status Aktuator: STANDBY";

        // btnManualOn
        btnManualOn.BackColor = Color.FromArgb(40, 167, 69);
        btnManualOn.Enabled = false;
        btnManualOn.FlatStyle = FlatStyle.Flat;
        btnManualOn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnManualOn.ForeColor = Color.White;
        btnManualOn.Location = new Point(300, 28);
        btnManualOn.Name = "btnManualOn";
        btnManualOn.Size = new Size(110, 32);
        btnManualOn.TabIndex = 3;
        btnManualOn.Text = "Fan ON";
        btnManualOn.UseVisualStyleBackColor = false;
        btnManualOn.Click += btnManualOn_Click;

        // btnManualOff
        btnManualOff.BackColor = Color.FromArgb(220, 53, 69);
        btnManualOff.Enabled = false;
        btnManualOff.FlatStyle = FlatStyle.Flat;
        btnManualOff.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnManualOff.ForeColor = Color.White;
        btnManualOff.Location = new Point(420, 28);
        btnManualOff.Name = "btnManualOff";
        btnManualOff.Size = new Size(110, 32);
        btnManualOff.TabIndex = 4;
        btnManualOff.Text = "Fan OFF";
        btnManualOff.UseVisualStyleBackColor = false;
        btnManualOff.Click += btnManualOff_Click;

        // lblPwmTitle
        lblPwmTitle.AutoSize = true;
        lblPwmTitle.Font = new Font("Segoe UI", 9F);
        lblPwmTitle.Location = new Point(300, 72);
        lblPwmTitle.Name = "lblPwmTitle";
        lblPwmTitle.Size = new Size(135, 15);
        lblPwmTitle.TabIndex = 5;
        lblPwmTitle.Text = "Kecepatan Fan (PWM):";

        // trackPWM
        trackPWM.Enabled = false;
        trackPWM.Location = new Point(440, 68);
        trackPWM.Maximum = 255;
        trackPWM.Name = "trackPWM";
        trackPWM.Size = new Size(155, 45);
        trackPWM.TabIndex = 6;
        trackPWM.TickFrequency = 25;
        trackPWM.Scroll += trackPWM_Scroll;

        // lblPWM
        lblPWM.AutoSize = true;
        lblPWM.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPWM.Location = new Point(600, 72);
        lblPWM.Name = "lblPWM";
        lblPWM.Size = new Size(80, 15);
        lblPWM.TabIndex = 7;
        lblPWM.Text = "PWM: 0 (0%)";

        // 
        // grpLog
        // 
        grpLog.Controls.Add(txtLog);
        grpLog.Controls.Add(btnClearLog);
        grpLog.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpLog.Location = new Point(12, 402);
        grpLog.Name = "grpLog";
        grpLog.Size = new Size(700, 215);
        grpLog.TabIndex = 3;
        grpLog.TabStop = false;
        grpLog.Text = "Log Aktivitas, Prediksi ML & Perintah Serial";

        // txtLog
        txtLog.BackColor = Color.FromArgb(30, 30, 30);
        txtLog.Font = new Font("Consolas", 9.5F);
        txtLog.ForeColor = Color.LimeGreen;
        txtLog.Location = new Point(15, 24);
        txtLog.Multiline = true;
        txtLog.Name = "txtLog";
        txtLog.ReadOnly = true;
        txtLog.ScrollBars = ScrollBars.Vertical;
        txtLog.Size = new Size(670, 148);
        txtLog.TabIndex = 0;

        // btnClearLog
        btnClearLog.Font = new Font("Segoe UI", 8.5F);
        btnClearLog.Location = new Point(15, 179);
        btnClearLog.Name = "btnClearLog";
        btnClearLog.Size = new Size(100, 26);
        btnClearLog.TabIndex = 1;
        btnClearLog.Text = "Bersihkan Log";
        btnClearLog.UseVisualStyleBackColor = true;
        btnClearLog.Click += btnClearLog_Click;

        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(724, 629);
        Controls.Add(grpLog);
        Controls.Add(grpAktuator);
        Controls.Add(grpMonitoring);
        Controls.Add(grpConnection);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "GudangMonitorApp - Bab 14 (ML.NET + Kendali Aktuator ESP32)";
        FormClosing += Form1_FormClosing;
        Load += Form1_Load;
        grpConnection.ResumeLayout(false);
        grpConnection.PerformLayout();
        grpMonitoring.ResumeLayout(false);
        grpMonitoring.PerformLayout();
        grpAktuator.ResumeLayout(false);
        grpAktuator.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trackPWM).EndInit();
        grpLog.ResumeLayout(false);
        grpLog.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
