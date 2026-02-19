using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;
namespace WebApp_Meow_MeetNewFriends.Controllers;

public class ProfileController : Controller
{
    public IActionResult Index()
    {
        var model = ActivityCard.activitydata();
        return View("Index", model);
    }

}