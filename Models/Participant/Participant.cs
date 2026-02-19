public class Participant
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public required Event Event { get; set; }

    public required string UserId { get; set; }
    public required ApplicationUser User { get; set; }

    public required string Status { get; set; } // Pending / Approved
}
