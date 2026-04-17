using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using ServiceCatalog.Core.Models;

namespace ServiceCatalog.Infrastructure.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly string _connectionString;

        public ServiceRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ServicesDb")
                ?? throw new InvalidOperationException("Connection string 'ServicesDb' not found.");
        }

        private NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public async Task<Service> CreateAsync(Service service)
        {
            const string query = @"
                INSERT INTO services 
                (id, name, description, duration_minutes, price, is_active, created_at)
                VALUES (@Id, @Name, @Description, @DurationMinutes, @Price, @IsActive, @CreatedAt)
                RETURNING id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            service.Id = Guid.NewGuid();
            service.CreatedAt = DateTime.UtcNow;

            var result = await connection.ExecuteScalarAsync<Guid>(query, new
            {
                service.Id,
                service.Name,
                service.Description,
                service.DurationMinutes,
                service.Price,
                service.IsActive,
                service.CreatedAt
            });

            return service;
        }

        public async Task<Service?> GetByIdAsync(Guid id)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    name as Name,
                    description as Description,
                    duration_minutes as DurationMinutes,
                    price as Price,
                    is_active as IsActive,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM services 
                WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<Service>(query, new { Id = id });
        }

        public async Task<List<Service>> GetAllAsync()
        {
            const string query = @"
                SELECT 
                    id as Id,
                    name as Name,
                    description as Description,
                    duration_minutes as DurationMinutes,
                    price as Price,
                    is_active as IsActive,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM services 
                ORDER BY name";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Service>(query);
            return results.ToList();
        }

        public async Task<bool> UpdateAsync(Service service)
        {
            const string query = @"
                UPDATE services 
                SET 
                    name = @Name,
                    description = @Description,
                    duration_minutes = @DurationMinutes,
                    price = @Price,
                    is_active = @IsActive,
                    updated_at = @UpdatedAt
                WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            service.UpdatedAt = DateTime.UtcNow;

            var affected = await connection.ExecuteAsync(query, new
            {
                service.Name,
                service.Description,
                service.DurationMinutes,
                service.Price,
                service.IsActive,
                service.UpdatedAt,
                service.Id
            });

            return affected > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            const string query = "DELETE FROM services WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var affected = await connection.ExecuteAsync(query, new { Id = id });
            return affected > 0;
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            const string query = "SELECT COUNT(1) FROM services WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var count = await connection.ExecuteScalarAsync<int>(query, new { Id = id });
            return count > 0;
        }

        public async Task<List<Service>> GetActiveServicesAsync()
        {
            const string query = @"
                SELECT 
                    id as Id,
                    name as Name,
                    description as Description,
                    duration_minutes as DurationMinutes,
                    price as Price,
                    is_active as IsActive,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM services 
                WHERE is_active = true
                ORDER BY name";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Service>(query);
            return results.ToList();
        }

        public async Task<List<Service>> SearchAsync(string searchTerm)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    name as Name,
                    description as Description,
                    duration_minutes as DurationMinutes,
                    price as Price,
                    is_active as IsActive,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM services 
                WHERE 
                    LOWER(name) LIKE LOWER(@SearchTerm) OR
                    LOWER(description) LIKE LOWER(@SearchTerm)
                ORDER BY name
                LIMIT 50";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var searchPattern = $"%{searchTerm}%";
            var results = await connection.QueryAsync<Service>(query, new { SearchTerm = searchPattern });
            return results.ToList();
        }

        public async Task<List<Service>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    name as Name,
                    description as Description,
                    duration_minutes as DurationMinutes,
                    price as Price,
                    is_active as IsActive,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM services 
                WHERE price BETWEEN @MinPrice AND @MaxPrice
                ORDER BY price";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Service>(query, new { MinPrice = minPrice, MaxPrice = maxPrice });
            return results.ToList();
        }

        public async Task<int> GetCountAsync()
        {
            const string query = "SELECT COUNT(1) FROM services";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            return await connection.ExecuteScalarAsync<int>(query);
        }

        public async Task<decimal> GetAveragePriceAsync()
        {
            const string query = "SELECT COALESCE(AVG(price), 0) FROM services WHERE is_active = true";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            return await connection.ExecuteScalarAsync<decimal>(query);
        }

        public async Task<Dictionary<int, int>> GetDurationStatisticsAsync()
        {
            const string query = @"
                SELECT duration_minutes, COUNT(1) as count
                FROM services 
                WHERE is_active = true
                GROUP BY duration_minutes
                ORDER BY duration_minutes";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<(int Duration, int Count)>(query);
            return results.ToDictionary(r => r.Duration, r => r.Count);
        }
    }
}