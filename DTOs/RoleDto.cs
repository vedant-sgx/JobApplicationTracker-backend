namespace JobApplicationTracker.DTOs
{
    public class RoleRequestDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int CompanyId { get; set; }
    }

    public class RoleResponseDto
    {
        public int RoleId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = null!;
    }
}
