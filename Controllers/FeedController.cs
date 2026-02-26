using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;
using WebApp_Meow_MeetNewFriends.Data;
namespace WebApp_Meow_MeetNewFriends.Controllers;

using Microsoft.EntityFrameworkCore;


public class FeedController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public FeedController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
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
            .ToListAsync();

        var model = activities.Select(a => new ActivityCardModel
        {
            ApplicationUser = a.Creator,
            Activity = a,

        }).ToList();

        foreach (var activity in activities)
        {
            Console.WriteLine(activity.ActivityDate);
        }
        var ViewModel = new ViewUserModelActivity
        {
            User = user,
            ActivityCardModel = model
        };

        return View(ViewModel);
    }

    public async Task<IActionResult> Filter(List<string> category)
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        var activities = await _context.Activities
            .Include(a => a.Creator)
            .ToListAsync();
        if (category != null)
        {
            if (!category.Any())
            {
                return PartialView("_ActivityFilter", new ViewUserModelActivity
                {
                    User = user,
                    ActivityCardModel = activities.Select(a => new ActivityCardModel
                    {
                        ApplicationUser = a.Creator,
                        Activity = a
                    }).ToList()
                });
            }
            else
            {
                activities = activities
                    .Where(card => category.Contains(card.Category))
                    .ToList();
            }
        }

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
    public async Task<IActionResult> Search(String search_input)
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        var activities = await _context.Activities
            .Include(a => a.Creator)
            .ToListAsync();
        if (search_input == null)
        {
            return PartialView("_ActivityFilter", new ViewUserModelActivity
            {
                User = user,
                ActivityCardModel = activities.Select(a => new ActivityCardModel
                {
                    ApplicationUser = a.Creator,
                    Activity = a
                }).ToList()
            });
        }
        else
        {
            search_input = search_input.ToLower();
            activities = activities
            .Where(a => a.Name.ToLower().Contains(search_input) ||
                   a.Description.ToLower().Contains(search_input))
            .ToList();
        }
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

}