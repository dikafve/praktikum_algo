using Microsoft.ML.Data;

namespace ModelLatih;

public class TemperaturePrediction
{
    [ColumnName("PredictedLabel")]
    public string Prediction { get; set; } = string.Empty;

    [ColumnName("Score")]
    public float[] Score { get; set; } = Array.Empty<float>();
}
