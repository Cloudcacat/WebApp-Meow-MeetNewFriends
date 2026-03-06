namespace WebApp_Meow_MeetNewFriends.Data;

using WebApp_Meow_MeetNewFriends.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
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
            .Include(a=> a.Participants)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity == null) return NotFound();

        var commentsQuery = _context.Comments
            .Where(c => c.ActivityId == id)
            .OrderByDescending(c => c.CreatedAt)
            .Include(c => c.User);

        var topComments = await commentsQuery
            .Take(2)
            .Select(c => new CommentViewModel
            {
                Id = c.Id,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UserName = c.User.UserName!,
                UserId = c.UserId,
                ProfilePicture = c.User.ProfilePicture,
                ReplyCount = c.Replies.Count()
            })
            .ToListAsync();

        var totalCommentCount = await commentsQuery.CountAsync();

        ApplicationUser? currentUser = null;
        Participant? currentParticipation = null;

        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            currentUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            currentParticipation = await _context.Participants
                .FirstOrDefaultAsync(p =>
                    p.ActivityId == id &&
                    p.UserId == userId);
        }

        var vm = new ActivityDetailViewModel
        {
            Activity = activity,
            CurrentUserParticipation = currentParticipation,
            TopComments = topComments,
            ExtraCommentCount = totalCommentCount - topComments.Count,
            CurrentUserName = currentUser?.UserName,
            CurrentUserId = currentUser?.Id,
            CurrentUserProfilePicture = currentUser?.ProfilePicture
        };

        return View(vm);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Join(int activityId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var currentUserName = User.Identity?.Name;
        var activity = await _context.Activities
            .Include(a => a.Participants)
            .Include(a => a.Creator)
            .FirstOrDefaultAsync(a => a.Id == activityId);
        if (activity == null) return NotFound();

        bool hasQuestions = activity.Question != null && activity.Question.Any();

        if (hasQuestions)
        {
            return RedirectToAction("AnswerQuestion", "Activity", new { id = activityId });
        }
        else if (!hasQuestions && !activity.optionCloseByMax)
        {
            var newParticipant = new Participant
            {
                ActivityId = activityId,
                Activity = activity,
                UserId = currentUserId,
                JoinedAt = DateTime.UtcNow,
                Status = "Pending"
            };


            _context.Participants.Add(newParticipant);

            var notification = new Notification
            {
                Content = $"{currentUserName} join '{activity.Name}'",
                ActivityId = activityId,
                Activity = activity,
                ApplicationUserId = activity.CreatorId,
                StatusRead = false,
                Timestamp = DateTime.UtcNow
            };
            _context.Notifications.Add(notification);

            await _context.SaveChangesAsync();

            return RedirectToAction("Detail", new { id = activityId });
        }
        else if (activity.optionCloseByMax && activity.Participants.Count < activity.MaxParticipants)
        {
            var newParticipant = new Participant
            {
                ActivityId = activityId,
                Activity = activity,
                UserId = currentUserId,
                JoinedAt = DateTime.UtcNow,
                Status = "Approved"
            };

            _context.Participants.Add(newParticipant);
            await _context.SaveChangesAsync();

            if (await _context.Participants.CountAsync(p => p.ActivityId == activityId) >= activity.MaxParticipants)
            {
                activity.Status = "Closed";

                var notification = new Notification
                {
                    Content = $"'{activity.Name}' is full now",
                    ActivityId = activityId,
                    Activity = activity,
                    ApplicationUserId = activity.CreatorId,
                    StatusRead = false,
                    Timestamp = DateTime.UtcNow
                };
                _context.Notifications.Add(notification);

                await _context.SaveChangesAsync();
            }

            var notificationCreator = new Notification
            {
                Content = $"{currentUserName} joined '{activity.Name}'",
                ActivityId = activityId,
                Activity = activity,
                ApplicationUserId = activity.CreatorId,
                StatusRead = false,
                Timestamp = DateTime.UtcNow
            };

            var notificationParticipant = new Notification
            {
                Content = "Approved",
                ActivityId = activityId,
                Activity = activity,
                ApplicationUserId = currentUserId,
                StatusRead = false,
                Timestamp = DateTime.UtcNow
            };
            _context.Notifications.Add(notificationCreator);
            _context.Notifications.Add(notificationParticipant);

            await _context.SaveChangesAsync();

            return RedirectToAction("Detail", new { id = activityId });
        }
        else
        {
            return RedirectToAction("Detail", new { id = activityId });
        }
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Leave(int activityId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var currentUserName = User.Identity?.Name;

        var activity = await _context.Activities
            .FirstOrDefaultAsync(m => m.Id == activityId);

        var participant = await _context.Participants
            .FirstOrDefaultAsync(p => p.ActivityId == activityId && p.UserId == currentUserId);

        _context.Participants.Remove(participant);

        var notification = new Notification
        {
            Content = $"{currentUserName} left '{activity.Name}'",
            ActivityId = activityId,
            Activity = activity,
            ApplicationUserId = activity.CreatorId,
            StatusRead = false,
            Timestamp = DateTime.UtcNow
        };
        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();

        return RedirectToAction("Detail", new { id = activityId });
    }
    
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> AnswerQuestion(int id)
    {

        var activity = await _context.Activities
            .Include(a => a.Creator)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (activity == null || activity.Question == null || !activity.Question.Any()) 
            return RedirectToAction("Detail", new { id = id });

        var vm = new ActivityDetailViewModel
        {
            Activity = activity,
        };
        return View(vm);
        
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitAnswer(int activityId, List<string> answers)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var currentUserName = User.Identity?.Name;

        var activity = await _context.Activities.FindAsync(activityId);
        if (activity == null) return NotFound();

        var newParticipant = new Participant
        {
            ActivityId = activityId,
            Activity = activity,
            UserId = currentUserId,
            Answers = answers,
            JoinedAt = DateTime.UtcNow,
            Status = "Pending"
        };
        _context.Participants.Add(newParticipant);

        var notification = new Notification
        {
            Content = $"{currentUserName} submit answers for '{activity.Name}'",
            ActivityId = activityId,
            Activity = activity,
            ApplicationUserId = activity.CreatorId,
            StatusRead = false,
            Timestamp = DateTime.UtcNow
        };
        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();
        return RedirectToAction("Detail", new { id = activityId });
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CloseSignUp(int ActivityId)
    {
        var activity = await _context.Activities.FindAsync(ActivityId);

        if (activity == null)
        {
            return NotFound();
        }

        activity.Status = "Closed";
        await _context.SaveChangesAsync();

        return RedirectToAction("Detail", new { id = ActivityId });
    }
}
