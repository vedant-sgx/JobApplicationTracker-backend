using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobApplicationTracker.Models
{
    public class Interview
    {
        [Key]
        public int InterviewId { get; set; }

        // FK to Application
        [ForeignKey(nameof(Application))]
        public int ApplicationId { get; set; }
        public Application Application { get; set; } = null!;

        public DateTime Date { get; set; }

        [MaxLength(200)]
        public string? Interviewer { get; set; }

        public string? Notes { get; set; }

        [MaxLength(100)]
        public string? Outcome { get; set; }   // e.g., "Passed", "Rejected", "Pending"
    }
}
