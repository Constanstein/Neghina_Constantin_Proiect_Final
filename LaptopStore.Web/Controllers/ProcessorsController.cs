using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LaptopStore.Web.Data;
using LaptopStore.Web.Models;

namespace LaptopStore.Web.Controllers
{
    public class ProcessorsController : Controller
    {
        private readonly LaptopStoreContext _context;

        public ProcessorsController(LaptopStoreContext context)
        {
            _context = context;
        }

    
        public async Task<IActionResult> Index()
        {
            return View(await _context.Processors.ToListAsync());
        }


        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProcessorId,Name")] Processor processor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(processor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(processor);
        }

 
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var processor = await _context.Processors.FindAsync(id);
            if (processor == null) return NotFound();
            return View(processor);
        }

  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProcessorId,Name")] Processor processor)
        {
            if (id != processor.ProcessorId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(processor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Processors.Any(e => e.ProcessorId == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(processor);
        }

   
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var processor = await _context.Processors
                .FirstOrDefaultAsync(m => m.ProcessorId == id);
            if (processor == null) return NotFound();

            return View(processor);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var processor = await _context.Processors.FindAsync(id);
            if (processor != null) _context.Processors.Remove(processor);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}