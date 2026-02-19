public class Comment
{
    public int Id { get; set; }

    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int EventId { get; set; }
    public required Event Event { get; set; }

    public required string UserId { get; set; }
    public required ApplicationUser User { get; set; }
}

