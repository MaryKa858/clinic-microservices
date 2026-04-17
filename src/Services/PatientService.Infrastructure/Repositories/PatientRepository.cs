using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using PatientService.Core.Models;

namespace PatientService.Infrastructure.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly string _connectionString;

        public PatientRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PatientsDb")
                ?? throw new InvalidOperationException("Connection string 'PatientsDb' not found. Please check your appsettings.json");
        }

        private NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public async Task<Patient> CreateAsync(Patient patient)
        {
            const string query = @"
                INSERT INTO patients 
                (id, telegram_id, first_name, last_name, middle_name, phone, email, birth_date, passport, created_at, updated_at)
                VALUES (@Id, @TelegramId, @FirstName, @LastName, @MiddleName, @Phone, @Email, @BirthDate, @Passport, @CreatedAt, @UpdatedAt)
                RETURNING id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            patient.Id = Guid.NewGuid();
            patient.CreatedAt = DateTime.UtcNow;
            patient.UpdatedAt = DateTime.UtcNow;

            try
            {
                var result = await connection.ExecuteScalarAsync<Guid>(query, new
                {
                    patient.Id,
                    TelegramId = patient.TelegramId.HasValue ? (object)patient.TelegramId.Value : DBNull.Value,
                    patient.FirstName,
                    patient.LastName,
                    patient.MiddleName,
                    patient.Phone,
                    Email = string.IsNullOrWhiteSpace(patient.Email) ? DBNull.Value : (object)patient.Email,
                    BirthDate = patient.BirthDate.Date,
                    Passport = string.IsNullOrWhiteSpace(patient.Passport) ? DBNull.Value : (object)patient.Passport,
                    patient.CreatedAt,
                    patient.UpdatedAt
                });

                patient.UpdateCalculatedProperties();
                return patient;
            }
            catch (PostgresException ex) when (ex.SqlState == "23505") // Unique violation
            {
                if (ex.ConstraintName?.Contains("phone") == true)
                    throw new InvalidOperationException($"Пациент с телефоном {patient.Phone} уже существует");
                if (ex.ConstraintName?.Contains("telegram_id") == true)
                    throw new InvalidOperationException($"Пациент с Telegram ID {patient.TelegramId} уже существует");
                throw;
            }
        }

        public async Task<Patient?> GetByIdAsync(Guid id)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    telegram_id as TelegramId,
                    first_name as FirstName,
                    last_name as LastName,
                    middle_name as MiddleName,
                    phone as Phone,
                    email as Email,
                    birth_date as BirthDate,
                    passport as Passport,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM patients 
                WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var result = await connection.QueryFirstOrDefaultAsync<Patient>(query, new { Id = id });

            if (result != null)
            {
                result.UpdateCalculatedProperties();
            }

            return result;
        }

        public async Task<Patient?> GetByTelegramIdAsync(long telegramId)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    telegram_id as TelegramId,
                    first_name as FirstName,
                    last_name as LastName,
                    middle_name as MiddleName,
                    phone as Phone,
                    email as Email,
                    birth_date as BirthDate,
                    passport as Passport,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM patients 
                WHERE telegram_id = @TelegramId";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var result = await connection.QueryFirstOrDefaultAsync<Patient>(query, new { TelegramId = telegramId });

            if (result != null)
            {
                result.UpdateCalculatedProperties();
            }

            return result;
        }

        public async Task<Patient?> GetByPhoneAsync(string phone)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    telegram_id as TelegramId,
                    first_name as FirstName,
                    last_name as LastName,
                    middle_name as MiddleName,
                    phone as Phone,
                    email as Email,
                    birth_date as BirthDate,
                    passport as Passport,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM patients 
                WHERE phone = @Phone";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var result = await connection.QueryFirstOrDefaultAsync<Patient>(query, new { Phone = phone });

            if (result != null)
            {
                result.UpdateCalculatedProperties();
            }

            return result;
        }

        public async Task<List<Patient>> GetAllAsync()
        {
            const string query = @"
                SELECT 
                    id as Id,
                    telegram_id as TelegramId,
                    first_name as FirstName,
                    last_name as LastName,
                    middle_name as MiddleName,
                    phone as Phone,
                    email as Email,
                    birth_date as BirthDate,
                    passport as Passport,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM patients 
                ORDER BY last_name, first_name";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Patient>(query);
            var patients = results.ToList();

            foreach (var patient in patients)
            {
                patient.UpdateCalculatedProperties();
            }

            return patients;
        }

        public async Task<List<Patient>> SearchAsync(string searchTerm)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    telegram_id as TelegramId,
                    first_name as FirstName,
                    last_name as LastName,
                    middle_name as MiddleName,
                    phone as Phone,
                    email as Email,
                    birth_date as BirthDate,
                    passport as Passport,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM patients 
                WHERE 
                    LOWER(last_name) LIKE LOWER(@SearchTerm) OR
                    LOWER(first_name) LIKE LOWER(@SearchTerm) OR
                    LOWER(middle_name) LIKE LOWER(@SearchTerm) OR
                    phone LIKE @SearchTerm
                ORDER BY last_name, first_name
                LIMIT 50";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var searchPattern = $"%{searchTerm}%";
            var results = await connection.QueryAsync<Patient>(query, new { SearchTerm = searchPattern });
            var patients = results.ToList();

            foreach (var patient in patients)
            {
                patient.UpdateCalculatedProperties();
            }

            return patients;
        }

        public async Task<bool> UpdateAsync(Patient patient)
        {
            const string query = @"
                UPDATE patients 
                SET 
                    telegram_id = @TelegramId,
                    first_name = @FirstName,
                    last_name = @LastName,
                    middle_name = @MiddleName,
                    phone = @Phone,
                    email = @Email,
                    birth_date = @BirthDate,
                    passport = @Passport,
                    updated_at = @UpdatedAt
                WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            patient.UpdatedAt = DateTime.UtcNow;

            var affected = await connection.ExecuteAsync(query, new
            {
                patient.Id,
                TelegramId = patient.TelegramId.HasValue ? (object)patient.TelegramId.Value : DBNull.Value,
                patient.FirstName,
                patient.LastName,
                patient.MiddleName,
                patient.Phone,
                Email = string.IsNullOrWhiteSpace(patient.Email) ? DBNull.Value : (object)patient.Email,
                BirthDate = patient.BirthDate.Date,
                Passport = string.IsNullOrWhiteSpace(patient.Passport) ? DBNull.Value : (object)patient.Passport,
                patient.UpdatedAt
            });

            return affected > 0;
        }

        public async Task<bool> UpdateTelegramIdAsync(Guid id, long telegramId)
        {
            const string query = @"
                UPDATE patients 
                SET 
                    telegram_id = @TelegramId,
                    updated_at = @UpdatedAt
                WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var affected = await connection.ExecuteAsync(query, new
            {
                Id = id,
                TelegramId = telegramId,
                UpdatedAt = DateTime.UtcNow
            });

            return affected > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            const string query = "DELETE FROM patients WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var affected = await connection.ExecuteAsync(query, new { Id = id });
            return affected > 0;
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            const string query = "SELECT COUNT(1) FROM patients WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var count = await connection.ExecuteScalarAsync<int>(query, new { Id = id });
            return count > 0;
        }

        public async Task<bool> ExistsByPhoneAsync(string phone)
        {
            const string query = "SELECT COUNT(1) FROM patients WHERE phone = @Phone";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var count = await connection.ExecuteScalarAsync<int>(query, new { Phone = phone });
            return count > 0;
        }

        public async Task<bool> ExistsByTelegramIdAsync(long telegramId)
        {
            const string query = "SELECT COUNT(1) FROM patients WHERE telegram_id = @TelegramId";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var count = await connection.ExecuteScalarAsync<int>(query, new { TelegramId = telegramId });
            return count > 0;
        }
    }
}