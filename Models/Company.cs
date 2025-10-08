using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace JobApplicationTracker.Models
{
    public class Company
    {
        [Key]
        public int CompanyId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = null!;

        [MaxLength(200)]
        public string? Location { get; set; }

        // Navigation
        public ICollection<Role> Roles { get; set; } = new List<Role>();
    }
}
