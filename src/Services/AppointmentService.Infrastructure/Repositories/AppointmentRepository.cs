using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using AppointmentService.Core.Models;

namespace AppointmentService.Infrastructure.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly string _appointmentsConnectionString;
        private readonly string _reviewsConnectionString;

        public AppointmentRepository(IConfiguration configuration)
        {
            _appointmentsConnectionString = configuration.GetConnectionString("AppointmentsDb")
                ?? throw new InvalidOperationException("Connection string 'AppointmentsDb' not found.");
            _reviewsConnectionString = configuration.GetConnectionString("ReviewsDb")
                ?? throw new InvalidOperationException("Connection string 'ReviewsDb' not found.");
        }

        private NpgsqlConnection CreateAppointmentsConnection()
        {
            return new NpgsqlConnection(_appointmentsConnectionString);
        }

        private NpgsqlConnection CreateReviewsConnection()
        {
            return new NpgsqlConnection(_reviewsConnectionString);
        }

        public async Task<Appointment> CreateAsync(Appointment appointment)
        {
            const string query = @"
                INSERT INTO appointments 
                (id, patient_id, doctor_id, service_id, appointment_date, appointment_time, status, notes, created_at, updated_at)
                VALUES (@Id, @PatientId, @DoctorId, @ServiceId, @AppointmentDate, @AppointmentTime, @Status, @Notes, @CreatedAt, @UpdatedAt)
                RETURNING id";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            appointment.Id = Guid.NewGuid();
            appointment.CreatedAt = DateTime.UtcNow;
            appointment.UpdatedAt = DateTime.UtcNow;

            try
            {
                var result = await connection.ExecuteScalarAsync<Guid>(query, new
                {
                    appointment.Id,
                    appointment.PatientId,
                    appointment.DoctorId,
                    appointment.ServiceId,
                    AppointmentDate = appointment.AppointmentDate.Date,
                    appointment.AppointmentTime,
                    appointment.Status,
                    Notes = string.IsNullOrWhiteSpace(appointment.Notes) ? DBNull.Value : (object)appointment.Notes,
                    appointment.CreatedAt,
                    appointment.UpdatedAt
                });

                return appointment;
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                throw new InvalidOperationException("Это время уже занято");
            }
        }

        public async Task<Appointment?> GetByIdAsync(Guid id)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    patient_id as PatientId,
                    doctor_id as DoctorId,
                    service_id as ServiceId,
                    appointment_date as AppointmentDate,
                    appointment_time as AppointmentTime,
                    status as Status,
                    notes as Notes,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM appointments 
                WHERE id = @Id";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<Appointment>(query, new { Id = id });
        }

        public async Task<bool> UpdateAsync(Appointment appointment)
        {
            const string query = @"
                UPDATE appointments 
                SET 
                    appointment_date = @AppointmentDate,
                    appointment_time = @AppointmentTime,
                    notes = @Notes,
                    updated_at = @UpdatedAt
                WHERE id = @Id";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            appointment.UpdatedAt = DateTime.UtcNow;

            var affected = await connection.ExecuteAsync(query, new
            {
                AppointmentDate = appointment.AppointmentDate.Date,
                appointment.AppointmentTime,
                Notes = string.IsNullOrWhiteSpace(appointment.Notes) ? DBNull.Value : (object)appointment.Notes,
                appointment.UpdatedAt,
                appointment.Id
            });

            return affected > 0;
        }

        public async Task<bool> UpdateStatusAsync(Guid id, string status)
        {
            const string query = @"
                UPDATE appointments 
                SET 
                    status = @Status,
                    updated_at = @UpdatedAt
                WHERE id = @Id";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var affected = await connection.ExecuteAsync(query, new
            {
                Status = status,
                UpdatedAt = DateTime.UtcNow,
                Id = id
            });

            return affected > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            const string query = "DELETE FROM appointments WHERE id = @Id";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var affected = await connection.ExecuteAsync(query, new { Id = id });
            return affected > 0;
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            const string query = "SELECT COUNT(1) FROM appointments WHERE id = @Id";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var count = await connection.ExecuteScalarAsync<int>(query, new { Id = id });
            return count > 0;
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            const string query = @"
                SELECT 
                    id as Id,
                    patient_id as PatientId,
                    doctor_id as DoctorId,
                    service_id as ServiceId,
                    appointment_date as AppointmentDate,
                    appointment_time as AppointmentTime,
                    status as Status,
                    notes as Notes,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM appointments 
                ORDER BY appointment_date DESC, appointment_time";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Appointment>(query);
            return results.ToList();
        }

        public async Task<List<Appointment>> GetByDateAsync(DateTime date)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    patient_id as PatientId,
                    doctor_id as DoctorId,
                    service_id as ServiceId,
                    appointment_date as AppointmentDate,
                    appointment_time as AppointmentTime,
                    status as Status,
                    notes as Notes,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM appointments 
                WHERE appointment_date = @Date
                ORDER BY appointment_time";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Appointment>(query, new { Date = date.Date });
            return results.ToList();
        }

        public async Task<List<Appointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    patient_id as PatientId,
                    doctor_id as DoctorId,
                    service_id as ServiceId,
                    appointment_date as AppointmentDate,
                    appointment_time as AppointmentTime,
                    status as Status,
                    notes as Notes,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM appointments 
                WHERE appointment_date BETWEEN @StartDate AND @EndDate
                ORDER BY appointment_date, appointment_time";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Appointment>(query, new
            {
                StartDate = startDate.Date,
                EndDate = endDate.Date
            });
            return results.ToList();
        }

        public async Task<List<Appointment>> GetByPatientIdAsync(Guid patientId)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    patient_id as PatientId,
                    doctor_id as DoctorId,
                    service_id as ServiceId,
                    appointment_date as AppointmentDate,
                    appointment_time as AppointmentTime,
                    status as Status,
                    notes as Notes,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM appointments 
                WHERE patient_id = @PatientId
                ORDER BY appointment_date DESC, appointment_time DESC";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Appointment>(query, new { PatientId = patientId });
            return results.ToList();
        }

        public async Task<List<Appointment>> GetByDoctorIdAsync(Guid doctorId)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    patient_id as PatientId,
                    doctor_id as DoctorId,
                    service_id as ServiceId,
                    appointment_date as AppointmentDate,
                    appointment_time as AppointmentTime,
                    status as Status,
                    notes as Notes,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM appointments 
                WHERE doctor_id = @DoctorId
                ORDER BY appointment_date DESC, appointment_time DESC";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Appointment>(query, new { DoctorId = doctorId });
            return results.ToList();
        }

        public async Task<List<Appointment>> GetByDoctorAndDateAsync(Guid doctorId, DateTime date)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    patient_id as PatientId,
                    doctor_id as DoctorId,
                    service_id as ServiceId,
                    appointment_date as AppointmentDate,
                    appointment_time as AppointmentTime,
                    status as Status,
                    notes as Notes,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM appointments 
                WHERE doctor_id = @DoctorId AND appointment_date = @Date
                ORDER BY appointment_time";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Appointment>(query, new
            {
                DoctorId = doctorId,
                Date = date.Date
            });
            return results.ToList();
        }

        public async Task<List<Appointment>> GetByStatusAsync(string status)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    patient_id as PatientId,
                    doctor_id as DoctorId,
                    service_id as ServiceId,
                    appointment_date as AppointmentDate,
                    appointment_time as AppointmentTime,
                    status as Status,
                    notes as Notes,
                    created_at as CreatedAt,
                    updated_at as UpdatedAt
                FROM appointments 
                WHERE status = @Status
                ORDER BY appointment_date DESC, appointment_time";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Appointment>(query, new { Status = status });
            return results.ToList();
        }

        public async Task<bool> IsTimeSlotAvailableAsync(Guid doctorId, DateTime date, TimeSpan time)
        {
            const string query = @"
                SELECT COUNT(1) 
                FROM appointments 
                WHERE doctor_id = @DoctorId 
                  AND appointment_date = @Date 
                  AND appointment_time = @Time
                  AND status IN ('scheduled', 'confirmed')";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var count = await connection.ExecuteScalarAsync<int>(query, new
            {
                DoctorId = doctorId,
                Date = date.Date,
                Time = time
            });

            return count == 0;
        }

        public async Task<List<TimeSpan>> GetAvailableTimeSlotsAsync(Guid doctorId, DateTime date, int serviceDuration = 30)
        {
            var availableSlots = new List<TimeSpan>();
            var startTime = new TimeSpan(9, 0, 0);
            var endTime = new TimeSpan(18, 0, 0);
            var duration = TimeSpan.FromMinutes(serviceDuration);

            var existingAppointments = await GetByDoctorAndDateAsync(doctorId, date);
            var bookedTimes = existingAppointments
                .Where(a => a.Status == "scheduled" || a.Status == "confirmed")
                .Select(a => a.AppointmentTime)
                .ToHashSet();

            var currentTime = startTime;
            while (currentTime + duration <= endTime)
            {
                if (!bookedTimes.Contains(currentTime))
                {
                    availableSlots.Add(currentTime);
                }
                currentTime = currentTime.Add(duration);
            }

            return availableSlots;
        }

        public async Task<int> GetCountByDateAsync(DateTime date)
        {
            const string query = "SELECT COUNT(1) FROM appointments WHERE appointment_date = @Date";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            return await connection.ExecuteScalarAsync<int>(query, new { Date = date.Date });
        }

        public async Task<int> GetCountByDoctorAndDateAsync(Guid doctorId, DateTime date)
        {
            const string query = @"
                SELECT COUNT(1) 
                FROM appointments 
                WHERE doctor_id = @DoctorId AND appointment_date = @Date";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            return await connection.ExecuteScalarAsync<int>(query, new
            {
                DoctorId = doctorId,
                Date = date.Date
            });
        }

        public async Task<int> GetCountByPatientAndDateRangeAsync(Guid patientId, DateTime startDate, DateTime endDate)
        {
            const string query = @"
                SELECT COUNT(1) 
                FROM appointments 
                WHERE patient_id = @PatientId 
                  AND appointment_date BETWEEN @StartDate AND @EndDate";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            return await connection.ExecuteScalarAsync<int>(query, new
            {
                PatientId = patientId,
                StartDate = startDate.Date,
                EndDate = endDate.Date
            });
        }

        public async Task<Dictionary<string, int>> GetStatusStatisticsAsync(DateTime startDate, DateTime endDate)
        {
            const string query = @"
                SELECT status, COUNT(1) as count
                FROM appointments 
                WHERE appointment_date BETWEEN @StartDate AND @EndDate
                GROUP BY status";

            using var connection = CreateAppointmentsConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<(string Status, int Count)>(query, new
            {
                StartDate = startDate.Date,
                EndDate = endDate.Date
            });

            return results.ToDictionary(r => r.Status, r => r.Count);
        }

        public async Task<bool> AddReviewAsync(Review review)
        {
            const string query = @"
                INSERT INTO reviews (id, appointment_id, rating, comment, created_at)
                VALUES (@Id, @AppointmentId, @Rating, @Comment, @CreatedAt)";

            using var connection = CreateReviewsConnection();
            await connection.OpenAsync();

            review.Id = Guid.NewGuid();
            review.CreatedAt = DateTime.UtcNow;

            try
            {
                var affected = await connection.ExecuteAsync(query, new
                {
                    review.Id,
                    review.AppointmentId,
                    review.Rating,
                    Comment = string.IsNullOrWhiteSpace(review.Comment) ? DBNull.Value : (object)review.Comment,
                    review.CreatedAt
                });

                return affected > 0;
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                throw new InvalidOperationException("Отзыв для этой записи уже существует");
            }
        }

        public async Task<bool> HasReviewAsync(Guid appointmentId)
        {
            const string query = "SELECT COUNT(1) FROM reviews WHERE appointment_id = @AppointmentId";

            using var connection = CreateReviewsConnection();
            await connection.OpenAsync();

            var count = await connection.ExecuteScalarAsync<int>(query, new { AppointmentId = appointmentId });
            return count > 0;
        }

        public async Task<Review?> GetReviewByAppointmentIdAsync(Guid appointmentId)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    appointment_id as AppointmentId,
                    rating as Rating,
                    comment as Comment,
                    created_at as CreatedAt
                FROM reviews 
                WHERE appointment_id = @AppointmentId";

            using var connection = CreateReviewsConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<Review>(query, new { AppointmentId = appointmentId });
        }

        public async Task<List<Review>> GetReviewsByDoctorIdAsync(Guid doctorId)
        {
            const string query = @"
                SELECT 
                    r.id as Id,
                    r.appointment_id as AppointmentId,
                    r.rating as Rating,
                    r.comment as Comment,
                    r.created_at as CreatedAt
                FROM reviews r
                INNER JOIN appointments a ON r.appointment_id = a.id
                WHERE a.doctor_id = @DoctorId
                ORDER BY r.created_at DESC";

            using var connection = CreateReviewsConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Review>(query, new { DoctorId = doctorId });
            return results.ToList();
        }

        public async Task<double> GetAverageRatingForDoctorAsync(Guid doctorId)
        {
            const string query = @"
                SELECT COALESCE(AVG(r.rating), 0)
                FROM reviews r
                INNER JOIN appointments a ON r.appointment_id = a.id
                WHERE a.doctor_id = @DoctorId";

            using var connection = CreateReviewsConnection();
            await connection.OpenAsync();

            return await connection.ExecuteScalarAsync<double>(query, new { DoctorId = doctorId });
        }
    }
}