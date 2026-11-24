using System;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Modul12_GudangOOP;

public partial class Form1 : Form
{
    private SerialPort? serial;
    private bool isLogging = false;
    private readonly string logFilePath = "data_suhu.csv";

    // Timer untuk simulasi tanpa hardware ESP32 fisik
    private System.Windows.Forms.Timer? simulationTimer;
    private bool isSimulating = false;
    private readonly Random random = new Random();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        RefreshComPorts();
        if (cmbBaud.Items.Count > 0 && cmbBaud.SelectedIndex < 0)
        {
            cmbBaud.SelectedIndex = 0; // Default 9600
        }

        AppendLog("Aplikasi GudangMonitorApp (Bab 12) siap.");
        AppendLog("Pilih Port COM ESP32 lalu klik 'Hubungkan', atau klik 'Mulai Simulasi Sensor' untuk pengujian.");
    }

    private void RefreshComPorts()
    {
        cmbPort.Items.Clear();
        string[] ports = SerialPort.GetPortNames();
        if (ports.Length > 0)
        {
            cmbPort.Items.AddRange(ports);
            cmbPort.SelectedIndex = 0;
            AppendLog($"Terdeteksi {ports.Length} COM port: {string.Join(", ", ports)}");
        }
        else
        {
            AppendLog("Tidak ada COM port terdeteksi. Hubungkan ESP32 atau gunakan mode simulasi.");
        }
    }

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        RefreshComPorts();
    }

    private void btnConnect_Click(object sender, EventArgs e)
    {
        if (serial == null || !serial.IsOpen)
        {
            // Buka koneksi serial
            if (cmbPort.SelectedItem == null)
            {
                MessageBox.Show(
                    "Pilih COM Port terlebih dahulu!\nJika tidak ada ESP32 terhubung, gunakan tombol 'Mulai Simulasi Sensor'.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                string portName = cmbPort.SelectedItem.ToString()!;
                int baudRate = int.Parse(cmbBaud.SelectedItem?.ToString() ?? "9600");

                serial = new SerialPort(portName, baudRate);
                serial.DataReceived += Serial_DataReceived;
                serial.Open();

                btnConnect.Text = "Putuskan";
                btnConnect.BackColor = Color.FromArgb(220, 53, 69); // Merah
                cmbPort.Enabled = false;
                cmbBaud.Enabled = false;
                btnRefresh.Enabled = false;

                lblStatus.Text = $"Status: Terhubung ({portName} @ {baudRate} bps)";
                lblStatus.ForeColor = Color.FromArgb(40, 167, 69);

                AppendLog($"[KONEKSI] Berhasil terhubung ke {portName} pada baud rate {baudRate}.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Gagal membuka koneksi serial: {ex.Message}",
                    "Error Koneksi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                AppendLog($"[ERROR] Gagal koneksi serial: {ex.Message}");
            }
        }
        else
        {
            // Tutup koneksi serial
            CloseSerialConnection();
        }
    }

    private void CloseSerialConnection()
    {
        try
        {
            if (serial != null)
            {
                serial.DataReceived -= Serial_DataReceived;
                if (serial.IsOpen)
                {
                    serial.Close();
                }
                serial.Dispose();
                serial = null;
            }

            btnConnect.Text = "Hubungkan";
            btnConnect.BackColor = Color.FromArgb(40, 167, 69); // Hijau
            cmbPort.Enabled = true;
            cmbBaud.Enabled = true;
            btnRefresh.Enabled = true;

            lblStatus.Text = "Status: Terputus";
            lblStatus.ForeColor = Color.Gray;

            AppendLog("[KONEKSI] Port serial ditutup.");
        }
        catch (Exception ex)
        {
            AppendLog($"[ERROR] Gagal menutup port: {ex.Message}");
        }
    }

    private void Serial_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        try
        {
            if (serial != null && serial.IsOpen)
            {
                string rawData = serial.ReadLine();
                // Kirim ke UI thread via Invoke
                if (!IsDisposed && IsHandleCreated)
                {
                    this.Invoke(new MethodInvoker(() =>
                    {
                        ProcessTemperatureData(rawData.Trim());
                    }));
                }
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed && IsHandleCreated)
            {
                this.Invoke(new MethodInvoker(() =>
                {
                    AppendLog($"[SERIAL RX ERROR] {ex.Message}");
                }));
            }
        }
    }

    private void ProcessTemperatureData(string data)
    {
        if (string.IsNullOrWhiteSpace(data)) return;

        // Log mentah ke textbox
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        AppendLog($"{timestamp} | Serial: {data}");

        // Parsing nilai suhu numerik
        // Contoh format data dari ESP32: "Suhu: 36.2" atau "36.2" atau "Temp: 38.5 C"
        float suhuNilai = 0f;
        bool parseSuccess = false;

        Match match = Regex.Match(data, @"[-+]?[0-9]*\.?[0-9]+");
        if (match.Success && float.TryParse(match.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out float parsed))
        {
            suhuNilai = parsed;
            parseSuccess = true;
        }

        string klasifikasi = "Unknown";
        if (parseSuccess)
        {
            lblSuhu.Text = $"{suhuNilai:F1} °C";

            // Klasifikasi Suhu: Threshold Gudang (Normal vs Bahaya)
            // Sesuai Capaian Pembelajaran Bab 12: klasifikasi suhu (normal vs. bahaya)
            if (suhuNilai >= 38.0f)
            {
                klasifikasi = "Bahaya";
                lblStatus.Text = $"Status: BAHAYA (Suhu Panas: {suhuNilai:F1} °C)";
                lblStatus.ForeColor = Color.Red;
                lblSuhu.ForeColor = Color.Red;
            }
            else if (suhuNilai <= 15.0f)
            {
                klasifikasi = "Bahaya";
                lblStatus.Text = $"Status: BAHAYA (Suhu Terlalu Dingin: {suhuNilai:F1} °C)";
                lblStatus.ForeColor = Color.DarkOrange;
                lblSuhu.ForeColor = Color.DarkOrange;
            }
            else
            {
                klasifikasi = "Normal";
                lblStatus.Text = $"Status: NORMAL ({suhuNilai:F1} °C)";
                lblStatus.ForeColor = Color.FromArgb(40, 167, 69);
                lblSuhu.ForeColor = Color.FromArgb(0, 122, 255);
            }
        }
        else
        {
            lblSuhu.Text = data;
        }

        // Catat ke file dataset CSV jika logging aktif (Langkah 5)
        if (isLogging)
        {
            try
            {
                string csvLine = $"{timestamp},{suhuNilai:F1},{klasifikasi},{data}\n";
                File.AppendAllText(logFilePath, csvLine);
            }
            catch (Exception ex)
            {
                AppendLog($"[LOGGING ERROR] Gagal menulis ke CSV: {ex.Message}");
            }
        }
    }

    private void btnStartLogging_Click(object sender, EventArgs e)
    {
        isLogging = !isLogging;
        if (isLogging)
        {
            try
            {
                // Inisialisasi header jika file belum ada
                if (!File.Exists(logFilePath))
                {
                    File.WriteAllText(logFilePath, "Timestamp,Suhu,Klasifikasi,RawData\n");
                }

                btnStartLogging.Text = "Hentikan Logging";
                btnStartLogging.BackColor = Color.FromArgb(220, 53, 69);
                lblLogStatus.Text = $"Logging: AKTIF -> {Path.GetFullPath(logFilePath)}";
                lblLogStatus.ForeColor = Color.FromArgb(40, 167, 69);
                AppendLog($"[LOGGING] Pencatatan dataset CSV diaktifkan ke: {logFilePath}");
            }
            catch (Exception ex)
            {
                isLogging = false;
                MessageBox.Show($"Gagal memulai logging: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else
        {
            btnStartLogging.Text = "Mulai Logging CSV";
            btnStartLogging.BackColor = Color.FromArgb(0, 123, 255);
            lblLogStatus.Text = "Logging: Tidak Aktif (data_suhu.csv)";
            lblLogStatus.ForeColor = Color.Gray;
            AppendLog("[LOGGING] Pencatatan dataset CSV dinonaktifkan.");
        }
    }

    private void btnSimulasi_Click(object sender, EventArgs e)
    {
        isSimulating = !isSimulating;
        if (isSimulating)
        {
            if (simulationTimer == null)
            {
                simulationTimer = new System.Windows.Forms.Timer();
                simulationTimer.Interval = 2000; // Kirim tiap 2 detik sesuai bab 12
                simulationTimer.Tick += SimulationTimer_Tick;
            }

            simulationTimer.Start();
            btnSimulasi.Text = "Stop Simulasi";
            btnSimulasi.BackColor = Color.FromArgb(220, 53, 69);
            lblStatus.Text = "Status: Simulasi Data Sensor Berjalan";
            lblStatus.ForeColor = Color.FromArgb(0, 122, 255);
            AppendLog("[SIMULASI] Mode simulasi ESP32 diaktifkan (kirim data tiap 2 detik).");
        }
        else
        {
            simulationTimer?.Stop();
            btnSimulasi.Text = "Mulai Simulasi Sensor";
            btnSimulasi.BackColor = Color.FromArgb(108, 117, 125);
            if (serial == null || !serial.IsOpen)
            {
                lblStatus.Text = "Status: Belum Terhubung";
                lblStatus.ForeColor = Color.Gray;
            }
            AppendLog("[SIMULASI] Mode simulasi ESP32 dihentikan.");
        }
    }

    private void SimulationTimer_Tick(object? sender, EventArgs e)
    {
        // Simulasi suhu acak antara 30.0 s.d 42.0 C
        float simSuhu = (float)(random.NextDouble() * (42.0 - 30.0) + 30.0);
        string dataSimulasi = $"Suhu: {simSuhu:F1}";
        ProcessTemperatureData(dataSimulasi);
    }

    private void btnClearLog_Click(object sender, EventArgs e)
    {
        txtLog.Clear();
    }

    private void AppendLog(string message)
    {
        if (txtLog.IsDisposed) return;
        txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\r\n");
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        simulationTimer?.Stop();
        CloseSerialConnection();
    }
}
