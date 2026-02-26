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

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateActivityViewModel model)
        {
            if (ModelState.IsValid)
            {
               var correctActivityDate = model.ActivityDate;
                if (correctActivityDate.Year < 2000) correctActivityDate = correctActivityDate.AddYears(543);
                else if (correctActivityDate.Year > 2500) correctActivityDate = correctActivityDate.AddYears(-543);

                
                var correctCloseDate = model.CloseDate;
                if (correctCloseDate.Year < 2000) correctCloseDate = correctCloseDate.AddYears(543);
                else if (correctCloseDate.Year > 2500) correctCloseDate = correctCloseDate.AddYears(-543);
                var user = await _userManager.GetUserAsync(User);
                if (user == null) 
                {
                    return Unauthorized(); 
                }

                var newActivity = new Activity
               {
                    Name = model.Name,
                    Category = model.Category,
                    

                    ActivityDate = correctActivityDate,
                    MaxParticipants = model.MaxParticipants,
                    Place = model.Place,
                    
                    optionCloseByMax = model.optionCloseByMax,
                    CloseDate = correctCloseDate,
                    Description = model.Description,
                    
                  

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
            return View(model); 
        }

        [HttpGet]
        public IActionResult UploadPicture(int id)
        {
            ViewBag.ActivityId = id;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadPicture(int id, IFormFile CoverImage)
        {
            if (CoverImage != null)
            {
                var imageUrl = await _s3Service.UploadFileAsync(CoverImage, "activity-images");

                var activity = await _context.Activities.FindAsync(id);
                if (activity != null)
                {
                    activity.CoverImageUrl = imageUrl;
                    await _context.SaveChangesAsync();
                }
            }
    
            return RedirectToAction("Index", "Home");
        }
    }
}