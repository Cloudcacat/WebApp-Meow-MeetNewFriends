using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace WebApp_Meow_MeetNewFriends.Controllers;

public class FeedController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}