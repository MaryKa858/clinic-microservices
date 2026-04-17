namespace ClinicWebSite.Models
{
    public class Appointment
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
        public string DoctorFullName { get; set; } = string.Empty;
        public string DoctorSpecialization { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public int ServiceDuration { get; set; }
        public decimal ServicePrice { get; set; }
        public string ServiceDurationFormatted { get; set; } = string.Empty;
        public string ServicePriceFormatted { get; set; } = string.Empty;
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

    public class TimeSlotResponse
    {
        public TimeSpan Time { get; set; }
        public string FormattedTime { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }

    public class ReviewRequest
    {
        public Guid AppointmentId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}