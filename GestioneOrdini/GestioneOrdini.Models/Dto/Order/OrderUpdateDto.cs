using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestioneOrdini.Models.Dto.Order
{
    public class OrderUpdateDto
    {
        public string OrderNumber { get; set; } = null!;
        public decimal Total { get; set; }
        public int CustomerId { get; set; }
    }
}