using Microsoft.AspNetCore.Identity;
public class ApplicationUser : IdentityUser
{
    public DateTime? BirthDay { get; set; }
    public string? Gender { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public ICollection<Event>? CreatedEvents { get; set; }
    public ICollection<Participant>? Participations { get; set; }
}
