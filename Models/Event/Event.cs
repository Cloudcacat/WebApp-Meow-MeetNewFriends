public class Event
{
    public int Id { get; set; }

    public required string Name { get; set; }
    public required string Category { get; set; }
    public DateTime EventDate { get; set; }
    public required string Place { get; set; }
    public required string Description { get; set; }
    public string? CoverImageUrl  { get; set; }
    // Creator
    public required string CreatorId { get; set; }
    public required ApplicationUser Creator { get; set; }

    public ICollection<Participant>? Participants { get; set; }
    public ICollection<Comment>? Comments { get; set; }
}