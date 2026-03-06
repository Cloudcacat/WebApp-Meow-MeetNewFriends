using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using WebApp_Meow_MeetNewFriends.Data;
using WebApp_Meow_MeetNewFriends.Models;
using WebApp_Meow_MeetNewFriends.Models.ViewModels;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Identity;

namespace WebApp_Meow_MeetNewFriends.Controllers
{
    [Authorize] 
    public class ActivityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly S3Service _s3Service;
        private readonly UserManager<ApplicationUser> _userManager; 

        public ActivityController(
            ApplicationDbContext context, 
            IWebHostEnvironment webHostEnvironment,
            S3Service s3Service,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _s3Service = s3Service;
            _userManager = userManager;
        }

        // ==========================================
        // ส่วนของ Create 
        // ==========================================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateActivityViewModel model)
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("📥 หน้าเว็บส่งข้อมูลมาให้ Create แล้ว!");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                Console.WriteLine("❌ เซฟไม่ได้! เพราะติด Error หลังบ้านตรงนี้: " + string.Join(", ", errors));
                return View(model);
            }

            var correctActivityDate = model.ActivityDate;
            if (correctActivityDate.Year < 2000) correctActivityDate = correctActivityDate.AddYears(543);
            else if (correctActivityDate.Year > 2500) correctActivityDate = correctActivityDate.AddYears(-543);

            var correctCloseDate = model.CloseDate;
            if (correctCloseDate.Year < 2000) correctCloseDate = correctCloseDate.AddYears(543);
            else if (correctCloseDate.Year > 2500) correctCloseDate = correctCloseDate.AddYears(-543);
            
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized(); 

            var newActivity = new Activity
            {
                Name = model.Name,
                Category = model.Category,
                ActivityDate = correctActivityDate,
                MaxParticipants = model.MaxParticipants,
                Place = model.Place,
                MinAge = model.MinAge,
                optionCloseByMax = model.optionCloseByMax,
                CloseDate = correctCloseDate,
                Description = model.Description,
                Status = "Open",
                
                Question = (model.QuestionTexts != null && model.QuestionTexts.Any()) 
                           ? model.QuestionTexts.Where(q => !string.IsNullOrWhiteSpace(q)).ToList() 
                           : null,
                CreatorId = user.Id, 
                Creator = user 
            };

            _context.Activities.Add(newActivity);
            await _context.SaveChangesAsync(); 

            return RedirectToAction("UploadPicture", new { id = newActivity.Id });
        }

        // ==========================================
        // ส่วนของ Edit 
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var activity = await _context.Activities.FindAsync(id);
            if (activity == null) return NotFound();

           
            var user = await _userManager.GetUserAsync(User);
            if (user == null || activity.CreatorId != user.Id)
            {
                return Redirect("/Feed"); 
            }

            var model = new EditActivityViewModel
            {
                Id = activity.Id,
                Name = activity.Name,
                Category = activity.Category,
                ActivityDate = activity.ActivityDate,
                MaxParticipants = activity.MaxParticipants,
                Place = activity.Place,
                MinAge = activity.MinAge,
                optionCloseByMax = activity.optionCloseByMax,
                CloseDate = activity.CloseDate,
                Description = activity.Description ?? "", 
                QuestionTexts = activity.Question != null ? activity.Question.ToList() : new List<string>()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditActivityViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); 
            }

            var activity = await _context.Activities.FindAsync(model.Id);
            if (activity == null) return NotFound();

        
            var user = await _userManager.GetUserAsync(User);
            if (user == null || activity.CreatorId != user.Id)
            {
                 return Redirect("/Feed"); 
            }

            var correctActivityDate = model.ActivityDate;
            if (correctActivityDate.Year < 2000) correctActivityDate = correctActivityDate.AddYears(543);
            else if (correctActivityDate.Year > 2500) correctActivityDate = correctActivityDate.AddYears(-543);

            var correctCloseDate = model.CloseDate;
            if (correctCloseDate.Year < 2000) correctCloseDate = correctCloseDate.AddYears(543);
            else if (correctCloseDate.Year > 2500) correctCloseDate = correctCloseDate.AddYears(-543);

            activity.Name = model.Name;
            activity.Category = model.Category;
            activity.ActivityDate = correctActivityDate;
            activity.MaxParticipants = model.MaxParticipants;
            activity.Place = model.Place;
            activity.MinAge = model.MinAge;
            activity.optionCloseByMax = model.optionCloseByMax;
            activity.CloseDate = correctCloseDate;
            activity.Description = model.Description;
            
            activity.Question = (model.QuestionTexts != null && model.QuestionTexts.Any()) 
                               ? model.QuestionTexts.Where(q => !string.IsNullOrWhiteSpace(q)).ToList() 
                               : null;

            await _context.SaveChangesAsync(); 

            return RedirectToAction("Detail","Activity", new { id = model.Id });
        }

        // ==========================================
        //  ส่วนของ UploadPicture
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> UploadPicture(int id)
        {
            var activity = await _context.Activities.FindAsync(id);
            if (activity == null) return NotFound();

            
            var user = await _userManager.GetUserAsync(User);
            if (user == null || activity.CreatorId != user.Id)
            {
                return Redirect("/Feed"); 
            }

            ViewBag.ActivityId = id;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadPicture(int id, IFormFile CoverImage)
        {
            var activity = await _context.Activities.FindAsync(id);
            if (activity == null) return NotFound();

          
            var user = await _userManager.GetUserAsync(User);
            if (user == null || activity.CreatorId != user.Id)
            {
                return Redirect("/Feed"); 
            }

            if (CoverImage != null)
            {
                var imageUrl = await _s3Service.UploadFileAsync(CoverImage, "activity-images");
                activity.CoverImageUrl = imageUrl;
                await _context.SaveChangesAsync();
            }
    
            return RedirectToAction("Detail","Activity", new { id = id });
        }
    }
}