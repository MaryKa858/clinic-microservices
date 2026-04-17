using System;
using System.Collections.Generic;

namespace DoctorService.Core.Models
{
    public class Doctor
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }

        // Вычисляемые свойства
        public string FullName
        {
            get
            {
                var parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(LastName)) parts.Add(LastName);
                if (!string.IsNullOrWhiteSpace(FirstName)) parts.Add(FirstName);
                if (!string.IsNullOrWhiteSpace(MiddleName)) parts.Add(MiddleName);
                return parts.Count > 0 ? string.Join(" ", parts) : "Не указано";
            }
        }

        public string ShortName
        {
            get
            {
                var parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(LastName)) parts.Add(LastName);
                if (!string.IsNullOrWhiteSpace(FirstName) && FirstName.Length > 0)
                    parts.Add($"{FirstName[0]}.");
                if (!string.IsNullOrWhiteSpace(MiddleName) && MiddleName.Length > 0)
                    parts.Add($"{MiddleName[0]}.");
                return parts.Count > 0 ? string.Join(" ", parts) : "Не указано";
            }
        }

        public string FullInfo => $"{FullName} - {Specialization}";
        public string DisplayStatus => IsActive ? "Активен" : "Не активен";
    }
}