public class Participant
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public required Event Event { get; set; }

    public required string UserId { get; set; }
    public required Application User { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
