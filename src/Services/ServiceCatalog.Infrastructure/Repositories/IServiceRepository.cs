using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceCatalog.Core.Models;

namespace ServiceCatalog.Infrastructure.Repositories
{
    public interface IServiceRepository
    {
        // Базовые операции
        Task<Service> CreateAsync(Service service);
        Task<Service?> GetByIdAsync(Guid id);
        Task<List<Service>> GetAllAsync();
        Task<bool> UpdateAsync(Service service);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);

        // Поиск и фильтрация
        Task<List<Service>> GetActiveServicesAsync();
        Task<List<Service>> SearchAsync(string searchTerm);
        Task<List<Service>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice);

        // Статистика
        Task<int> GetCountAsync();
        Task<decimal> GetAveragePriceAsync();
        Task<Dictionary<int, int>> GetDurationStatisticsAsync();
    }
}