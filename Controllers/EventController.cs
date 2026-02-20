using Microsoft.AspNetCore.Mvc;

public class EventController : Controller
{
    public IActionResult Detail()
    {
        bool isClosed = TempData["Closed"] as bool? == true;
        var model = new EventModel
        {
            Id = 1,
            Name = "Painting Workshop",
            CreatorUsername = "Ink",
            ClosedDate = isClosed ? DateTime.Now : new DateTime(2026, 2, 21),
            EventDate = new DateTime(2026, 2, 14),
            Place = "Siam", 
            MaxParticipant = 2,
            CurrentParticipant = 0, 
            Description = "Activity’s Detail .....need this need that blah blah",
            Picture = "../assets/image/cat-landing.svg",
            Category = "Study",
        };

        return View(model);
    }


    public IActionResult ParticipantView()
    {
        var model = new EventModel
        {
            Id = 1,
            Name = "Painting Workshop",
            CreatorUsername = "Ink",
            EventDate = new DateTime(2026, 2, 14),
            Place = "Siam", 
            MaxParticipant = 2,
            CurrentParticipant = 0, 
            Description = "Activity’s Detail .....need this need that blah blah",
            Picture = "../assets/image/cat-landing.svg",
            Category = "Study",
        };

        return View(model);
    }

    public IActionResult AnswerQuestion()
    {
        var model = new EventModel
        {
            Id = 1,
            Name = "Painting Workshop",
            CreatorUsername = "Ink",
            EventDate = new DateTime(2026, 2, 14),
            Place = "Siam", 
            MaxParticipant = 2,
            CurrentParticipant = 0, 
            Description = "Activity’s Detail .....need this need that blah blah",
            Picture = "../assets/image/cat-landing.svg",
            Category = "Study",
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult CloseSignUp(int eventId)
    {
        // 🔥 ตอนนี้ยังไม่ต้องทำอะไร
        // แค่อย่าให้ error ก่อน

        // กลับไปหน้า Detail
        TempData["Closed"] = true;
        return RedirectToAction("Detail", "Event");
    }
}
