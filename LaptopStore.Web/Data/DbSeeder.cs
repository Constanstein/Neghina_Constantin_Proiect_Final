using LaptopStore.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace LaptopStore.Web.Data
{
    public static class DbSeeder
    {
        public static void Initialize(LaptopStoreContext context)
        {
            context.Database.EnsureCreated();

         
            if (!context.Laptops.Any())
            {
             
                return;
            }

         
            if (!context.Orders.Any())
            {
                var laptops = context.Laptops.Take(5).ToList(); 

                var orders = new Order[]
                {
                    new Order { CustomerName = "Popescu Ion", Address = "Str. Libertatii 1", OrderDate = DateTime.Now.AddDays(-10) },
                    new Order { CustomerName = "Ionescu Maria", Address = "Cluj-Napoca, Centru", OrderDate = DateTime.Now.AddDays(-5) },
                    new Order { CustomerName = "Georgescu Vlad", Address = "Bucuresti, Sector 1", OrderDate = DateTime.Now.AddDays(-1) }
                };

                context.Orders.AddRange(orders);
                context.SaveChanges(); 

                var orderItems = new OrderItem[]
                {
        
                    new OrderItem { OrderId = orders[0].OrderId, LaptopId = laptops[0].LaptopId, Quantity = 1 },
        
                    new OrderItem { OrderId = orders[1].OrderId, LaptopId = laptops[1].LaptopId, Quantity = 1 },
                    new OrderItem { OrderId = orders[1].OrderId, LaptopId = laptops[2].LaptopId, Quantity = 2 },
                    // Comanda 3
                    new OrderItem { OrderId = orders[2].OrderId, LaptopId = laptops[3].LaptopId, Quantity = 5 }
                };

                context.OrderItems.AddRange(orderItems);
                context.SaveChanges();
            }
        }
    }
}