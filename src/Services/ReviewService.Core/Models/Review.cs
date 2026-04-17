using System;

namespace ReviewService.Core.Models
{
    public class Review
    {
        public Guid Id { get; set; }
        public Guid AppointmentId { get; set; }
        public int Rating { get; set; } // 1-5
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        // Вычисляемые свойства
        public string DisplayRating => $"{Rating} ★";
    }
}