namespace AppointmentService.API.Models
{
    public class ServiceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public string DisplayPrice { get; set; } = string.Empty;
        public string DurationFormatted { get; set; } = string.Empty;
    }
}