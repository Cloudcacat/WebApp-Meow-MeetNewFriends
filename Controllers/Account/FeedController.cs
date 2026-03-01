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



    public async Task<IActionResult> Index()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var user = await _userManager.GetUserAsync(HttpContext.User);
        var query = _context.Activities
            .Include(a => a.Creator)
            .Include(a => a.Participants)
            .Where(a=> a.CloseDate >= today)
            .AsQueryable();

        if (user != null)
        {
            query = query.Where(a => a.CreatorId != user.Id);
            if (user.BirthDay != null && user.BirthDay.HasValue)
            {
                
                var age = today.Year - user.BirthDay.Value.Year;
                if (user.BirthDay.Value > today.AddYears(-age))
                    age--;
                query = query.Where(a => a.MinAge <= age);
            }

        }


        var activities = await query
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();


        var model = activities.Select(a => new ActivityCardModel
        {
            Creator = a.Creator,
            Activity = a,

        }).ToList();

        var ViewModel = new ViewUserModelActivity
        {
            User = user,
            ActivityCardModel = model
        };

        return View(ViewModel);
    }

    public async Task<IActionResult> Filter(List<string> category, string sort)
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        var activities = await _context.Activities
            .Include(a => a.Creator)
            .Include(a => a.Participants)
            .OrderByDescending(c => c.Timestamp)
            .ToListAsync();
        var activityCards = await Task.WhenAll(
    activities.Select(async a => new ActivityCardModel
    {
        Creator = await _userManager.FindByIdAsync(a.CreatorId),
        Activity = a
    })
                                                );

        if (category != null)
        {
            if (category.Any())
            {
                activities = activities
                    .Where(card => category.Contains(card.Category))
                    .ToList();
            }
        }
        var model = await Task.WhenAll(
    activities.Select(async a => new ActivityCardModel
    {
        Creator = await _userManager.FindByIdAsync(a.CreatorId),
        Activity = a
    }));
        var sortedModel = sort switch
        {
            "ActivityDate" => model.OrderByDescending(c => c.Activity?.ActivityDate).ToList(),
            "CloseDate" => model.OrderByDescending(c => c.Activity?.CloseDate).ToList(),
            _ => model.OrderByDescending(c => c.Activity?.Timestamp).ToList()
        };

        return PartialView("_ActivityFilter", new ViewUserModelActivity
        {
            User = user,
            ActivityCardModel = sortedModel
        });





    }
    public async Task<IActionResult> Search(String search_input)
    {

        var user = await _userManager.GetUserAsync(HttpContext.User);
        var activities = await _context.Activities
            .Include(a => a.Creator)
            .Include(a => a.Participants)
            .OrderByDescending(c => c.Timestamp)
            .ToListAsync();
        var activityCards = await Task.WhenAll(
            activities.Select(async a => new ActivityCardModel
            {
                Creator = await _userManager.FindByIdAsync(a.CreatorId),
                Activity = a
            })
                                        );
        if (search_input == null)
        {
            return PartialView("_ActivityFilter", new ViewUserModelActivity
            {
                User = user,
                ActivityCardModel = activityCards.ToList()
            });
        }
        else
        {
            search_input = search_input.ToLower();
            activities = activities
.Where(a =>
    a.Name.ToLower().Contains(search_input) ||
    (a.Description != null && a.Description.ToLower().Contains(search_input))
)
            .ToList();
        }
        var model = await Task.WhenAll(
    activities.Select(async a => new ActivityCardModel
    {
        Creator = await _userManager.FindByIdAsync(a.CreatorId),
        Activity = a
    })
                                                );
        return PartialView("_ActivityFilter", new ViewUserModelActivity
        {
            User = user,
            ActivityCardModel = model.ToList()
        });

    }

}