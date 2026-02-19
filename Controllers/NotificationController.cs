using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;
namespace WebApp_Meow_MeetNewFriends.Controllers;

public class NotificationController : Controller
{
    public IActionResult Index()
    {
        var model = NotificationCard.Notificationdata();
        return View("Index", model);
    }

    public IActionResult blank()
    {
        return View();
    }
}