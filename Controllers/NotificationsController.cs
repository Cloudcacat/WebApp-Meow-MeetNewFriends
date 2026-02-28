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
            ///.Include(n => n.Activity)
            ///.Where(n => n.UserId == user.Id)
            .ToListAsync();
        var model = await Task.WhenAll(notifications.Select(async a => new NotifyModel
        {
            User = user,
            UnreadNotifications = notifications.Where(n => n.StatusRead == false).OrderByDescending(c => c.Timestamp) ,
            ReadNotifications = notifications.Where(n => n.StatusRead == true).OrderByDescending(c => c.Timestamp)
        }));
        

        return View(model);

    }

}