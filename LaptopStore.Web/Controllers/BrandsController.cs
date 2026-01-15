using LaptopStore.gRPC; 
using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Web.Controllers
{
    public class BrandsController : Controller
    {
        private readonly BrandService.BrandServiceClient _grpcClient;

        public BrandsController(BrandService.BrandServiceClient grpcClient)
        {
            _grpcClient = grpcClient;
        }

 
        public async Task<IActionResult> Index()
        {
   
            var response = await _grpcClient.GetAllBrandsAsync(new Empty());

   
            return View(response.Brands);
        }


        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(string name)
        {

            var request = new BrandModel { Name = name };


            await _grpcClient.CreateBrandAsync(request);

            return RedirectToAction("Index");
        }

     
        [HttpPost] 
        public async Task<IActionResult> Delete(int id)
        {
            var request = new BrandIdRequest { Id = id };

            await _grpcClient.DeleteBrandAsync(request);

            return RedirectToAction("Index");
        }
    }
}