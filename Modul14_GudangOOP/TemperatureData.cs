using Microsoft.ML.Data;

namespace Modul14_GudangOOP;

public class TemperatureData
{
    [LoadColumn(0)]
    public float Temperature { get; set; }

    [LoadColumn(1)]
    public string Label { get; set; } = string.Empty;
}
