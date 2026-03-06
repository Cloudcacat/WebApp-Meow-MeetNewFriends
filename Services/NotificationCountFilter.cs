using Microsoft.EntityFrameworkCore;
using WebApp_Meow_MeetNewFriends.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Filters;
public class NotificationCountFilter : IAsyncActionFilter
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public NotificationCountFilter(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var user = await _userManager.GetUserAsync(context.HttpContext.User);
        if (user != null)
        {
            var count = await _context.Notifications
                .CountAsync(n => n.ApplicationUserId == user.Id && !n.StatusRead);
            context.HttpContext.Items["UnreadCount"] = count;
        }
        await next();
    }
}