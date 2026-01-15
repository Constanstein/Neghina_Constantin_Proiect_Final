using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LaptopStore.Web.Data;
using LaptopStore.Web.Models;

namespace LaptopStore.Web.Controllers
{
    public class LaptopsController : Controller
    {
        private readonly LaptopStoreContext _context;

        public LaptopsController(LaptopStoreContext context)
        {
            _context = context;
        }

     
        // GET: Laptops
        public async Task<IActionResult> Index(int? brandId, int? processorId, string sortOrder)
        {
            var laptops = _context.Laptops
                .Include(l => l.Brand)
                .Include(l => l.Processor)
                .AsQueryable();

 
            if (brandId.HasValue)
                laptops = laptops.Where(l => l.BrandId == brandId);
            if (processorId.HasValue)
                laptops = laptops.Where(l => l.ProcessorId == processorId);

            ViewData["PriceSortParm"] = String.IsNullOrEmpty(sortOrder) ? "price_desc" : "";
            ViewData["RamSortParm"] = sortOrder == "ram_asc" ? "ram_desc" : "ram_asc";
            ViewData["InchesSortParm"] = sortOrder == "inches_asc" ? "inches_desc" : "inches_asc";

    
            switch (sortOrder)
            {
                case "price_desc":
                    laptops = laptops.OrderByDescending(l => l.Price);
                    break;
                case "ram_asc":
                    laptops = laptops.OrderBy(l => l.Ram);
                    break;
                case "ram_desc":
                    laptops = laptops.OrderByDescending(l => l.Ram);
                    break;
                case "inches_asc":
                    laptops = laptops.OrderBy(l => l.Inches);
                    break;
                case "inches_desc":
                    laptops = laptops.OrderByDescending(l => l.Inches);
                    break;
                default:
                    laptops = laptops.OrderBy(l => l.Price);
                    break;
            }

            ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "Name", brandId);
            ViewData["ProcessorId"] = new SelectList(_context.Processors, "ProcessorId", "Name", processorId);

            return View(await laptops.ToListAsync());
        }

        // GET: Laptops/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var laptop = await _context.Laptops
                .Include(l => l.Brand)
                .Include(l => l.Processor)
                .FirstOrDefaultAsync(m => m.LaptopId == id);
            if (laptop == null)
            {
                return NotFound();
            }

            return View(laptop);
        }

        // GET: Laptops/Create
        public IActionResult Create()
        {
            ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "BrandId");
            ViewData["ProcessorId"] = new SelectList(_context.Processors, "ProcessorId", "ProcessorId");
            return View();
        }

        // POST: Laptops/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LaptopId,Model,Ram,Storage,Inches,Price,Gpu,BrandId,ProcessorId")] Laptop laptop)
        {
            if (ModelState.IsValid)
            {
                _context.Add(laptop);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "BrandId", laptop.BrandId);
            ViewData["ProcessorId"] = new SelectList(_context.Processors, "ProcessorId", "ProcessorId", laptop.ProcessorId);
            return View(laptop);
        }

        // GET: Laptops/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var laptop = await _context.Laptops.FindAsync(id);
            if (laptop == null)
            {
                return NotFound();
            }
            ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "BrandId", laptop.BrandId);
            ViewData["ProcessorId"] = new SelectList(_context.Processors, "ProcessorId", "ProcessorId", laptop.ProcessorId);
            return View(laptop);
        }

        // POST: Laptops/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LaptopId,Model,Ram,Storage,Inches,Price,Gpu,BrandId,ProcessorId")] Laptop laptop)
        {
            if (id != laptop.LaptopId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(laptop);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LaptopExists(laptop.LaptopId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "BrandId", laptop.BrandId);
            ViewData["ProcessorId"] = new SelectList(_context.Processors, "ProcessorId", "ProcessorId", laptop.ProcessorId);
            return View(laptop);
        }

        // GET: Laptops/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var laptop = await _context.Laptops
                .Include(l => l.Brand)
                .Include(l => l.Processor)
                .FirstOrDefaultAsync(m => m.LaptopId == id);
            if (laptop == null)
            {
                return NotFound();
            }

            return View(laptop);
        }

        // POST: Laptops/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var laptop = await _context.Laptops.FindAsync(id);
            if (laptop != null)
            {
                _context.Laptops.Remove(laptop);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LaptopExists(int id)
        {
            return _context.Laptops.Any(e => e.LaptopId == id);
        }
    }
}
