namespace JobApplicationTracker.DTOs
{
    public class StatusRequestDto
    {
        public string Name { get; set; } = null!;
    }

    public class StatusResponseDto
    {
        public int StatusId { get; set; }
        public string Name { get; set; } = null!;
    }
}
