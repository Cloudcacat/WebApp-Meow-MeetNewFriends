namespace WebApp_Meow_MeetNewFriends.Data;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


public class CommentController : Controller
{
    private readonly ApplicationDbContext _context;

    public CommentController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> LoadMore(int activityId, int skip)
    {
        var comments = await _context.Comments
            .Where(c => c.ActivityId == activityId)
            .Include(c => c.User)
            .OrderByDescending(c => c.CreatedAt)
            .Skip(skip)
            .Take(3)
            .Select(c => new
            {
                c.Id,
                c.Content,
                UserName = c.User.UserName,
                ProfilePicture = c.User.ProfilePicture,
                ReplyCount = c.Replies.Count()
            })
            .ToListAsync();

        return Json(comments);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int activityId, string content)
    {
        if (!User.Identity!.IsAuthenticated)
            return Unauthorized();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var comment = new Comment
        {
            ActivityId = activityId,
            Content = content,
            UserId = userId!,
            Activity = _context.Activities.Find(activityId)!,
            User = _context.Users.Find(User.FindFirstValue(ClaimTypes.NameIdentifier)!)!
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok();
    }
}