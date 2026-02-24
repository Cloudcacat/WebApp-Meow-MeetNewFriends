using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp_Meow_MeetNewFriends.Models;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly S3Service _s3Service;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        S3Service s3Service)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _s3Service = s3Service;
    }


    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine(error.ErrorMessage);
            }
            return View(model);
        }


        var user = new ApplicationUser
        {
            UserName = model.Username,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Gender = model.Gender,
            BirthDay = model.BirthDay,
            PhoneNumber = model.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, model.Password);
    
        if (result.Succeeded)
        {
            if (model.SelectedInterests != null)
            {
                foreach (var interest in model.SelectedInterests)
                {
                    Console.WriteLine("Selected: " + interest);
                }
            }

            await _signInManager.SignInAsync(user, false);
            return Redirect("/Account/UploadProfileImage");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    public IActionResult UploadProfileImage()
    {
        return View();
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> UploadProfileImage(IFormFile file)
    {
        if (file == null)
            return Content("No file selected");

        var imageUrl = await _s3Service.UploadFileAsync(file, "user-profile");

        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return Unauthorized();

        user.ProfilePicture = imageUrl;
        await _userManager.UpdateAsync(user);

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // 1️⃣ Find user by email
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            ModelState.AddModelError("", "Invalid email or password");
            return View(model);
        }

        // 2️⃣ Sign in using username
        var result = await _signInManager.PasswordSignInAsync(
            user.UserName,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError("", "Invalid email or password");
        return View(model);
    }

}
