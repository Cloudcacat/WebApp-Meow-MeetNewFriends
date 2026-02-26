namespace WebApp_Meow_MeetNewFriends.Data;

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
            .Include(a => a.Participants)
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
    [Authorize]
    public async Task<IActionResult> Join(int activityId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var activity = await _context.Activities
            .Include(a => a.Participants)
            .FirstOrDefaultAsync(a => a.Id == activityId);

        if (activity == null) return NotFound();

        // ... (โค้ดเช็คว่าคนเต็มไหม / หมดเวลาหรือยัง / เคยเข้าร่วมหรือยัง) ...

        // ==========================================
        // ตรวจสอบว่า "มีคำถามที่ต้องตอบหรือไม่?"
        // ==========================================
        bool hasQuestions = activity.Question != null && activity.Question.Any();

        if (hasQuestions)
        {
            return RedirectToAction("AnswerQuestion", "Activity", new { id = activityId });
        }
        else
        {
            // ➡️ กรณีไม่มีคำถาม: บันทึกการเข้าร่วมทันที แล้วกลับไปหน้า Detail
            var newParticipant = new Participant
            {
                ActivityId = activityId,
                Activity = activity,
                UserId = currentUserId,
                User = await _context.Users.FindAsync(currentUserId)!,
                JoinedAt = DateTime.UtcNow,
                Status = "Pending"
            };
            _context.Participants.Add(newParticipant);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "เข้าร่วมกิจกรรมสำเร็จ!";
            return RedirectToAction("Detail", new { id = activityId });
        }
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> AnswerQuestion(int id)
    {
        var activity = await _context.Activities
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity == null || activity.Question == null || !activity.Question.Any()) 
            return RedirectToAction("Detail", new { id = id });

        // ส่งข้อมูลไปที่หน้า View ใหม่ (AnswerQuestion.cshtml)
        // หน้า View นี้ก็เอา UI ส่วนบนของ Detail มาแปะ และใส่แท็ก <form> วนลูปคำถามด้านล่าง
        return View(activity); 
    }

    [HttpPost]
    public async Task<IActionResult> CloseSignUp(int ActivityId)
    {
        TempData["Closed"] = true;
        return RedirectToAction("Detail", new { id = ActivityId });
    }
}
