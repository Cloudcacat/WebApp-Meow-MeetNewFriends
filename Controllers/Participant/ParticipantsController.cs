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

    public async Task<IActionResult> Index(int id)
    {
        var activity = await _context.Activities
            .Include(a => a.Creator)
            .Include(a => a.Participants)  
                .ThenInclude(p => p.User)
                    .ThenInclude(u => u.Notifications)
            
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity == null)
            return NotFound();

        return View(activity);
    }

//     public async Task<IActionResult> AutoApprove(int activityId)
// {
//     var activity = await _context.Activities
//         .Include(a => a.Participants)
//         .FirstOrDefaultAsync(a => a.Id == activityId);

//     if (activity == null)
//         return NotFound();

//     if (activity.optionCloseByMax)
//     {
        
//         var approvedCount = activity.Participants
//             .Count(p => p.Status == "Approved");

//         int remainingSlots = activity.MaxParticipants - approvedCount;

//         if (remainingSlots > 0)
//         {
//             var pendingParticipants = activity.Participants
//                 .Where(p => p.Status == "Pending")
//                 .OrderBy(p => p.JoinedAt)
//                 .Take(remainingSlots)
//                 .ToList();

//             foreach (var participant in pendingParticipants)
//             {
//                 participant.Status = "Approved";
//             }

//             await _context.SaveChangesAsync();
//         }
//         if (activity.Participants.Count(p => p.Status == "Approved") >= activity.MaxParticipants)
// {
//         activity.Status = "Closed";
// }
//     }

//     return RedirectToAction("Details", new { id = activityId });
//     }
    
    [HttpPost]
    public IActionResult Approve(int participantId)
    {
        
        var p = _context.Participants
        .Include(x => x.Activity)
        .FirstOrDefault(x => x.Id == participantId);
        if (p != null)
        {
            p.Status = "Approved";

            var notification = new Notification
            {
                Content = "Approved",
                ActivityId = p.ActivityId,
                Activity = p.Activity,
                ApplicationUserId = p.UserId,
                StatusRead = false
            };

            _context.Notifications.Add(notification);
            _context.SaveChanges();

            return RedirectToAction("Index", new { Id = p.ActivityId });
        }

        return NotFound();
        }

    [HttpPost]
    public IActionResult Reject(int participantId)
    {
 
        var p = _context.Participants
        .Include(x => x.Activity)
        .Include(x=>x.Activity.Creator)
        .FirstOrDefault(x => x.Id == participantId);
        
        if (p != null)
        {
            p.Status = "Rejected";

            var notification = new Notification
            {
                Content = "Rejected",
                ActivityId = p.ActivityId,
                Activity = p.Activity,
                ApplicationUserId = p.UserId,
                StatusRead = false
            };

            _context.Notifications.Add(notification);
            _context.SaveChanges();

            return RedirectToAction("Index", new { Id = p.ActivityId });
        }

        return NotFound();
        }
    }

