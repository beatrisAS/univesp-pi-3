using Microsoft.AspNetCore.SignalR;
using univesp_pi2.Areas.Admin.Models;

namespace univesp_pi2.Hubs
{
    public class DashboardHub : Hub
    {
        // Este método pode ser chamado para atualizar todos os clientes conectados
        public async Task UpdateDashboardData(DashboardViewModel data)
        {
            await Clients.All.SendAsync("ReceiveDashboardUpdate", data);
        }
    }
}