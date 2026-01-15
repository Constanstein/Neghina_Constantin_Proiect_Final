using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using LaptopStore.API.MLModels;

namespace LaptopStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PredictionController : ControllerBase
    {
        private readonly string _modelPath;
        private readonly MLContext _mlContext;

        public PredictionController()
        {
            _mlContext = new MLContext();

            _modelPath = Path.Combine(AppContext.BaseDirectory, "LaptopPriceModel.zip");
        }

        [HttpPost]
        public ActionResult<LaptopPrediction> Predict([FromBody] LaptopData input)
        {
      
            if (!System.IO.File.Exists(_modelPath))
            {
                return BadRequest("Eroare: Modelul nu a fost găsit. Asigură-te că a fost antrenat.");
            }

          
            ITransformer loadedModel = _mlContext.Model.Load(_modelPath, out var modelInputSchema);

            var predictionEngine = _mlContext.Model.CreatePredictionEngine<LaptopData, LaptopPrediction>(loadedModel);

            var prediction = predictionEngine.Predict(input);


            return Ok(prediction);
        }
    }
}