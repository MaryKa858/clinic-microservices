using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ReviewService.Core.Models;

namespace ReviewService.Infrastructure.Repositories
{
    public interface IReviewRepository
    {
        // Базовые операции
        Task<Review> CreateAsync(Review review);
        Task<Review?> GetByIdAsync(Guid id);
        Task<bool> UpdateAsync(Review review);
        Task<bool> DeleteAsync(Guid id);

        // Поиск
        Task<List<Review>> GetByAppointmentIdAsync(Guid appointmentId);
        Task<List<Review>> GetByDoctorIdAsync(Guid doctorId);
        Task<List<Review>> GetByPatientIdAsync(Guid patientId);
        Task<List<Review>> GetByRatingAsync(int rating);
        Task<List<Review>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

        // Проверки
        Task<bool> ExistsByAppointmentIdAsync(Guid appointmentId);
        Task<double> GetAverageRatingForDoctorAsync(Guid doctorId);
        Task<Dictionary<int, int>> GetRatingStatisticsAsync();
    }
}