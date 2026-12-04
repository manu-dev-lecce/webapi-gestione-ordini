using AutoMapper;
using GestioneOrdini.BL.Interfaces;
using GestioneOrdini.DL.Interfaces;
using GestioneOrdini.Models.Dto.Customer;
using GestioneOrdini.Models.Entities;

namespace GestioneOrdini.BL.Services
{
 
        public class CustomerService : ICustomerService
        {
            private readonly IGenericJsonRepository<Customer, CustomerReadDto, CustomerCreateDto> _repository;
            private readonly IMapper _mapper;

            public CustomerService(IGenericJsonRepository<Customer, CustomerReadDto, CustomerCreateDto> repository, IMapper mapper)
            {
                _repository = repository;
                _mapper = mapper;
            }

            public async Task<IEnumerable<CustomerReadDto>> GetAllAsync()
            {
                return await _repository.GetAllAsync();
            }

            public async Task<CustomerReadDto?> GetByIdAsync(int id)
            {
                return await _repository.GetByIdAsync(id);
            }

            public async Task<CustomerReadDto> AddAsync(CustomerCreateDto dto)
            {
                // Validazione email
                var existing = await _repository.GetAllAsync();
                if (existing.Any(c => c.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase)))
                    throw new ArgumentException("Email già presente");

                return await _repository.AddAsync(dto);
            }

            public async Task<CustomerReadDto?> UpdateAsync(int id, CustomerUpdateDto dto)
            {
                // Validazione email univoca (escludendo sé stesso)
                var existing = await _repository.GetAllAsync();
                if (existing.Any(c => c.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase) && c.Id != id))
                    throw new ArgumentException("Email già presente per un altro cliente");

                // Mapping da UpdateDto a CreateDto (se i tipi sono diversi)
                var updateAsCreate = _mapper.Map<CustomerCreateDto>(dto);
                return await _repository.UpdateAsync(id, updateAsCreate);
            }

            public async Task<bool> DeleteAsync(int id)
            {
                return await _repository.DeleteAsync(id);
            }
        }
    }
