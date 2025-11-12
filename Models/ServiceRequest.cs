using System;
using System.ComponentModel.DataAnnotations;

namespace MuniLink.Models
{
    public class ServiceRequest
    {
        public string RequestId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required.")]
        public string Location { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Submitted";



        [Required(ErrorMessage = "Priority is required.")]
        [Range(1, 3, ErrorMessage = "Priority must be 1 (High), 2 (Medium), or 3 (Low).")]
        public int Priority { get; set; } = 2;

        [Required(ErrorMessage = "Category is required.")]
        public string Category { get; set; } = string.Empty;

        public double Latitude { get; set; } = -26.2041;
        public double Longitude { get; set; } = 28.0473;

        public ServiceRequest()
        {
            RequestId = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        }
    }
}