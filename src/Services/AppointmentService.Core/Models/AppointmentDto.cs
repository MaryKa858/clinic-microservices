using System;
using System.Collections.Generic;

namespace AppointmentService.Core.Models
{
    public class AppointmentDto
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public Guid ServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public string FormattedDateTime { get; set; } = string.Empty;
        public string DisplayStatus { get; set; } = string.Empty;

        // Данные из других сервисов
        public string PatientFullName { get; set; } = string.Empty;
        public string PatientPhone { get; set; } = string.Empty;
        public string DoctorFullName { get; set; } = string.Empty;
        public string DoctorSpecialization { get; set; } = string.Empty;

        // Данные из Service Catalog
        public string ServiceName { get; set; } = string.Empty;
        public string ServiceDescription { get; set; } = string.Empty;
        public int ServiceDuration { get; set; }
        public decimal ServicePrice { get; set; }
        public string ServiceDurationFormatted { get; set; } = string.Empty;
        public string ServicePriceFormatted { get; set; } = string.Empty;

        public static AppointmentDto FromAppointment(Appointment appointment)
        {
            return new AppointmentDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                ServiceId = appointment.ServiceId,
                AppointmentDate = appointment.AppointmentDate,
                AppointmentTime = appointment.AppointmentTime,
                Status = appointment.Status,
                Notes = appointment.Notes,
                FormattedDateTime = appointment.FormattedDateTime,
                DisplayStatus = appointment.DisplayStatus,
                PatientFullName = appointment.PatientFullName,
                PatientPhone = appointment.PatientPhone,
                DoctorFullName = appointment.DoctorFullName,
                DoctorSpecialization = appointment.DoctorSpecialization,
                ServiceName = appointment.ServiceName,
                ServiceDescription = appointment.ServiceDescription,
                ServiceDuration = appointment.ServiceDuration,
                ServicePrice = appointment.ServicePrice,
                ServiceDurationFormatted = $"{appointment.ServiceDuration} мин.",
                ServicePriceFormatted = $"{appointment.ServicePrice:C}"
            };
        }

        public Appointment ToAppointment()
        {
            return new Appointment
            {
                Id = Id,
                PatientId = PatientId,
                DoctorId = DoctorId,
                ServiceId = ServiceId,
                AppointmentDate = AppointmentDate,
                AppointmentTime = AppointmentTime,
                Status = Status,
                Notes = Notes,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                PatientFullName = PatientFullName,
                PatientPhone = PatientPhone,
                DoctorFullName = DoctorFullName,
                DoctorSpecialization = DoctorSpecialization,
                ServiceName = ServiceName,
                ServiceDescription = ServiceDescription,
                ServiceDuration = ServiceDuration,
                ServicePrice = ServicePrice
            };
        }
    }

    public class CreateAppointmentRequest
    {
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public Guid ServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdateAppointmentRequest
    {
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdateAppointmentStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }

    public class AppointmentSearchRequest
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid? PatientId { get; set; }
        public Guid? DoctorId { get; set; }
        public string? Status { get; set; }
    }

    public class TimeSlotResponse
    {
        public TimeSpan Time { get; set; }
        public string FormattedTime { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }

    public class CheckAvailabilityRequest
    {
        public Guid DoctorId { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
    }
}