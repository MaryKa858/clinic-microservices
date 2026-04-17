using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DoctorService.Core.Models;

namespace DoctorService.Infrastructure.Repositories
{
    public interface IDoctorRepository
    {
        // Doctors
        Task<Doctor> CreateAsync(Doctor doctor);
        Task<Doctor?> GetByIdAsync(Guid id);
        Task<List<Doctor>> GetAllAsync();
        Task<List<Doctor>> GetBySpecializationAsync(string specialization);
        Task<List<Doctor>> GetActiveDoctorsAsync();
        Task<bool> UpdateAsync(Doctor doctor);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
        Task<bool> ExistsByLicenseAsync(string licenseNumber);

        // Schedules
        Task<DoctorSchedule> CreateScheduleAsync(DoctorSchedule schedule);
        Task<List<DoctorSchedule>> GetSchedulesByDoctorIdAsync(Guid doctorId);
        Task<DoctorSchedule?> GetScheduleByIdAsync(Guid scheduleId);
        Task<List<DoctorSchedule>> GetSchedulesByDayAsync(int dayOfWeek);
        Task<bool> UpdateScheduleAsync(DoctorSchedule schedule);
        Task<bool> DeleteScheduleAsync(Guid scheduleId);
        Task<bool> ScheduleExistsAsync(Guid doctorId, int dayOfWeek);
    }
}