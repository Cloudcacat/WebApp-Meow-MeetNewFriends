using Microsoft.AspNetCore.Identity;

public class Application : IdentityUser
{
    public DateTime? BirthDay { get; set; }
    public string? Gender { get; set; }
    public string? Phone { get; set; }
    public string? ProfilePicture { get; set; }
    public ICollection<Event>? CreatedEvents { get; set; }
    public ICollection<Participant>? Participants { get; set; }
    public ICollection<Comment>? Comments { get; set; }
}
