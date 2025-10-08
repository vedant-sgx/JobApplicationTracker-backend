using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobApplicationTracker.Models;
using static System.Net.Mime.MediaTypeNames;

namespace JobApplicationTracker.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        // Foreign key to Company
        [ForeignKey(nameof(Company))]
        public int CompanyId { get; set; }

        // Navigation
        public Company Company { get; set; } = null!;
        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
