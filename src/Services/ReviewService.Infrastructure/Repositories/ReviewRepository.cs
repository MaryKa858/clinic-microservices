using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using ReviewService.Core.Models;

namespace ReviewService.Infrastructure.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly string _connectionString;

        public ReviewRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ReviewsDb")
                ?? throw new InvalidOperationException("Connection string 'ReviewsDb' not found.");
        }

        private NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public async Task<Review> CreateAsync(Review review)
        {
            const string query = @"
                INSERT INTO reviews 
                (id, appointment_id, rating, comment, created_at)
                VALUES (@Id, @AppointmentId, @Rating, @Comment, @CreatedAt)
                RETURNING id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            review.Id = Guid.NewGuid();
            review.CreatedAt = DateTime.UtcNow;

            var result = await connection.ExecuteScalarAsync<Guid>(query, new
            {
                review.Id,
                review.AppointmentId,
                review.Rating,
                review.Comment,
                review.CreatedAt
            });

            return review;
        }

        public async Task<Review?> GetByIdAsync(Guid id)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    appointment_id as AppointmentId,
                    rating as Rating,
                    comment as Comment,
                    created_at as CreatedAt
                FROM reviews 
                WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync<Review>(query, new { Id = id });
        }

        public async Task<bool> UpdateAsync(Review review)
        {
            const string query = @"
                UPDATE reviews 
                SET 
                    rating = @Rating,
                    comment = @Comment
                WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var affected = await connection.ExecuteAsync(query, new
            {
                review.Rating,
                review.Comment,
                review.Id
            });

            return affected > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            const string query = "DELETE FROM reviews WHERE id = @Id";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var affected = await connection.ExecuteAsync(query, new { Id = id });
            return affected > 0;
        }

        public async Task<List<Review>> GetByAppointmentIdAsync(Guid appointmentId)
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

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Review>(query, new { AppointmentId = appointmentId });
            return results.ToList();
        }

        public async Task<List<Review>> GetByDoctorIdAsync(Guid doctorId)
        {
            const string query = @"
                SELECT r.* 
                FROM reviews r
                INNER JOIN appointments a ON r.appointment_id = a.id
                WHERE a.doctor_id = @DoctorId
                ORDER BY r.created_at DESC";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Review>(query, new { DoctorId = doctorId });
            return results.ToList();
        }

        public async Task<List<Review>> GetByPatientIdAsync(Guid patientId)
        {
            const string query = @"
                SELECT r.* 
                FROM reviews r
                INNER JOIN appointments a ON r.appointment_id = a.id
                WHERE a.patient_id = @PatientId
                ORDER BY r.created_at DESC";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Review>(query, new { PatientId = patientId });
            return results.ToList();
        }

        public async Task<List<Review>> GetByRatingAsync(int rating)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    appointment_id as AppointmentId,
                    rating as Rating,
                    comment as Comment,
                    created_at as CreatedAt
                FROM reviews 
                WHERE rating = @Rating
                ORDER BY created_at DESC";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Review>(query, new { Rating = rating });
            return results.ToList();
        }

        public async Task<List<Review>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            const string query = @"
                SELECT 
                    id as Id,
                    appointment_id as AppointmentId,
                    rating as Rating,
                    comment as Comment,
                    created_at as CreatedAt
                FROM reviews 
                WHERE created_at BETWEEN @StartDate AND @EndDate
                ORDER BY created_at DESC";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<Review>(query, new
            {
                StartDate = startDate,
                EndDate = endDate
            });
            return results.ToList();
        }

        public async Task<bool> ExistsByAppointmentIdAsync(Guid appointmentId)
        {
            const string query = "SELECT COUNT(1) FROM reviews WHERE appointment_id = @AppointmentId";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var count = await connection.ExecuteScalarAsync<int>(query, new { AppointmentId = appointmentId });
            return count > 0;
        }

        public async Task<double> GetAverageRatingForDoctorAsync(Guid doctorId)
        {
            const string query = @"
                SELECT COALESCE(AVG(r.rating), 0)
                FROM reviews r
                INNER JOIN appointments a ON r.appointment_id = a.id
                WHERE a.doctor_id = @DoctorId";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            return await connection.ExecuteScalarAsync<double>(query, new { DoctorId = doctorId });
        }

        public async Task<Dictionary<int, int>> GetRatingStatisticsAsync()
        {
            const string query = @"
                SELECT rating, COUNT(1) as count
                FROM reviews 
                GROUP BY rating
                ORDER BY rating";

            using var connection = CreateConnection();
            await connection.OpenAsync();

            var results = await connection.QueryAsync<(int Rating, int Count)>(query);
            return results.ToDictionary(r => r.Rating, r => r.Count);
        }
    }
}