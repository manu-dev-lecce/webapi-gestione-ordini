using AutoMapper;
using GestioneOrdini.BL.Interfaces;
using GestioneOrdini.DL.Interfaces;
using GestioneOrdini.Models.Dto.Order;
using GestioneOrdini.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GestioneOrdini.BL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IGenericJsonRepository<Order, OrderReadDto, OrderCreateDto> _repository;
        private readonly IMapper _mapper;

        public OrderService(IGenericJsonRepository<Order, OrderReadDto, OrderCreateDto> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public IEnumerable<OrderReadDto> GetAll()
        {
            // Supponendo che _repository.GetAllAsync() abbia anche una versione sincrona o simile.
            // Se no, devi adattare il repository per supportare il metodo sincrono.
            return _repository.GetAllAsync().Result;  // oppure modifica repository per GetAll() sincrono
        }

        public OrderReadDto? GetById(int id)
        {
            return _repository.GetByIdAsync(id).Result;  // idem come sopra, usare versione sincrona o bloccare la chiamata async
        }

        public OrderReadDto Add(OrderCreateDto dto)
        {
            if (dto.Total <= 0)
                throw new ArgumentException("Il totale dell'ordine deve essere maggiore di zero.");

            var existing = _repository.GetAllAsync().Result;
            if (existing.Any(o => o.OrderNumber == dto.OrderNumber))
                throw new ArgumentException("OrderNumber già esistente.");

            return _repository.AddAsync(dto).Result;
        }

        public OrderReadDto? Update(int id, OrderUpdateDto dto)
        {
            if (dto.Total <= 0)
                throw new ArgumentException("Il totale dell'ordine deve essere maggiore di zero.");

            var existing = _repository.GetAllAsync().Result;

            if (existing.Any(o => o.OrderNumber == dto.OrderNumber && o.Id != id))
                throw new ArgumentException("OrderNumber già presente per un altro ordine.");

            // Mappo OrderUpdateDto in OrderCreateDto perché il repository accetta quello
            var mappedDto = _mapper.Map<OrderCreateDto>(dto);

            return _repository.UpdateAsync(id, mappedDto).Result;
        }
        public bool Delete(int id)
        {
            return _repository.DeleteAsync(id).Result;
        }
    }
}
