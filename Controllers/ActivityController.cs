using Microsoft.AspNetCore.Mvc;

namespace WebApp_Meow_MeetNewFriends.Data;
using Microsoft.EntityFrameworkCore;
using WebApp_Meow_MeetNewFriends.Models;

public class ActivityController : Controller
{

    // 1. ประกาศตัวแปรสำหรับเก็บ Database Context
    private readonly ApplicationDbContext _context;

    // 2. สร้าง Constructor เพื่อรับค่า context จากระบบ (Dependency Injection)
    public ActivityController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Detail(int? id)
    {
        if (id == null) return NotFound();

        var activity = await _context.Activities
            .Include(a => a.Creator)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (activity == null) return NotFound();

        return View(activity);
    }

    public IActionResult ParticipantView()
    {
        // var model = new ActivityModel
        // {
        //     Id = 1,
        //     Name = "Painting Workshop",
        //     CreatorUsername = "Ink",
        //     ActivityDate = new DateTime(2026, 2, 14),
        //     Place = "Siam", 
        //     MaxParticipant = 2,
        //     CurrentParticipant = 0, 
        //     Description = "Activity’s Detail .....need this need that blah blah",
        //     Picture = "../assets/image/cat-landing.svg",
        //     Category = "Study",
        // };

        // return View(model);
        return View();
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

    // --- หน้า CloseSignUp ---
    [HttpPost]
    public async Task<IActionResult> CloseSignUp(int ActivityId)
    {
        // แก้ไขให้ Redirect กลับไปที่หน้า Detail ของกิจกรรมนั้นๆ
        TempData["Closed"] = true;
        return RedirectToAction("Detail", new { id = ActivityId });
    }
}
