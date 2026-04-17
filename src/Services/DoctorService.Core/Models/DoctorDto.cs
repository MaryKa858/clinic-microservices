using System;
using System.Collections.Generic;

namespace DoctorService.Core.Models
{
    public class DoctorDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string DisplayStatus { get; set; } = string.Empty;

        public static DoctorDto FromDoctor(Doctor doctor)
        {
            return new DoctorDto
            {
                Id = doctor.Id,
                FirstName = doctor.FirstName,
                LastName = doctor.LastName,
                MiddleName = doctor.MiddleName,
                Specialization = doctor.Specialization,
                LicenseNumber = doctor.LicenseNumber,
                Phone = doctor.Phone,
                Email = doctor.Email,
                IsActive = doctor.IsActive,
                FullName = doctor.FullName,
                ShortName = doctor.ShortName,
                DisplayStatus = doctor.DisplayStatus
            };
        }

        public Doctor ToDoctor()
        {
            return new Doctor
            {
                Id = Id,
                FirstName = FirstName,
                LastName = LastName,
                MiddleName = MiddleName,
                Specialization = Specialization,
                LicenseNumber = LicenseNumber,
                Phone = Phone,
                Email = Email,
                IsActive = IsActive,
                CreatedAt = DateTime.UtcNow
            };
        }
    }

    public class CreateDoctorRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }

    public class UpdateDoctorRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }

    public class DoctorScheduleDto
    {
        public Guid Id { get; set; }
        public Guid DoctorId { get; set; }
        public int DayOfWeek { get; set; }
        public string DayName { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string TimeRange { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string DisplayStatus { get; set; } = string.Empty;

        public static DoctorScheduleDto FromSchedule(DoctorSchedule schedule)
        {
            return new DoctorScheduleDto
            {
                Id = schedule.Id,
                DoctorId = schedule.DoctorId,
                DayOfWeek = schedule.DayOfWeek,
                DayName = schedule.DayName,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime,
                TimeRange = schedule.TimeRange,
                IsActive = schedule.IsActive,
                DisplayStatus = schedule.DisplayStatus
            };
        }

        public DoctorSchedule ToSchedule()
        {
            return new DoctorSchedule
            {
                Id = Id,
                DoctorId = DoctorId,
                DayOfWeek = DayOfWeek,
                StartTime = StartTime,
                EndTime = EndTime,
                IsActive = IsActive
            };
        }
    }

    public class CreateScheduleRequest
    {
        public Guid DoctorId { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateScheduleRequest
    {
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsActive { get; set; } = true;
    }
}