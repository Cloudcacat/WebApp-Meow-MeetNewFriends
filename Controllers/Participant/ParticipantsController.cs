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
    
    [HttpPost]
    public IActionResult Approve(int participantId)
    {   
        var p = _context.Participants
            .Include(x => x.Activity)
            .ThenInclude(a => a.Creator)
            .FirstOrDefault(x => x.Id == participantId);

        if (p == null)
            return NotFound();

        var activity = p.Activity;
        // Console.WriteLine(activity.Creator.UserName);
        // Console.WriteLine(p.Activity.Creator.UserName);
        var approvedCount = _context.Participants
            .Count(x => x.ActivityId == activity.Id && x.Status == "Approved");
        
        if (approvedCount < activity.MaxParticipants)
        {
            Console.WriteLine("approvedCount<activity.MaxParticipants so can Approved");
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

            if (approvedCount +1 >= activity.MaxParticipants)
            {
                Console.WriteLine("approvedCount +1 >= MaxParticipants");
                _context.SaveChanges();
                Console.WriteLine("Then Save and close");
                activity.Status = "Closed";
                var pendingList = _context.Participants
                    .Where(x => x.ActivityId == activity.Id && x.Status == "Pending")
                    .ToList();

                foreach (var pending in pendingList)
                {
                    pending.Status = "Rejected";
                }
            }
            _context.SaveChanges();
            Console.WriteLine("Done");
        }
        return RedirectToAction("Index", new { Id = p.ActivityId });
        // var p = _context.Participants
        // .Include(x => x.Activity)
        // .FirstOrDefault(x => x.Id == participantId);
        // if (p != null)
        // {
        //     p.Status = "Approved";

        //     var notification = new Notification
        //     {
        //         Content = "Approved",
        //         ActivityId = p.ActivityId,
        //         Activity = p.Activity,
        //         ApplicationUserId = p.UserId,
        //         StatusRead = false
        //     };

        //     _context.Notifications.Add(notification);
        //     _context.SaveChanges();

        //     return RedirectToAction("Index", new { Id = p.ActivityId });
        // }

        // return NotFound();
    }

    [HttpPost]
    public IActionResult Reject(int participantId)
    {
 
        var p = _context.Participants
        .Include(x => x.Activity)
         .ThenInclude(a => a.Creator)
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

