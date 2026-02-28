using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;
using WebApp_Meow_MeetNewFriends.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
namespace WebApp_Meow_MeetNewFriends.Controllers;

public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public ProfileController(
    UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }


    [Authorize]
    public async Task<IActionResult> Index()
    {

        var user = await _userManager.GetUserAsync(User);
        Console.WriteLine(user.PhoneNumber);
        var activities = await _context.Activities
            .Include(a => a.Creator)
            .Include(a => a.Participants)
            .ToListAsync();

        var model = await Task.WhenAll(
            activities.Select(async a => new ActivityCardModel
            {
                Creator = await _userManager.FindByIdAsync(a.CreatorId),
                Activity = a
            })
                                        );

        var ViewModel = new ViewUserModelActivity
        {
            User = user,
            ActivityCardModel = new List<ActivityCardModel>()
        };

        return View(ViewModel);
    }

    public async Task<IActionResult> LoadActivities(string type)
    {
        var user = await _userManager.GetUserAsync(User);

        var activities = await FilteredActivities(type, user);

        var model = activities.Select(a => new ActivityCardModel
        {

            ApplicationUser = a.Creator,
            Activity = a
        }).ToList();

        return PartialView("_ActivityFilter", new ViewUserModelActivity
        {
            User = user,
            ActivityCardModel = model
        });
    }
    public async Task<ViewUserModelActivity> FilteredActivities(string type, ApplicationUser user)
    {
        if (type == "Othersactivity")
        {
            var activities = await _context.Activities
            .Include(a => a.Creator)
            .Include(a => a.Participants)
            .Where(a => a.Participants.Any(p => p.User.Id == user.Id))
            .ToListAsync();

            var model = await Task.WhenAll(
                activities.Select(async a => new ActivityCardModel
                {
                    Creator = await _userManager.FindByIdAsync(a.CreatorId),
                    Activity = a
                })
                                            );

             var card = new ViewUserModelActivity
            {
                User = user,
                ActivityCardModel = model.ToList()
            };
            return card;
        }
        else
        {
            var activities = await _context.Activities
             .Include(a => a.Creator)
             .Include(a => a.Participants)
             .Where(a => a.Creator.Id == user.Id)
             .ToListAsync();

            var model = await Task.WhenAll(
                activities.Select(async a => new ActivityCardModel
                {
                    Creator = await _userManager.FindByIdAsync(a.CreatorId),
                    Activity = a
                })
                                            );
            var card = new ViewUserModelActivity
            {
                User = user,
                ActivityCardModel = model.ToList()
            };
            return card;
        }


    }

    [HttpGet]
    public async Task<IActionResult> EditProfile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("Login", "Account");

        var model = new EditProfileViewModel
        {
            Username = user.UserName,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Gender = user.Gender,
            BirthDay = user.BirthDay,
            PhoneNumber = user.PhoneNumber,
            Email = user.Email,
            SelectedInterests = user.Interests?.ToList()
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> EditProfile(EditProfileViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("Login", "Account");

        // Check if username is taken by another user
        if (user.UserName != model.Username)
        {
            var existingUser = await _userManager.FindByNameAsync(model.Username);
            if (existingUser != null)
            {
                ModelState.AddModelError("Username", "Username is already taken.");
                return View(model);
            }
        }

        // Check if email is taken by another user
        if (user.Email != model.Email)
        {
            var existingEmail = await _userManager.FindByEmailAsync(model.Email);
            if (existingEmail != null)
            {
                ModelState.AddModelError("Email", "Email is already in use.");
                return View(model);
            }
        }

        user.UserName = model.Username;
        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.Gender = model.Gender;
        user.BirthDay = model.BirthDay;
        user.PhoneNumber = model.PhoneNumber;
        user.Email = model.Email;
        user.Interests = model.SelectedInterests?.ToArray();

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
            return RedirectToAction("Index", "Profile");

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View(model);
    }
}