using Microsoft.ML.Data;

namespace LaptopStore.API.MLModels
{
    public class LaptopPrediction
    {
        [ColumnName("Score")]
        public float PredictedPrice { get; set; }
    }
}