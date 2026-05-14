using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using univesp_pi2.Data;
using univesp_pi2.Models;

namespace univesp_pi2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller 
    {
        private readonly AppDbContext _context;
        public ProductsController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index() 
        {
            // Ordena para mostrar produtos sem estoque ou estoque baixo primeiro
            var products = await _context.Products
                .OrderBy(p => p.Stock) 
                .ToListAsync();
            return View(products);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }
    }
}