using WebApp_Meow_MeetNewFriends.Models;
using WebApp_Meow_MeetNewFriends.Data;
namespace WebApp_Meow_MeetNewFriends.Models;

public class ActivityCardModel
{
    public ApplicationUser? ApplicationUser { get; set; }
    public Activity? Activity { get; set; }
}