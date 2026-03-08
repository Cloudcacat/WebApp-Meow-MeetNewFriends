using System.ComponentModel.DataAnnotations;
namespace WebApp_Meow_MeetNewFriends.Models;

public class RegisterViewModel
{
    public required string Username { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Gender { get; set; }
    public DateOnly? BirthDay { get; set; }
    public string? PhoneNumber { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }

    [Required]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    public required string ConfirmPassword { get; set; }

    public List<string>? SelectedInterests { get; set; }
}
