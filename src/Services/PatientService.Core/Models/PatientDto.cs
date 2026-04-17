using System;

namespace PatientService.Core.Models
{
    public class PatientDto
    {
        public Guid Id { get; set; }
        public long? TelegramId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Passport { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string FormattedBirthDate { get; set; } = string.Empty;

        public static PatientDto FromPatient(Patient patient)
        {
            return new PatientDto
            {
                Id = patient.Id,
                TelegramId = patient.TelegramId,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                MiddleName = patient.MiddleName,
                Phone = patient.Phone,
                Email = patient.Email,
                BirthDate = patient.BirthDate,
                Passport = patient.Passport,
                FullName = patient.FullName,
                Age = patient.Age,
                FormattedBirthDate = patient.FormattedBirthDate
            };
        }

        public Patient ToPatient()
        {
            return new Patient
            {
                Id = Id,
                TelegramId = TelegramId,
                FirstName = FirstName,
                LastName = LastName,
                MiddleName = MiddleName,
                Phone = Phone,
                Email = Email,
                BirthDate = BirthDate,
                Passport = Passport,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }

    public class CreatePatientRequest
    {
        public long? TelegramId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Passport { get; set; } = string.Empty;
    }

    public class UpdatePatientRequest
    {
        public long? TelegramId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Passport { get; set; } = string.Empty;
    }

    public class UpdateTelegramIdRequest
    {
        public long TelegramId { get; set; }
    }
}