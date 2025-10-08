namespace JobApplicationTracker.DTOs
{
    public class InterviewRequestDto
    {
        public int ApplicationId { get; set; }
        public DateTime Date { get; set; }
        public string? Interviewer { get; set; }
        public string? Notes { get; set; }
        public string? Outcome { get; set; }
    }

    public class InterviewResponseDto
    {
        public int InterviewId { get; set; }
        public int ApplicationId { get; set; }
        public DateTime Date { get; set; }
        public string? Interviewer { get; set; }
        public string? Notes { get; set; }
        public string? Outcome { get; set; }
    }
}
