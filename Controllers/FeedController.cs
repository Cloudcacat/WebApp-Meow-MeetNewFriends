using System.ComponentModel.DataAnnotations;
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

    public IActionResult Filter(List<string> category)
    {
        var result = ActivityCard.activitydata();
        if (category.Contains("all"))
        {
            return PartialView("_ActivityFilter", result);
        }
        else if (category != null && category.Any())
        {
            result = result
                .Where(card => category.Contains(card.Category))
                .ToList();
        }
        return PartialView("_ActivityFilter", result);

    }
    public IActionResult category_tag()
    {
        var model = ActivityCard.activitydata();
        return View("category_tag", model);
    }

}