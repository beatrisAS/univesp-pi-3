using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using univesp_pi2.Areas.Admin.Models;
using univesp_pi2.Models;
using univesp_pi2.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace univesp_pi2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Busca todos os pedidos para processar os gráficos
            var pedidosDb = await _context.Pedidos.ToListAsync();

            // --- LÓGICA PARA O GRÁFICO DE PIZZA (STATUS) ---
            // Agrupa os pedidos pelo status e conta quantos existem em cada um
            var statusGroups = pedidosDb.GroupBy(p => p.Status ?? "Finalizado")
                                        .Select(g => new { Status = g.Key, Total = g.Count() })
                                        .ToList();

            var viewModel = new DashboardViewModel
            {
                VendasTotais = pedidosDb.Sum(p => p.Total),
                TotalPedidos = pedidosDb.Count,
                TotalClientes = await _context.Users.CountAsync(), 
                
                // Card Vermelho: Alerta para estoque menor que 10
                ProdutosBaixoEstoque = await _context.Products.CountAsync(p => p.Stock < 10),

                // Gráfico de Vendas (Últimos 7 dias)
                LabelsVendas = Enumerable.Range(0, 7).Select(i => DateTime.Today.AddDays(-i).ToString("dd/MM")).Reverse().ToList(),
                ValoresVendas = Enumerable.Range(0, 7).Reverse().Select(i => 
                    pedidosDb.Where(p => p.Data.Date == DateTime.Today.AddDays(-i)).Sum(p => p.Total)).ToList(),

                // Dados do Gráfico de Pizza (Status)
                LabelsStatus = statusGroups.Select(g => g.Status).ToList(),
                ValoresStatus = statusGroups.Select(g => g.Total).ToList(),

                // Ranking de Vendas (Produtos com menos estoque primeiro)
                ProdutosMaisVendidos = await _context.Products
                    .OrderBy(p => p.Stock) 
                    .Take(5)
                    .ToListAsync(),
                
                // Lista de Transações Recentes
                PedidosRecentes = pedidosDb.OrderByDescending(p => p.Data).Take(5).Select(p => new PedidoViewModel
                {
                    Id = p.Id,
                    ClienteNome = p.ClienteNome ?? "Cliente",
                    Data = p.Data,
                    Status = p.Status ?? "Finalizado",
                    Total = p.Total
                }).ToList()
            };

            return View(viewModel);
        }
    }
}