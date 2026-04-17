using System;

namespace AppointmentService.Core.Models
{
    public class Appointment
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public Guid ServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string Status { get; set; } = "scheduled";
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Вычисляемые свойства
        public DateTime DateTime => AppointmentDate.Add(AppointmentTime);
        public string FormattedTime => AppointmentTime.ToString(@"hh\:mm");
        public string FormattedDateTime => $"{AppointmentDate:dd.MM.yyyy} {FormattedTime}";

        public string DisplayStatus
        {
            get
            {
                return Status switch
                {
                    "scheduled" => "Запланирован",
                    "completed" => "Завершен",
                    "cancelled" => "Отменен",
                    "no_show" => "Не явился",
                    _ => Status
                };
            }
        }

        // Эти свойства будут заполняться из других сервисов
        public string PatientFullName { get; set; } = string.Empty;
        public string PatientPhone { get; set; } = string.Empty;
        public string DoctorFullName { get; set; } = string.Empty;
        public string DoctorSpecialization { get; set; } = string.Empty;

        // Данные из Service Catalog
        public string ServiceName { get; set; } = string.Empty;
        public string ServiceDescription { get; set; } = string.Empty;
        public int ServiceDuration { get; set; }
        public decimal ServicePrice { get; set; }
    }
}