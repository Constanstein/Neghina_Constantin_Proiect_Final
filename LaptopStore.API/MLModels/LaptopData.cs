using Microsoft.ML.Data;

namespace LaptopStore.API.MLModels
{
    public class LaptopData
    {
        [LoadColumn(0)]
        public string Company { get; set; }

        [LoadColumn(2)]
        public string TypeName { get; set; }

        [LoadColumn(3)]
        public float Inches { get; set; }

        [LoadColumn(4)]
        public float Ram { get; set; }

        [LoadColumn(6)]
        public float Weight { get; set; }

        [LoadColumn(7)]
        public float Price { get; set; } 
    }
}