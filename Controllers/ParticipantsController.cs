using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;
using WebApp_Meow_MeetNewFriends.Data;
using Microsoft.EntityFrameworkCore;


public class ParticipantsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ParticipantsController(ApplicationDbContext context)
        {
            _context = context;
        }
    // ตรงนี้ใช้mock act id1ทดสอบ ถ้าใช้จริงต้องเอาออกดั้วะ
    public async Task<IActionResult> Index(int id=5)
    {
        var activity = await _context.Activities
            .Include(a => a.Creator)
            .Include(a => a.Participants)  
                .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity == null)
            return NotFound();

        return View(activity);
    }

    public async Task<IActionResult> AutoApprove(int activityId)
{
    var activity = await _context.Activities
        .Include(a => a.Participants)
        .FirstOrDefaultAsync(a => a.Id == activityId);

    if (activity == null)
        return NotFound();

    if (activity.optionCloseByMax)
    {
        // นับคนที่ approve แล้ว
        var approvedCount = activity.Participants
            .Count(p => p.Status == "Approved");

        int remainingSlots = activity.MaxParticipants - approvedCount;

        if (remainingSlots > 0)
        {
            var pendingParticipants = activity.Participants
                .Where(p => p.Status == "Pending")
                .OrderBy(p => p.JoinedAt)
                .Take(remainingSlots)
                .ToList();

            foreach (var participant in pendingParticipants)
            {
                participant.Status = "Approved";
            }

            await _context.SaveChangesAsync();
        }
        if (activity.Participants.Count(p => p.Status == "Approved") >= activity.MaxParticipants)
{
        activity.Status = "Closed";
}
    }

    return RedirectToAction("Details", new { id = activityId });
    }
    
    [HttpPost]
    public IActionResult Approve(int participantId)
    {
        var p = _context.Participants.FirstOrDefault(x => x.Id == participantId);
        if (p != null)
        {   
            p.Status = "Approved";
            _context.SaveChanges();
        }
        return RedirectToAction("Index", new { activityId = p.ActivityId });
    }

    [HttpPost]
    public IActionResult Reject(int participantId)
    {
        var p = _context.Participants.FirstOrDefault(x => x.Id == participantId);
        if (p != null)
        {
            p.Status = "Rejected";
            _context.SaveChanges();
        }
        return RedirectToAction("Index", new { activityId = p.ActivityId });
    }
}
