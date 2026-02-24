using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;
using WebApp_Meow_MeetNewFriends.Data;
using Microsoft.EntityFrameworkCore;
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
            
        var activities = await _context.Activities
            .Include(a => a.Creator)
            .ToListAsync();

        var model = activities.Select(a => new ActivityCardModel
        {

            ApplicationUser = a.Creator,
            Activity = a
        }).ToList();

        var ViewModel = new ViewUserModelActivity
        {
            User = user,
            ActivityCardModel = model
        };
        return View(ViewModel);
    }
}