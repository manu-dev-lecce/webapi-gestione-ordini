using GestioneOrdini.Models.Dto.Auth;
using GestioneOrdini.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestioneOrdini.DL.Interfaces
{
    
    
        public interface IGenericJsonRepository<TEntity, TReadDto, TCreateUpdateDto>
        {
            Task<IEnumerable<TReadDto>> GetAllAsync();
            Task<TReadDto?> GetByIdAsync(int id);
        Task<TReadDto> AddAsync(TCreateUpdateDto dto);
        Task<TReadDto?> UpdateAsync(int id, TCreateUpdateDto dto);
            Task<bool> DeleteAsync(int id);
 
    }
    }
