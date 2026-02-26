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
    public IActionResult Index(int id=3)
        {
            var activity = _context.Activities
                .Include(a => a.Creator)
                .Include(a => a.Participants)
                    .ThenInclude(p => p.User)
                .FirstOrDefault(a => a.Id == id);

                if (activity == null)
                    return NotFound();
            return View(activity);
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
