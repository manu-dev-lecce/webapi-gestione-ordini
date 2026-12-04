using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestioneOrdini.Models.Dto.Customer;


namespace GestioneOrdini.BL.Interfaces
{
        public interface ICustomerService
        {
            /// <summary>
            /// Restituisce tutti i clienti.
            /// </summary>
            Task<IEnumerable<CustomerReadDto>> GetAllAsync();

            /// <summary>
            /// Restituisce un cliente per ID.
            /// </summary>
            Task<CustomerReadDto?> GetByIdAsync(int id);

            /// <summary>
            /// Aggiunge un nuovo cliente.
            /// </summary>
            Task<CustomerReadDto> AddAsync(CustomerCreateDto dto);

            /// <summary>
            /// Aggiorna un cliente esistente.
            /// </summary>
            Task<CustomerReadDto?> UpdateAsync(int id, CustomerUpdateDto dto);

            /// <summary>
            /// Elimina un cliente.
            /// </summary>
            Task<bool> DeleteAsync(int id);
        }
    }
