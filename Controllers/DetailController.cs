using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;
using WebApp_Meow_MeetNewFriends.Data;
using Microsoft.EntityFrameworkCore;
namespace WebApp_Meow_MeetNewFriends.Controllers;

public class DetailController : Controller
{
    private readonly ApplicationDbContext _context;

    public DetailController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(int id)
    {
        var activity = _context.Activities
            .FirstOrDefault(a => a.Id == id);

        return View(activity);
    }
}