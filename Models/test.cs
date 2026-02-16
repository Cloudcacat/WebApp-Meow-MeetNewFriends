namespace WebApp_Meow_MeetNewFriends.Models;
public class HomeViewModel
{
    Random rand = new Random();
    public string? Message { get; set; }
    public void RandomColor()
    {
        string[] colors = { "Red", "Green", "Blue", "Yellow", "Purple" };
        int index = rand.Next(colors.Length);
        Message = colors[index];
    }
}