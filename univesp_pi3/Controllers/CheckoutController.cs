using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using univesp_pi2.Data;
using univesp_pi2.Helpers;
using univesp_pi2.Models;
using univesp_pi2.Hubs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace univesp_pi2.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<DashboardHub> _hubContext;

        public CheckoutController(AppDbContext context, IHubContext<DashboardHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            var cartItems = HttpContext.Session.Get<List<CartItemViewModel>>("Cart") ?? new List<CartItemViewModel>();

            if (!cartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            } 

            var viewModel = new CheckoutViewModel { Items = cartItems };
            ViewData["Title"] = "Finalizar Compra";
            return View(viewModel); 
        }

        [HttpPost]
public async Task<IActionResult> FinalizeOrder()
{
    var cart = HttpContext.Session.Get<List<CartItemViewModel>>("Cart");
    
    if (cart == null || !cart.Any())
    {
        return Json(new { success = false, message = "Seu carrinho está vazio." });
    }

    using (var transaction = await _context.Database.BeginTransactionAsync())
    {
        try 
        {
            // 1. Criar o Pedido
            var newOrder = new univesp_pi2.Models.Pedido 
            {
                ClienteNome = User.Identity?.Name ?? "Cliente Anônimo",
                Data = DateTime.Now,
                Status = "Finalizado",
                Total = cart.Sum(item => item.TotalPrice)
            };
            _context.Pedidos.Add(newOrder);

            // 2. ATUALIZAR ESTOQUE PARA CADA ITEM NO CARRINHO
            foreach (var item in cart)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    if (product.Stock < item.Quantity)
                    {
                        return Json(new { success = false, message = $"Estoque insuficiente para {product.Name}." });
                    }

                    // Reduz a quantidade no banco de dados
                    product.Stock -= item.Quantity;
                    _context.Products.Update(product);
                }
            }

            // 3. Salvar todas as alterações (Pedido + Estoque)
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // 4. Notifica o Dashboard (SignalR) - Agora o estoque crítico vai atualizar na hora!
            await _hubContext.Clients.All.SendAsync("UpdateDashboard");

            // 5. Limpa a sessão
            HttpContext.Session.Remove("Cart");

            return Json(new { success = true, message = "Pedido finalizado com sucesso!" });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return Json(new { success = false, message = "Erro ao processar: " + ex.Message });
        }
    }
}
    }
}