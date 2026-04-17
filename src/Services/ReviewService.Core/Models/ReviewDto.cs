using System;

namespace ReviewService.Core.Models
{
    public class ReviewDto
    {
        public Guid Id { get; set; }
        public Guid AppointmentId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string DisplayRating { get; set; } = string.Empty;

        // Данные из других сервисов
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }

        public static ReviewDto FromReview(Review review)
        {
            return new ReviewDto
            {
                Id = review.Id,
                AppointmentId = review.AppointmentId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                DisplayRating = review.DisplayRating
            };
        }

        public Review ToReview()
        {
            return new Review
            {
                Id = Id,
                AppointmentId = AppointmentId,
                Rating = Rating,
                Comment = Comment,
                CreatedAt = DateTime.UtcNow
            };
        }
    }

    public class CreateReviewRequest
    {
        public Guid AppointmentId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }

    public class UpdateReviewRequest
    {
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}