using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestioneOrdini.Models.Dto.Order
{
    public class OrderReadDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = null!;
        public decimal Total { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CustomerId { get; set; }
    }
}