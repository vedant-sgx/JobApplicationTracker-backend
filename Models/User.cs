using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static System.Net.Mime.MediaTypeNames;

namespace JobApplicationTracker.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required, MaxLength(256), EmailAddress]
        public string Email { get; set; } = null!;

        // Store hashed password only
        [Required]
        public string PasswordHash { get; set; } = null!;

        // Navigation: one user can have many applications
        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}

