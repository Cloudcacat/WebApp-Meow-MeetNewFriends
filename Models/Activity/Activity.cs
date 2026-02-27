public class Activity
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string CreatorId { get; set; } 
    public ApplicationUser? Creator { get; set; }
    public required string Category { get; set; }
    public DateOnly ActivityDate { get; set; }
    public required int MaxParticipants { get; set; }
    public required string Place { get; set; }
    public DateOnly CloseDate { get; set; }
    public int MinAge { get; set; }
    public List<string>? Question { get; set; }
<<<<<<< HEAD
    public required string Description { get; set; }
    public string? Status { get; set; } 
=======
    public string? Description { get; set; }
    public string? Status { get; set; } // Open / Closed
>>>>>>> afc83d25b8b85592a2dbdbffce2c76d6b5919199
    public string? CoverImageUrl  { get; set; }
    public Boolean optionCloseByMax {get;set; }
    public ICollection<Participant>? Participants { get; set; }
    public ICollection<Comment>? Comments { get; set; }

}