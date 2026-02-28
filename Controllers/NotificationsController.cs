using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;
using WebApp_Meow_MeetNewFriends.Data;

namespace WebApp_Meow_MeetNewFriends.Controllers;

using Microsoft.EntityFrameworkCore;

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
        var activities = await _context.Activities
    .Include(a => a.Creator)
    .Include(a => a.Participants)
    .Where(a => a.CreatorId == user.Id || a.Participants.Any(p => p.UserId == user.Id))
    .ToListAsync();

        if (!activities.Any())
        {
            return View("blank");
        }

        var model =
       await Task.WhenAll(
    activities.Select(async a => new NotifycardModel
    {
        ApplicationUser = await _userManager.FindByIdAsync(a.CreatorId),
        Creator = a.Creator,
        Participants = a.Participants.FirstOrDefault(p => p.UserId == user.Id),
        Activity = a
    })
                                                );

        return View(new NotifyModel
        {
            User = user,
            NotifycardModel = model.ToList()
        });
    }

}