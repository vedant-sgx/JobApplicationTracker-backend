namespace JobApplicationTracker.DTOs
{
    public class CompanyRequestDto
    {
        public string Name { get; set; } = null!;
        public string? Location { get; set; }
    }

    public class CompanyResponseDto
    {
        public int CompanyId { get; set; }
        public string Name { get; set; } = null!;
        public string? Location { get; set; }
    }
}
