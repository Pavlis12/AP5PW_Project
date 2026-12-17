using RestaurantApp.Application.Interfaces;
using RestaurantApp.Domain.Entities;
using RestaurantApp.Domain.Interfaces;

namespace RestaurantApp.Application.Services
{
    public class TableService : ITableService
    {
        private readonly IRestaurantTableRepository _repository;

        public TableService(IRestaurantTableRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<RestaurantTable>> GetAllTablesAsync()
        {
            return await _repository.GetAllOrderedAsync();
        }

        public async Task<RestaurantTable?> GetTableByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task CreateTableAsync(RestaurantTable table)
        {
            await _repository.AddAsync(table);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateTableAsync(RestaurantTable table)
        {
            _repository.Update(table);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteTableAsync(int id)
        {
            var table = await _repository.GetByIdAsync(id);
            if (table != null)
            {
                _repository.Delete(table);
                await _repository.SaveChangesAsync();
            }
        }
    }
}