using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AppointmentService.Core.Models;

namespace AppointmentService.Infrastructure.Repositories
{
    public interface IAppointmentRepository
    {
        // Базовые операции
        Task<Appointment> CreateAsync(Appointment appointment);
        Task<Appointment?> GetByIdAsync(Guid id);
        Task<bool> UpdateAsync(Appointment appointment);
        Task<bool> UpdateStatusAsync(Guid id, string status);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);

        // Поиск и фильтрация
        Task<List<Appointment>> GetAllAsync();
        Task<List<Appointment>> GetByDateAsync(DateTime date);
        Task<List<Appointment>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<Appointment>> GetByPatientIdAsync(Guid patientId);
        Task<List<Appointment>> GetByDoctorIdAsync(Guid doctorId);
        Task<List<Appointment>> GetByDoctorAndDateAsync(Guid doctorId, DateTime date);
        Task<List<Appointment>> GetByStatusAsync(string status);

        // Проверка доступности
        Task<bool> IsTimeSlotAvailableAsync(Guid doctorId, DateTime date, TimeSpan time);
        Task<List<TimeSpan>> GetAvailableTimeSlotsAsync(Guid doctorId, DateTime date, int serviceDuration = 30);

        // Статистика
        Task<int> GetCountByDateAsync(DateTime date);
        Task<int> GetCountByDoctorAndDateAsync(Guid doctorId, DateTime date);
        Task<int> GetCountByPatientAndDateRangeAsync(Guid patientId, DateTime startDate, DateTime endDate);
        Task<Dictionary<string, int>> GetStatusStatisticsAsync(DateTime startDate, DateTime endDate);

        // ==================== ОТЗЫВЫ ====================
        Task<bool> AddReviewAsync(Review review);
        Task<bool> HasReviewAsync(Guid appointmentId);
        Task<Review?> GetReviewByAppointmentIdAsync(Guid appointmentId);
        Task<List<Review>> GetReviewsByDoctorIdAsync(Guid doctorId);
        Task<double> GetAverageRatingForDoctorAsync(Guid doctorId);
    }
}