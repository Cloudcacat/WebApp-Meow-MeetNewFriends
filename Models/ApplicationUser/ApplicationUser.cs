using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateOnly? BirthDay { get; set; }
    public string? Gender { get; set; }
    public string? ProfilePicture { get; set; }
    public ICollection<string>? Interests { get; set; }
    public ICollection<Event>? Events { get; set; }
    public ICollection<Participant>? Participations { get; set; }
}