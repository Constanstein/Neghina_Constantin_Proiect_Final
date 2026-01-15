using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using LaptopStore.gRPC.Data;
using Microsoft.EntityFrameworkCore;
using LaptopStore.gRPC;

namespace LaptopStore.gRPC.Services
{

    public class BrandService : LaptopStore.gRPC.BrandService.BrandServiceBase
    {
        private readonly GrpcDbContext _context;

        public BrandService(GrpcDbContext context)
        {
            _context = context;
        }

        public override async Task<BrandList> GetAllBrands(Empty request, ServerCallContext context)
        {
         
            var brandsFromDb = await _context.Brands.ToListAsync();

          
            var response = new BrandList();
            foreach (var b in brandsFromDb)
            {
                response.Brands.Add(new BrandModel
                {
                    Id = b.BrandId,
                    Name = b.Name
                });
            }

            return response;
        }

        public override async Task<BrandModel> CreateBrand(BrandModel request, ServerCallContext context)
        {
         
            var newBrand = new Brand
            {
                Name = request.Name
            };

            
            _context.Brands.Add(newBrand);
            await _context.SaveChangesAsync();

      
            return new BrandModel
            {
                Id = newBrand.BrandId,
                Name = newBrand.Name
            };
        }

        public override async Task<BoolReply> DeleteBrand(BrandIdRequest request, ServerCallContext context)
        {
            var brand = await _context.Brands.FindAsync(request.Id);
            if (brand == null)
            {
                return new BoolReply { Success = false };
            }

            _context.Brands.Remove(brand);
            await _context.SaveChangesAsync();

            return new BoolReply { Success = true };
        }
    }
}