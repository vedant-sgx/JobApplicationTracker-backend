using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobApplicationTracker.Models;

namespace JobApplicationTracker.Models
{
    // Maps to Applications table by default
    public class Application
    {
        [Key]
        public int ApplicationId { get; set; }

        // FK to User
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        // FK to Role
        [ForeignKey(nameof(Role))]
        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;

        // FK to Status
        [ForeignKey(nameof(Status))]
        public int StatusId { get; set; }
        public Status Status { get; set; } = null!;

        public DateTime AppliedDate { get; set; } = DateTime.UtcNow;

        [MaxLength(100)]
        public string? ResumeVersion { get; set; }

        // Navigation: application can have multiple interviews
        public ICollection<Interview> Interviews { get; set; } = new List<Interview>();
    }
}
