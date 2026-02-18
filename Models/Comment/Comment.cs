using System.ComponentModel.DataAnnotations;

public class NewBaseType
{
    public required Application User { get; set; }
}

public class Comment : NewBaseType
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public required Event Event { get; set; }

    public required string UserId { get; set; }
    
    public required string Content { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Reply>? Replies { get; set; }
}
