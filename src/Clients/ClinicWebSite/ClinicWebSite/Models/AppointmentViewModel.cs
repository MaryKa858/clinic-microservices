using System.ComponentModel.DataAnnotations;

namespace ClinicWebSite.Models
{
    public class AppointmentViewModel
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public Guid ServiceId { get; set; }

        [Display(Name = "Дата приема")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Выберите дату")]
        public DateTime AppointmentDate { get; set; }

        [Display(Name = "Время")]
        [Required(ErrorMessage = "Выберите время")]
        public TimeSpan AppointmentTime { get; set; }

        public string Status { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

        // Отображаемые поля
        public string FormattedDateTime => $"{AppointmentDate:dd.MM.yyyy} {AppointmentTime:hh\\:mm}";
        public string DisplayStatus => Status switch
        {
            "scheduled" => "Запланирован",
            "completed" => "Завершен",
            "cancelled" => "Отменен",
            "no_show" => "Не явился",
            _ => Status
        };

        // Данные из других сервисов
        public string DoctorName { get; set; } = string.Empty;
        public string DoctorSpecialization { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public int ServiceDuration { get; set; }
        public decimal ServicePrice { get; set; }
    }

    public class CreateAppointmentViewModel
    {
        [Display(Name = "Дата приема")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Выберите дату")]
        public DateTime AppointmentDate { get; set; } = DateTime.Now.AddDays(1);

        [Display(Name = "Время")]
        [Required(ErrorMessage = "Выберите время")]
        public string SelectedTime { get; set; } = string.Empty;

        [Display(Name = "Врач")]
        [Required(ErrorMessage = "Выберите врача")]
        public Guid DoctorId { get; set; }

        [Display(Name = "Услуга")]
        [Required(ErrorMessage = "Выберите услугу")]
        public Guid ServiceId { get; set; }

        public List<DoctorItem> Doctors { get; set; } = new();
        public List<ServiceItem> Services { get; set; } = new();
        public List<TimeSlotItem> AvailableTimeSlots { get; set; } = new();
    }

    public class DoctorItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
    }

    public class ServiceItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Duration { get; set; }
        public decimal Price { get; set; }
        public string DisplayText => $"{Name} - {Price:C} ({Duration} мин.)";
    }

    public class TimeSlotItem
    {
        public string Time { get; set; } = string.Empty;
        public string FormattedTime { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }

    public class ReviewViewModel
    {
        public Guid AppointmentId { get; set; }

        [Display(Name = "Оценка")]
        [Required(ErrorMessage = "Поставьте оценку")]
        [Range(1, 5, ErrorMessage = "Оценка должна быть от 1 до 5")]
        public int Rating { get; set; }

        [Display(Name = "Комментарий")]
        [StringLength(500, ErrorMessage = "Комментарий не должен превышать 500 символов")]
        public string Comment { get; set; } = string.Empty;

        public string DoctorName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public string AppointmentDate { get; set; } = string.Empty;
    }
}