using System.ComponentModel.DataAnnotations;
namespace WebApp_Meow_MeetNewFriends.Models;

public class RegisterOauthViewModel
{
    public required string Username { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Gender { get; set; }
    public DateOnly? BirthDay { get; set; }
    public string? PhoneNumber { get; set; }
    public required string Email { get; set; }
    public List<string>? SelectedInterests { get; set; }
}
