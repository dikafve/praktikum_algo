using Microsoft.ML;
using ModelLatih;

Console.WriteLine("=== Pelatihan Model Klasifikasi Suhu ML.NET (Bab 13) ===");

var context = new MLContext(seed: 42);

// Cari lokasi temperature_data.csv (di folder saat ini atau folder parent Modul13)
string datasetPath = File.Exists("temperature_data.csv")
    ? "temperature_data.csv"
    : Path.Combine("..", "temperature_data.csv");

if (!File.Exists(datasetPath))
{
    Console.WriteLine($"Error: Dataset '{datasetPath}' tidak ditemukan!");
    return;
}

Console.WriteLine($"Memuat dataset dari: {Path.GetFullPath(datasetPath)}");
var data = context.Data.LoadFromTextFile<TemperatureData>(
    path: datasetPath,
    hasHeader: true,
    separatorChar: ',');

// Pipeline training sesuai modul Bab 13
var pipeline = context.Transforms.Conversion.MapValueToKey("Label")
    .Append(context.Transforms.Concatenate("Features", "Temperature"))
    .Append(context.MulticlassClassification.Trainers.SdcaMaximumEntropy())
    .Append(context.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

Console.WriteLine("Melatih model SdcaMaximumEntropy...");
var model = pipeline.Fit(data);

// Evaluasi sederhana pada data training
var predictions = model.Transform(data);
var metrics = context.MulticlassClassification.Evaluate(predictions);
Console.WriteLine($"Akurasi Micro: {metrics.MicroAccuracy:P2}");
Console.WriteLine($"Akurasi Macro: {metrics.MacroAccuracy:P2}");

// Uji prediksi beberapa sampel suhu
var predEngine = context.Model.CreatePredictionEngine<TemperatureData, TemperaturePrediction>(model);
float[] testTemps = { 25.5f, 30.5f, 34.5f, 35.5f, 37.8f, 44.0f };
Console.WriteLine("\n--- Uji Prediksi Sampel ---");
foreach (var temp in testTemps)
{
    var result = predEngine.Predict(new TemperatureData { Temperature = temp });
    Console.WriteLine($"Suhu: {temp:F1}°C -> Prediksi: {result.Prediction}");
}

// Simpan model ke folder output & parent (agar langsung dipakai aplikasi GUI)
string modelOutLocal = "TemperatureModel.zip";
context.Model.Save(model, data.Schema, modelOutLocal);
Console.WriteLine($"\nModel disimpan ke: {Path.GetFullPath(modelOutLocal)}");

string parentModelPath = Path.Combine("..", "TemperatureModel.zip");
if (Directory.Exists("..") && Path.GetFullPath(modelOutLocal) != Path.GetFullPath(parentModelPath))
{
    context.Model.Save(model, data.Schema, parentModelPath);
    Console.WriteLine($"Model juga disalin ke: {Path.GetFullPath(parentModelPath)}");
}

Console.WriteLine("\nTraining selesai!");
