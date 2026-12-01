using Microsoft.ML.Data;

namespace Modul14_GudangOOP;

public class TemperaturePrediction
{
    [ColumnName("PredictedLabel")]
    public string Prediction { get; set; } = string.Empty;

    [ColumnName("Score")]
    public float[] Score { get; set; } = Array.Empty<float>();
}
