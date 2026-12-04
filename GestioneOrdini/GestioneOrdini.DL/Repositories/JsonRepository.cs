using AutoMapper;
using GestioneOrdini.DL.Interfaces;
using GestioneOrdini.Models.Dto.Auth;
using GestioneOrdini.Models.Entities;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace GestioneOrdini.DL.Repositories
{
    // Repository generico per gestire entità T e i relativi DTO TDto,
    // salvando i dati su file JSON
    public class JsonRepository<TEntity, TReadDto, TCreateUpdateDto> : IGenericJsonRepository<TEntity, TReadDto, TCreateUpdateDto>
      where TEntity : class
    {
        private readonly string _filePath;
        private readonly IMapper _mapper;

        public JsonRepository(IMapper mapper)
        {
            _mapper = mapper;
            _filePath = $"Data/{typeof(TEntity).Name}.json";

            var dir = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }

        private async Task<List<TEntity>> ReadFromFileAsync()
        {
            if (!File.Exists(_filePath)) return new List<TEntity>();

            var json = await File.ReadAllTextAsync(_filePath);
            return JsonConvert.DeserializeObject<List<TEntity>>(json) ?? new List<TEntity>();
        }

        private async Task WriteToFileAsync(List<TEntity> data)
        {
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<IEnumerable<TReadDto>> GetAllAsync()
        {
            var data = await ReadFromFileAsync();
            return _mapper.Map<IEnumerable<TReadDto>>(data);
        }

        public async Task<TReadDto?> GetByIdAsync(int id)
        {
            var data = await ReadFromFileAsync();
            var entity = data.FirstOrDefault(e => GetIdValue(e) == id);
            return entity is null ? default : _mapper.Map<TReadDto>(entity);
        }

        public async Task<TReadDto> AddAsync(TCreateUpdateDto dto)
        {
            var data = await ReadFromFileAsync();

            var entity = _mapper.Map<TEntity>(dto);

            int newId = data.Any() ? data.Max(e => GetIdValue(e)) + 1 : 1;

            SetIdValue(entity, newId);

            data.Add(entity);

            await WriteToFileAsync(data);

            return _mapper.Map<TReadDto>(entity); // ritorno il DTO letto
        }



        public async Task<TReadDto?> UpdateAsync(int id, TCreateUpdateDto dto)
        {
            var data = await ReadFromFileAsync();

            var index = data.FindIndex(e => GetIdValue(e) == id);
            if (index == -1) return default;

            var updated = _mapper.Map<TEntity>(dto);
            SetIdValue(updated, id);

            data[index] = updated;
            await WriteToFileAsync(data);

            return _mapper.Map<TReadDto>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var data = await ReadFromFileAsync();
            var toRemove = data.FirstOrDefault(e => GetIdValue(e) == id);
            if (toRemove == null) return false;

            data.Remove(toRemove);
            await WriteToFileAsync(data);
            return true;
        }

        private int GetIdValue(TEntity entity)
        {
            var prop = typeof(TEntity).GetProperty("Id");
            return prop != null ? (int)(prop.GetValue(entity) ?? 0) : 0;
        }

        private void SetIdValue(TEntity entity, int id)
        {
            var prop = typeof(TEntity).GetProperty("Id");
            prop?.SetValue(entity, id);
        }
 

    }
}