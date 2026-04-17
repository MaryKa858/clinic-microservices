using System;
using System.Collections.Generic;

namespace ServiceCatalog.Core.Models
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
        public string DisplayStatus { get; set; } = string.Empty;

        public static ServiceDto FromService(Service service)
        {
            return new ServiceDto
            {
                Id = service.Id,
                Name = service.Name,
                Description = service.Description,
                DurationMinutes = service.DurationMinutes,
                Price = service.Price,
                IsActive = service.IsActive,
                DisplayPrice = service.DisplayPrice,
                DurationFormatted = service.DurationFormatted,
                DisplayStatus = service.DisplayStatus
            };
        }

        public Service ToService()
        {
            return new Service
            {
                Id = Id,
                Name = Name,
                Description = Description,
                DurationMinutes = DurationMinutes,
                Price = Price,
                IsActive = IsActive,
                CreatedAt = DateTime.UtcNow
            };
        }
    }

    public class CreateServiceRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateServiceRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
    }
}