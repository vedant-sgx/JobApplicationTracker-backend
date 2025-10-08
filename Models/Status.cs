using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JobApplicationTracker.Models
{
    public class Status
    {
        [Key]
        public int StatusId { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = null!; // e.g., "Applied", "Interview", "Offer", "Rejected"

        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
