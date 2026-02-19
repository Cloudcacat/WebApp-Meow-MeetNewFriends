using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;
namespace WebApp_Meow_MeetNewFriends.Controllers;

public class FeedController : Controller
{
    public IActionResult Index()
    {

        var model = ActivityCard.activitydata();
        return View("Index", model);

    }
    public IActionResult category_tag()
    {
        var model = ActivityCard.activitydata();
        return View("category_tag", model);
    }

}