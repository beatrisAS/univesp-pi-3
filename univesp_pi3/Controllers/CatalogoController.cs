using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using univesp_pi2.Models;
using univesp_pi2.Data;
using Microsoft.AspNetCore.Authorization; // Necessário para o [Authorize]

namespace univesp_pi2.Controllers
{
    // Adicione o [Authorize] se quiser que APENAS usuários logados vejam o catálogo
    // Se quiser que todos vejam, mas o nome apareça se estiver logado, não coloque nada.
    public class CatalogoController : Controller
    {
        private readonly AppDbContext _context;

        public CatalogoController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(CatalogViewModel model)
        {
            // 1. Busca os produtos REAIS do banco de dados
            var query = _context.Products.AsQueryable();

            // 2. Preenche as marcas disponíveis para o filtro lateral
            model.AvailableBrands = await query.Select(p => p.Brand).Distinct().OrderBy(b => b).ToListAsync();

            // 3. Filtros (Categoria)
            if (!string.IsNullOrEmpty(model.CurrentCategory) && model.CurrentCategory != "Todos")
            {
                query = query.Where(p => p.Category == model.CurrentCategory);
            }

            // 4. Filtros (Busca)
            if (!string.IsNullOrEmpty(model.CurrentSearch))
            {
                string search = model.CurrentSearch.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(search) || p.Brand.ToLower().Contains(search));
            }

            // 5. Filtro de Preço
            query = query.Where(p => p.Price >= model.MinPrice && p.Price <= model.MaxPrice);

            // 6. Ordenação
            query = model.SortBy switch
            {
                "PriceLow" => query.OrderBy(p => p.Price),
                "PriceHigh" => query.OrderByDescending(p => p.Price),
                _ => query.OrderBy(p => p.Name),
            };

            model.Products = await query.ToListAsync();
            
            // O nome do usuário aparecerá no Layout automaticamente se o Program.cs estiver certo!
            return View(model);
        }
    }
}