public class Event
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public DateTime EventDate { get; set; }

    public int MaxParticipants { get; set; }

    public string? Description { get; set; }
}