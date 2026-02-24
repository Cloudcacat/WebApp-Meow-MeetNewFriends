using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using WebApp_Meow_MeetNewFriends.Data;
using WebApp_Meow_MeetNewFriends.Models;
using WebApp_Meow_MeetNewFriends.Models.ViewModels;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization; // ➕ เติมมาเพื่อจัดการสิทธิ์
using Microsoft.AspNetCore.Identity;      // ➕ เติมมาเพื่อจัดการระบบ User

namespace WebApp_Meow_MeetNewFriends.Controllers
{
    [Authorize] // บังคับว่าต้อง Login ก่อนถึงจะเข้ามาสร้างกิจกรรมได้
    public class ActivityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly S3Service _s3Service;
        private readonly UserManager<ApplicationUser> _userManager; // ➕ เพิ่มเครื่องมือดึง User

        public ActivityController(
            ApplicationDbContext context, 
            IWebHostEnvironment webHostEnvironment,
            S3Service s3Service,
            UserManager<ApplicationUser> userManager) // ➕ รับเครื่องมือเข้ามาตอนเริ่ม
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
                // 🚀 1. ดึงข้อมูลคนที่กำลัง Login อยู่ ณ ตอนนี้
                var user = await _userManager.GetUserAsync(User);
                if (user == null) 
                {
                    return Unauthorized(); // ถ้าไม่ได้ Login ให้เตะออก
                }

                var newActivity = new Activity
                {
                    Name = model.Name,
                    Category = model.Category,
                    ActivityDate = model.ActivityDate,
                    MaxParticipants = model.MaxParticipants,
                    Place = model.Place,
                    CloseDate = model.CloseDate,
                    Description = model.Description,
                    
                    Question = string.IsNullOrEmpty(model.QuestionText) ? null : new List<string> { model.QuestionText },
                    
                    // 🚀 2. เปลี่ยนรหัส "1" เป็น ID ของคนที่ Login จริงๆ 
                    CreatorId = user.Id, 
                    Creator = user 
                };

                _context.Activities.Add(newActivity);
                await _context.SaveChangesAsync(); // ตรงนี้จะไม่มี Error หน้าแดงโวยวายแล้ว!

                // พอเซฟเสร็จ ให้เด้งไปหน้าอัปโหลดรูป พร้อมแอบส่ง "ID ของกิจกรรม" แนบไปด้วย
                return RedirectToAction("UploadPicture", new { id = newActivity.Id });
            }
            return View(model); // ถ้ากรอกผิด ให้เด้งกลับหน้าเดิม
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