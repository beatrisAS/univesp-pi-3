using System;
using System.ComponentModel.DataAnnotations;

namespace univesp_pi2.Models
{
    public class Pedido
    {
        [Key]
        public int Id { get; set; }
        public string? ClienteNome { get; set; }
        public DateTime Data { get; set; }
        public string? Status { get; set; }
        public decimal Total { get; set; }
    }
}