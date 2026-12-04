using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestioneOrdini.Models.Dto.Order;


namespace GestioneOrdini.BL.Interfaces
{
    public interface IOrderService
    {
        IEnumerable<OrderReadDto> GetAll();

        OrderReadDto? GetById(int id);

        OrderReadDto Add(OrderCreateDto dto);

        OrderReadDto? Update(int id, OrderUpdateDto dto);

        bool Delete(int id);
    }
}