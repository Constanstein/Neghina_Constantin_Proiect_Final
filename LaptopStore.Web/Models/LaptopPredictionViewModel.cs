namespace LaptopStore.Web.Models
{
    public class LaptopPredictionViewModel
    {
     
        public string Company { get; set; }
        public string TypeName { get; set; }
        public float Inches { get; set; }
        public float Ram { get; set; }
        public float Weight { get; set; }

      
        public float PredictedPrice { get; set; }
    }
}