namespace WebApp_Meow_MeetNewFriends.Data;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApp_Meow_MeetNewFriends.Models;

public class ActivityController : Controller
{

    private readonly ApplicationDbContext _context;
    public ActivityController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Detail(int id)
    {
        var activity = await _context.Activities
            .Include(a => a.Creator)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity == null) return NotFound();

        var commentsQuery = _context.Comments
            .Where(c => c.ActivityId == id)
            .OrderByDescending(c => c.CreatedAt);

        var topComments = await commentsQuery
            .Take(2)
            .Select(c => new CommentViewModel
            {
                Id = c.Id,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UserName = c.User.UserName!,
                ProfilePicture = c.User.ProfilePicture,
                ReplyCount = c.Replies.Count()
            })
            .ToListAsync();

        var totalCommentCount = await commentsQuery.CountAsync();

        ApplicationUser? currentUser = null;

        if (User.Identity!.IsAuthenticated)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            currentUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
        }
        var vm = new ActivityDetailViewModel
        {
            Activity = activity,
            TopComments = topComments,
            ExtraCommentCount = totalCommentCount - topComments.Count,
            CurrentUserName = currentUser?.UserName,
            CurrentUserProfilePicture = currentUser?.ProfilePicture
        };
        return View(vm);
    }

    // --- หน้า AnswerQuestion (หน้าตอบคำถามเพื่อขอเข้าร่วม) ---
    public async Task<IActionResult> AnswerQuestion(int? id)
    {
        if (id == null) return NotFound();

        var activity = await _context.Activities
            .FirstOrDefaultAsync(m => m.Id == id);

        if (activity == null) return NotFound();

        return View(activity);
    }

    [HttpPost]
    public async Task<IActionResult> CloseSignUp(int ActivityId)
    {
        TempData["Closed"] = true;
        return RedirectToAction("Detail", new { id = ActivityId });
    }
}
