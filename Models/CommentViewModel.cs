// Models/Comment.cs
public class Comment
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Navigation
    // public CreatorUsername? User { get; set; }
}