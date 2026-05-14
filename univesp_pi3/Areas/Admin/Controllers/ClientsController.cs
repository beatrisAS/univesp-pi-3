using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using univesp_pi2.Data;
using univesp_pi2.Areas.Admin.Models;
using System.Linq;

namespace univesp_pi2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ClientsController : Controller
    {
        private readonly AppDbContext _context;

        public ClientsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Filtra para não mostrar o administrador na lista de clientes
            var users = await _context.Users
                .Where(u => u.Email != "admin@ml3.com") 
                .ToListAsync();

            var clients = users.Select((u, index) => new ClientViewModel
            {
                Id = index + 1,
                Name = u.UserName ?? "Cliente",
                Email = u.Email ?? "",
                // Atribui a data atual caso o campo original esteja vazio no banco
                JoinDate = DateTime.Now, 
                TotalOrders = _context.Pedidos.Count(p => p.ClienteNome == u.Email)
            }).ToList();

            return View(clients);
        }
    }
}