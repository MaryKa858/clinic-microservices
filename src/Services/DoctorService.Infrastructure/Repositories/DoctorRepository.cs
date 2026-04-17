using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using DoctorService.Core.Models;

namespace DoctorService.Infrastructure.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly string _connectionString;

        public DoctorRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DoctorsDb")
                ?? throw new InvalidOperationException("Connection string 'DoctorsDb' not found.");
        }

        private NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        // ==================== DOCTORS ====================

        public async Task<Doctor> CreateAsync(Doctor doctor)
        {
            const string query = @"
                INSERT INTO doctors 
                (id, first_name, last_name, middle_name, specialization, license_number, phone, email, is_active, created_at)
                VALUES (@Id, @FirstName, @LastName, @MiddleName, @Specialization, @LicenseNumber, @Phone, @Email, @IsActive, @CreatedAt)
                RETURNING id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            doctor.Id = Guid.NewGuid();
            doctor.CreatedAt = DateTime.UtcNow;

            try
            {
                var result = await connection.ExecuteScalarAsync<Guid>(query, new
                {
                    doctor.Id,
                    doctor.FirstName,
                    doctor.LastName,
                    doctor.MiddleName,
                    doctor.Specialization,
                    doctor.LicenseNumber,
                    doctor.Phone,
                    Email = string.IsNullOrWhiteSpace(doctor.Email) ? DBNull.Value : (object)doctor.Email,
                    doctor.IsActive,
                    doctor.CreatedAt
                });

                return doctor;
            }
            catch (PostgresException ex) when (ex.SqlState == "23505") // Unique violation
            {
                if (ex.ConstraintName?.Contains("license_number") == true)
                    throw new InvalidOperationException($"Врач с лицензией {doctor.LicenseNumber} уже существует");
                throw;
            }
        }

        public async Task<Doctor?> GetByIdAsync(Guid id)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    first_name as FirstName,
                    last_name as LastName,
                    middle_name as MiddleName,
                    specialization as Specialization,
                    license_number as LicenseNumber,
                    phone as Phone,
                    email as Email,
                    is_active as IsActive,
                    created_at as CreatedAt
                FROM doctors 
                WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<Doctor>(query, new { Id = id });
        }

        public async Task<List<Doctor>> GetAllAsync()
        {
            const string query = @"
                SELECT 
                    id as Id,
                    first_name as FirstName,
                    last_name as LastName,
                    middle_name as MiddleName,
                    specialization as Specialization,
                    license_number as LicenseNumber,
                    phone as Phone,
                    email as Email,
                    is_active as IsActive,
                    created_at as CreatedAt
                FROM doctors 
                ORDER BY last_name, first_name";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Doctor>(query);
            return results.ToList();
        }

        public async Task<List<Doctor>> GetBySpecializationAsync(string specialization)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    first_name as FirstName,
                    last_name as LastName,
                    middle_name as MiddleName,
                    specialization as Specialization,
                    license_number as LicenseNumber,
                    phone as Phone,
                    email as Email,
                    is_active as IsActive,
                    created_at as CreatedAt
                FROM doctors 
                WHERE LOWER(specialization) LIKE LOWER(@Specialization)
                ORDER BY last_name, first_name";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var searchPattern = $"%{specialization}%";
            var results = await connection.QueryAsync<Doctor>(query, new { Specialization = searchPattern });
            return results.ToList();
        }

        public async Task<List<Doctor>> GetActiveDoctorsAsync()
        {
            const string query = @"
                SELECT 
                    id as Id,
                    first_name as FirstName,
                    last_name as LastName,
                    middle_name as MiddleName,
                    specialization as Specialization,
                    license_number as LicenseNumber,
                    phone as Phone,
                    email as Email,
                    is_active as IsActive,
                    created_at as CreatedAt
                FROM doctors 
                WHERE is_active = true
                ORDER BY last_name, first_name";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Doctor>(query);
            return results.ToList();
        }

        public async Task<bool> UpdateAsync(Doctor doctor)
        {
            const string query = @"
                UPDATE doctors 
                SET 
                    first_name = @FirstName,
                    last_name = @LastName,
                    middle_name = @MiddleName,
                    specialization = @Specialization,
                    license_number = @LicenseNumber,
                    phone = @Phone,
                    email = @Email,
                    is_active = @IsActive
                WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var affected = await connection.ExecuteAsync(query, new
            {
                doctor.FirstName,
                doctor.LastName,
                doctor.MiddleName,
                doctor.Specialization,
                doctor.LicenseNumber,
                doctor.Phone,
                Email = string.IsNullOrWhiteSpace(doctor.Email) ? DBNull.Value : (object)doctor.Email,
                doctor.IsActive,
                doctor.Id
            });

            return affected > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            // Сначала удаляем связанное расписание
            const string deleteSchedules = "DELETE FROM doctor_schedules WHERE doctor_id = @DoctorId";
            const string deleteDoctor = "DELETE FROM doctors WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await connection.ExecuteAsync(deleteSchedules, new { DoctorId = id }, transaction);
                var affected = await connection.ExecuteAsync(deleteDoctor, new { Id = id }, transaction);

                await transaction.CommitAsync();
                return affected > 0;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            const string query = "SELECT COUNT(1) FROM doctors WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var count = await connection.ExecuteScalarAsync<int>(query, new { Id = id });
            return count > 0;
        }

        public async Task<bool> ExistsByLicenseAsync(string licenseNumber)
        {
            const string query = "SELECT COUNT(1) FROM doctors WHERE license_number = @LicenseNumber";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var count = await connection.ExecuteScalarAsync<int>(query, new { LicenseNumber = licenseNumber });
            return count > 0;
        }

        // ==================== SCHEDULES ====================

        public async Task<DoctorSchedule> CreateScheduleAsync(DoctorSchedule schedule)
        {
            const string query = @"
                INSERT INTO doctor_schedules 
                (id, doctor_id, day_of_week, start_time, end_time, is_active)
                VALUES (@Id, @DoctorId, @DayOfWeek, @StartTime, @EndTime, @IsActive)
                RETURNING id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            schedule.Id = Guid.NewGuid();

            try
            {
                var result = await connection.ExecuteScalarAsync<Guid>(query, new
                {
                    schedule.Id,
                    schedule.DoctorId,
                    schedule.DayOfWeek,
                    schedule.StartTime,
                    schedule.EndTime,
                    schedule.IsActive
                });

                return schedule;
            }
            catch (PostgresException ex) when (ex.SqlState == "23505") // Unique violation
            {
                throw new InvalidOperationException($"Расписание на этот день недели уже существует для данного врача");
            }
        }

        public async Task<List<DoctorSchedule>> GetSchedulesByDoctorIdAsync(Guid doctorId)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    doctor_id as DoctorId,
                    day_of_week as DayOfWeek,
                    start_time as StartTime,
                    end_time as EndTime,
                    is_active as IsActive
                FROM doctor_schedules 
                WHERE doctor_id = @DoctorId
                ORDER BY day_of_week, start_time";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<DoctorSchedule>(query, new { DoctorId = doctorId });
            return results.ToList();
        }

        public async Task<DoctorSchedule?> GetScheduleByIdAsync(Guid scheduleId)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    doctor_id as DoctorId,
                    day_of_week as DayOfWeek,
                    start_time as StartTime,
                    end_time as EndTime,
                    is_active as IsActive
                FROM doctor_schedules 
                WHERE id = @ScheduleId";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<DoctorSchedule>(query, new { ScheduleId = scheduleId });
        }

        public async Task<List<DoctorSchedule>> GetSchedulesByDayAsync(int dayOfWeek)
        {
            const string query = @"
                SELECT 
                    ds.id as Id,
                    ds.doctor_id as DoctorId,
                    ds.day_of_week as DayOfWeek,
                    ds.start_time as StartTime,
                    ds.end_time as EndTime,
                    ds.is_active as IsActive,
                    d.first_name as DoctorFirstName,
                    d.last_name as DoctorLastName,
                    d.middle_name as DoctorMiddleName,
                    d.specialization as DoctorSpecialization
                FROM doctor_schedules ds
                INNER JOIN doctors d ON ds.doctor_id = d.id
                WHERE ds.day_of_week = @DayOfWeek AND ds.is_active = true
                ORDER BY d.last_name, ds.start_time";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<DoctorSchedule>(query, new { DayOfWeek = dayOfWeek });
            return results.ToList();
        }

        public async Task<bool> UpdateScheduleAsync(DoctorSchedule schedule)
        {
            const string query = @"
                UPDATE doctor_schedules 
                SET 
                    day_of_week = @DayOfWeek,
                    start_time = @StartTime,
                    end_time = @EndTime,
                    is_active = @IsActive
                WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var affected = await connection.ExecuteAsync(query, new
            {
                schedule.DayOfWeek,
                schedule.StartTime,
                schedule.EndTime,
                schedule.IsActive,
                schedule.Id
            });

            return affected > 0;
        }

        public async Task<bool> DeleteScheduleAsync(Guid scheduleId)
        {
            const string query = "DELETE FROM doctor_schedules WHERE id = @ScheduleId";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var affected = await connection.ExecuteAsync(query, new { ScheduleId = scheduleId });
            return affected > 0;
        }

        public async Task<bool> ScheduleExistsAsync(Guid doctorId, int dayOfWeek)
        {
            const string query = "SELECT COUNT(1) FROM doctor_schedules WHERE doctor_id = @DoctorId AND day_of_week = @DayOfWeek";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var count = await connection.ExecuteScalarAsync<int>(query, new { DoctorId = doctorId, DayOfWeek = dayOfWeek });
            return count > 0;
        }
    }
}