using System.Collections.Generic;
using univesp_pi2.Models; 

namespace univesp_pi2.Areas.Admin.Models
{
    public class DashboardViewModel
    {
        // Métricas de Resumo
        public decimal VendasTotais { get; set; }
        public int TotalPedidos { get; set; }
        public int TotalClientes { get; set; }
        public int ProdutosBaixoEstoque { get; set; }

        // Dados para Gráficos (Análise de Dados)
        public List<string> LabelsVendas { get; set; } = new(); // Ex: ["Seg", "Ter", "Qua"...]
        public List<decimal> ValoresVendas { get; set; } = new(); // Ex: [150.00, 200.50, 0...]
        
        public List<string> LabelsStatus { get; set; } = new(); // Ex: ["Enviado", "Pendente"]
        public List<int> ValoresStatus { get; set; } = new(); // Ex: [45, 12]

        // Listagens Detalhadas
        public List<Product> ProdutosMaisVendidos { get; set; } = new();
        public List<PedidoViewModel> PedidosRecentes { get; set; } = new();
    }
}