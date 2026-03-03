namespace WebApp_Meow_MeetNewFriends.Data;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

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
            .Include(r => r.User)
            .Where(r => r.CommentId == commentId)
            .ToListAsync();

        var result = new List<object>();

        foreach (var r in replies)
        {
            var formattedContent = await FormatMentions(r.Content);

            result.Add(new
            {
                r.Id,
                Content = formattedContent,
                UserName = r.User.UserName,
                r.User.ProfilePicture
            });
        }

        return Json(result);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(
        int commentId,
        string content,
        string? mentionedUserId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            return Unauthorized();

        var match = Regex.Match(content, @"@([a-zA-Z0-9_]+)");

        if (match.Success)
        {
            content = content.Remove(match.Index, match.Length)
                            .Insert(match.Index, $"@[{mentionedUserId}]");
        }

        var reply = new Reply
        {
            CommentId = commentId,
            Comment = await _context.Comments.FindAsync(commentId),
            Content = content,
            UserId = userId,
            User = await _context.Users.FindAsync(userId)
        };

        _context.Replies.Add(reply);
        await _context.SaveChangesAsync();

        return Ok();
    }

    private async Task<string> FormatMentions(string content)
    {
        var matches = Regex.Matches(content, @"@\[(.*?)\]");

        foreach (Match match in matches)
        {
            var userId = match.Groups[1].Value;

            var user = await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => new { u.UserName })
                .FirstOrDefaultAsync();

            if (user != null)
            {
                content = content.Replace(
                    match.Value,
                    $"<a href=\"/Profile/Index?username={user.UserName}\" class=\"mention-link\">@{user.UserName}</a>"
                );
            }
        }

        return content;
    }
}