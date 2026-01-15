using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LaptopStore.Web.Data;
using LaptopStore.Web.Models;

namespace LaptopStore.Web.Controllers
{
    public class OrderItemsController : Controller
    {
        private readonly LaptopStoreContext _context;

        public OrderItemsController(LaptopStoreContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var laptopStoreContext = _context.OrderItems
                .Include(o => o.Order)          // <-- Aduce Clientul
                .Include(o => o.Laptop)         // <-- Aduce Laptopul
                    .ThenInclude(l => l.Brand); // <-- Aduce Brandul (Dell, Apple)

            return View(await laptopStoreContext.ToListAsync());
        }


        public IActionResult Create()
        {

            var laptops = _context.Laptops.Include(l => l.Brand).ToList();

            // 2. Creăm o listă "virtuală" pentru Dropdown
            var laptopDropdownList = laptops.Select(l => new
            {
                Id = l.LaptopId,
 
                FullName = $"{l.Brand?.Name} {l.Model} ({l.Price} €)"
            });

            ViewData["LaptopId"] = new SelectList(laptopDropdownList, "Id", "FullName");

            // Lista pentru clienți rămâne la fel
            ViewData["OrderId"] = new SelectList(_context.Orders, "OrderId", "CustomerName");

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderItemId,OrderId,LaptopId,Quantity")] OrderItem orderItem)
        {
      
            if (orderItem.OrderId != 0 && orderItem.LaptopId != 0)
            {
                _context.Add(orderItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

   
            ViewData["LaptopId"] = new SelectList(_context.Laptops, "LaptopId", "Price", orderItem.LaptopId);
            ViewData["OrderId"] = new SelectList(_context.Orders, "OrderId", "CustomerName", orderItem.OrderId);
            return View(orderItem);
        }


        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var orderItem = await _context.OrderItems.FindAsync(id);
            if (orderItem == null) return NotFound();

           
            var laptops = _context.Laptops.Include(l => l.Brand).ToList();

            var laptopDropdownList = laptops.Select(l => new
            {
                Id = l.LaptopId,
          
                FullName = $"{l.Brand?.Name} {l.Model} ({l.Price} €)"
            });

         
            ViewData["LaptopId"] = new SelectList(laptopDropdownList, "Id", "FullName", orderItem.LaptopId);
     

            ViewData["OrderId"] = new SelectList(_context.Orders, "OrderId", "CustomerName", orderItem.OrderId);
            return View(orderItem);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrderItemId,OrderId,LaptopId,Quantity")] OrderItem orderItem)
        {
            if (id != orderItem.OrderItemId) return NotFound();

            if (orderItem.OrderId != 0) 
            {
                try
                {
                    _context.Update(orderItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.OrderItems.Any(e => e.OrderItemId == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["LaptopId"] = new SelectList(_context.Laptops, "LaptopId", "Price", orderItem.LaptopId);
            ViewData["OrderId"] = new SelectList(_context.Orders, "OrderId", "CustomerName", orderItem.OrderId);
            return View(orderItem);
        }

    
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var orderItem = await _context.OrderItems
                .Include(o => o.Laptop)
                .Include(o => o.Order)
                .FirstOrDefaultAsync(m => m.OrderItemId == id);
            if (orderItem == null) return NotFound();

            return View(orderItem);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var orderItem = await _context.OrderItems.FindAsync(id);
            if (orderItem != null) _context.OrderItems.Remove(orderItem);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}