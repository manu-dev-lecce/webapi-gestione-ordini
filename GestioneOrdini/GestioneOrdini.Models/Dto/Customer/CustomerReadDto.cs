using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestioneOrdini.Models.Dto.Customer
{
    public class CustomerReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        // Lista ordini associati (in forma semplificata)
        public List<int> OrderIds { get; set; } = new();
    }
}
