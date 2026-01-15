using LaptopStore.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace LaptopStore.Web.Controllers
{
    public class PredictionController : Controller
    {
    
        private readonly string _apiUrl = "https://localhost:7047/api/Prediction";

        public IActionResult Index()
        {
            return View(new LaptopPredictionViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(LaptopPredictionViewModel model)
        {
            using (var client = new HttpClient())
            {
               
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

               
                var response = await client.PostAsync(_apiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                  
                    var responseString = await response.Content.ReadAsStringAsync();

                    
                    dynamic result = JsonConvert.DeserializeObject(responseString);

                   
                    model.PredictedPrice = result.predictedPrice;
                }
                else
                {
                   
                    ModelState.AddModelError("", "Nu am putut contacta API-ul. Verifică dacă proiectul API rulează.");
                }
            }

            return View(model);
        }
    }
}