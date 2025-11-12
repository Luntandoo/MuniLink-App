using System;
using System.ComponentModel.DataAnnotations;

namespace MuniLink.Models
{
    public class Issue
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

   
        // Reference: Microsoft Docs, "File Uploads in ASP.NET Core", 2021. Available at: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads
        public string? MediaFileName { get; set; } // optional: stores relative path to file in wwwroot/uploads

        // Track when issue was reported
        public DateTime DateReported { get; set; } = DateTime.Now; // store the date in which the issue was reported
    }
}
