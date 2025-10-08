namespace JobApplicationTracker.DTOs
{
    public class ApplicationRequestDto
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public int StatusId { get; set; }
        public string? ResumeVersion { get; set; }
    }

    public class ApplicationResponseDto
    {
        public int ApplicationId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public int RoleId { get; set; }
        public string RoleTitle { get; set; } = null!;
        public int StatusId { get; set; }
        public string StatusName { get; set; } = null!;
        public DateTime AppliedDate { get; set; }
    }
}
