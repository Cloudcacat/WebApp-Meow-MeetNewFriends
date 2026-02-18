using WebApp_Meow_MeetNewFriends.Models;

public class EventDetailsViewModel
{
    public required Event Event { get; set; }
    public required List<Comment> Comments { get; set; }
    public required List<Participant> Participants { get; set; }
}
