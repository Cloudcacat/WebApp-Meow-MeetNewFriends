using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;
using WebApp_Meow_MeetNewFriends.Data;
using Microsoft.EntityFrameworkCore;
namespace WebApp_Meow_MeetNewFriends.Controllers;

using Microsoft.EntityFrameworkCore;
using SQLitePCL;

public class NotificationsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    public NotificationsController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _context = context;
        _userManager = userManager;
    }
    [Authorize]
    public async Task<IActionResult> Index()
{
    var user = await _userManager.GetUserAsync(HttpContext.User);

    var notifications = await _context.Notifications
        .Where(n => n.ApplicationUser.Id == user.Id)
        .Include(n=>n.Activity)
        .ToListAsync();
    var model = new NotifyModel{};
        if (notifications.Any())
        {
            model = new NotifyModel
    {
        User = user,
        
        UnreadNotifications = notifications
            .Where(n => !n.StatusRead)
            .OrderByDescending(n => n.Timestamp),

        ReadNotifications = notifications
            .Where(n => n.StatusRead)
            .OrderByDescending(n => n.Timestamp)
    }; 
        }
        else
        {
            return View("blank");
        }

    return View(model);
}

}