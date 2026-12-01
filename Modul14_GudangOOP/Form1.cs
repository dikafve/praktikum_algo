using System;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.ML;

namespace Modul14_GudangOOP;

public partial class Form1 : Form
{
    private SerialPort? serial;
    private bool isLogging = false;
    private readonly string logFilePath = "data_suhu.csv";

    // ML.NET components (Bab 13-14)
    private MLContext? mlContext;
    private PredictionEngine<TemperatureData, TemperaturePrediction>? predEngine;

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

        LoadMLModel();
        UpdateModeUI();

        AppendLog("Aplikasi GudangMonitorApp (Bab 14 - ML.NET + Kendali Aktuator Fan/Alarm) siap.");
        AppendLog("Pilih Port COM ESP32 lalu klik 'Hubungkan', atau klik 'Mulai Simulasi Sensor'.");
    }

    private void LoadMLModel()
    {
        try
        {
            mlContext = new MLContext(seed: 42);
            string modelPath = FindFile("TemperatureModel.zip");

            if (File.Exists(modelPath))
            {
                ITransformer model = mlContext.Model.Load(modelPath, out _);
                predEngine = mlContext.Model.CreatePredictionEngine<TemperatureData, TemperaturePrediction>(model);
                AppendLog($"[ML.NET] Model berhasil dimuat dari: {Path.GetFileName(modelPath)}");
            }
            else
            {
                string csvPath = FindFile("temperature_data.csv");
                if (File.Exists(csvPath))
                {
                    AppendLog("[ML.NET] Melatih model dari temperature_data.csv...");
                    var data = mlContext.Data.LoadFromTextFile<TemperatureData>(csvPath, hasHeader: true, separatorChar: ',');
                    var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label")
                        .Append(mlContext.Transforms.Concatenate("Features", "Temperature"))
                        .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy())
                        .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));
                    var model = pipeline.Fit(data);
                    mlContext.Model.Save(model, data.Schema, "TemperatureModel.zip");
                    predEngine = mlContext.Model.CreatePredictionEngine<TemperatureData, TemperaturePrediction>(model);
                    AppendLog("[ML.NET] Model berhasil dilatih dan disimpan ke TemperatureModel.zip.");
                }
                else
                {
                    AppendLog("[ML.NET ERROR] TemperatureModel.zip maupun temperature_data.csv tidak ditemukan!");
                }
            }
        }
        catch (Exception ex)
        {
            AppendLog($"[ML.NET ERROR] Gagal memuat model: {ex.Message}");
        }
    }

    private static string FindFile(string fileName)
    {
        if (File.Exists(fileName)) return fileName;
        string baseDirFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        if (File.Exists(baseDirFile)) return baseDirFile;
        return fileName;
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
                btnConnect.BackColor = Color.FromArgb(220, 53, 69);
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
            btnConnect.BackColor = Color.FromArgb(40, 167, 69);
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

    private void SendSerialCommand(string command)
    {
        if (serial != null && serial.IsOpen)
        {
            try
            {
                serial.WriteLine(command);
                AppendLog($"[TX -> ESP32] Mengirim perintah: {command}");
            }
            catch (Exception ex)
            {
                AppendLog($"[SERIAL TX ERROR] Gagal mengirim '{command}': {ex.Message}");
            }
        }
        else if (isSimulating)
        {
            AppendLog($"[SIMULASI TX -> ESP32] Perintah: {command}");
        }
        else
        {
            AppendLog($"[INFO] Serial belum terhubung. Perintah '{command}' tidak terkirim ke ESP32.");
        }
    }

    private void ProcessTemperatureData(string data)
    {
        if (string.IsNullOrWhiteSpace(data)) return;

        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        float suhuNilai = 0f;
        bool parseSuccess = false;

        Match match = Regex.Match(data, @"[-+]?[0-9]*\.?[0-9]+");
        if (match.Success && float.TryParse(match.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out float parsed))
        {
            suhuNilai = parsed;
            parseSuccess = true;
        }

        string hasilPrediksi = "Unknown";
        if (parseSuccess)
        {
            lblSuhu.Text = $"{suhuNilai:F1} °C";

            if (predEngine != null)
            {
                var hasil = predEngine.Predict(new TemperatureData { Temperature = suhuNilai });
                hasilPrediksi = hasil.Prediction;
            }
            else
            {
                hasilPrediksi = suhuNilai >= 37.5f ? "Danger" : "Normal";
            }

            lblKlasifikasi.Text = hasilPrediksi;

            bool isDanger = hasilPrediksi.Equals("Danger", StringComparison.OrdinalIgnoreCase);

            if (isDanger)
            {
                lblKlasifikasi.ForeColor = Color.Red;
                lblSuhu.ForeColor = Color.Red;
                lblStatus.Text = $"Status: BAHAYA - Prediksi ML.NET: {hasilPrediksi} ({suhuNilai:F1} °C)";
                lblStatus.ForeColor = Color.Red;
            }
            else
            {
                lblKlasifikasi.ForeColor = Color.FromArgb(40, 167, 69);
                lblSuhu.ForeColor = Color.FromArgb(0, 122, 255);
                lblStatus.Text = $"Status: AMAN - Prediksi ML.NET: {hasilPrediksi} ({suhuNilai:F1} °C)";
                lblStatus.ForeColor = Color.FromArgb(40, 167, 69);
            }

            AppendLog($"{timestamp} | {data} => ML.NET: [{hasilPrediksi}]");

            // Bab 14 Langkah 3: Kendali Otomatis Berdasarkan Prediksi
            if (chkOtomatis.Checked)
            {
                if (isDanger)
                {
                    SendSerialCommand("ALARM");
                    lblAktuator.Text = "Status Aktuator: ALARM & FAN ON (Otomatis)";
                    lblAktuator.ForeColor = Color.Red;
                    trackPWM.Value = 255;
                    lblPWM.Text = "PWM: 255 (100%)";
                }
                else
                {
                    SendSerialCommand("FAN_OFF");
                    lblAktuator.Text = "Status Aktuator: FAN OFF (Otomatis)";
                    lblAktuator.ForeColor = Color.FromArgb(40, 167, 69);
                    trackPWM.Value = 0;
                    lblPWM.Text = "PWM: 0 (0%)";
                }
            }
        }
        else
        {
            lblSuhu.Text = data;
            AppendLog($"{timestamp} | Data: {data}");
        }

        if (isLogging)
        {
            try
            {
                string mode = chkOtomatis.Checked ? "Auto" : "Manual";
                string csvLine = $"{timestamp},{suhuNilai.ToString("F1", CultureInfo.InvariantCulture)},{hasilPrediksi},{mode},{data}\n";
                File.AppendAllText(logFilePath, csvLine);
            }
            catch (Exception ex)
            {
                AppendLog($"[LOGGING ERROR] Gagal menulis ke CSV: {ex.Message}");
            }
        }
    }

    private void chkOtomatis_CheckedChanged(object sender, EventArgs e)
    {
        UpdateModeUI();
        string modeStr = chkOtomatis.Checked ? "OTOMATIS (Prediksi ML.NET)" : "MANUAL (Override Pengguna)";
        AppendLog($"[MODE] Beralih ke Mode {modeStr}");
    }

    private void UpdateModeUI()
    {
        bool auto = chkOtomatis.Checked;
        btnManualOn.Enabled = !auto;
        btnManualOff.Enabled = !auto;
        trackPWM.Enabled = !auto;

        if (auto)
        {
            lblMode.Text = "Mode Aktif: OTOMATIS (Prediksi ML)";
            lblMode.ForeColor = Color.FromArgb(0, 123, 255);
        }
        else
        {
            lblMode.Text = "Mode Aktif: MANUAL (Kontrol Pengguna)";
            lblMode.ForeColor = Color.DarkOrange;
        }
    }

    // Bab 14 Langkah 2: Kirim Perintah Serial Manual ke ESP32
    private void btnManualOn_Click(object sender, EventArgs e)
    {
        SendSerialCommand("FAN_ON");
        trackPWM.Value = 255;
        lblPWM.Text = "PWM: 255 (100%)";
        lblAktuator.Text = "Status Aktuator: FAN ON (Manual)";
        lblAktuator.ForeColor = Color.FromArgb(40, 167, 69);
    }

    private void btnManualOff_Click(object sender, EventArgs e)
    {
        SendSerialCommand("FAN_OFF");
        trackPWM.Value = 0;
        lblPWM.Text = "PWM: 0 (0%)";
        lblAktuator.Text = "Status Aktuator: FAN OFF (Manual)";
        lblAktuator.ForeColor = Color.Gray;
    }

    private void trackPWM_Scroll(object sender, EventArgs e)
    {
        int pwm = trackPWM.Value;
        int percent = (int)Math.Round(pwm / 255.0 * 100);
        lblPWM.Text = $"PWM: {pwm} ({percent}%)";
        SendSerialCommand($"PWM:{pwm}");

        if (pwm == 0)
        {
            lblAktuator.Text = "Status Aktuator: FAN OFF (PWM 0%)";
            lblAktuator.ForeColor = Color.Gray;
        }
        else
        {
            lblAktuator.Text = $"Status Aktuator: FAN PWM {pwm} ({percent}%)";
            lblAktuator.ForeColor = Color.FromArgb(0, 123, 255);
        }
    }

    private void btnStartLogging_Click(object sender, EventArgs e)
    {
        isLogging = !isLogging;
        if (isLogging)
        {
            try
            {
                if (!File.Exists(logFilePath))
                {
                    File.WriteAllText(logFilePath, "Timestamp,Suhu,KlasifikasiML,Mode,RawData\n");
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
                simulationTimer.Interval = 2500;
                simulationTimer.Tick += SimulationTimer_Tick;
            }

            simulationTimer.Start();
            btnSimulasi.Text = "Stop Simulasi";
            btnSimulasi.BackColor = Color.FromArgb(220, 53, 69);
            lblStatus.Text = "Status: Simulasi Data Sensor Berjalan";
            lblStatus.ForeColor = Color.FromArgb(0, 122, 255);
            AppendLog("[SIMULASI] Mode simulasi ESP32 diaktifkan (kirim data tiap 2.5 detik).");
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
        float simSuhu = (float)(random.NextDouble() * (43.0 - 28.0) + 28.0);
        string dataSimulasi = $"Suhu: {simSuhu.ToString("F1", CultureInfo.InvariantCulture)}";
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
