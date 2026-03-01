namespace WebApp_Meow_MeetNewFriends.Data;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class ReplyController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReplyController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetByComment(int commentId)
    {
        var replies = await _context.Replies
            .Where(r => r.CommentId == commentId)
            .Include(r => r.User)
            .OrderBy(r => r.CreatedAt)
            .Select(r => new
            {
                r.Id,
                r.Content,
                userId = r.UserId,
                UserName = r.User.UserName,
                r.User.ProfilePicture
            })
            .ToListAsync();
        Console.WriteLine(replies.FirstOrDefault()?.UserName);
        return Json(replies);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int commentId, string content)
    {
        var reply = new Reply
        {
            CommentId = commentId,
            Content = content,
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            User = _context.Users.Find(User.FindFirstValue(ClaimTypes.NameIdentifier)!)!,
            Comment = _context.Comments.Find(commentId)!
        };

        _context.Replies.Add(reply);
        await _context.SaveChangesAsync();

        return Ok();
    }
}