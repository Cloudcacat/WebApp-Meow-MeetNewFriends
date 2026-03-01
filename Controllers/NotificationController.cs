using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;
using WebApp_Meow_MeetNewFriends.Data;
namespace WebApp_Meow_MeetNewFriends.Controllers;

using Microsoft.EntityFrameworkCore;

public class NotificationController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    public NotificationController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _context = context;
        _userManager = userManager;
    }
    [Authorize]

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        var activities = await _context.Activities
            .Include(a => a.Creator)
            .Where(a => a.Creator.Id == user.Id)
            .ToListAsync();

        if (!activities.Any())
        {
            return View("Blank"); 
        }

        var model = activities.Select(a => new ActivityCardModel
        {
            ApplicationUser = a.Creator,
            Activity = a,
        }).ToList();

        return View(new ViewUserModelActivity
        {
            User = user,
            ActivityCardModel = model
        });
    }

    public IActionResult Blank()
    {
        return View();
    }
}