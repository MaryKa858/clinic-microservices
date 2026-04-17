using System;

namespace ClinicDesktop.Models
{
    public class ReviewRequest
    {
        public Guid AppointmentId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}