using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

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

    // Register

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
            PhoneNumber = model.PhoneNumber,
            Interests = model.SelectedInterests?.ToList()
        };

        if (model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
            return View(model);
        }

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
        {
            if (error.Code.Contains("UserName") || error.Code == "DuplicateUserName")
                ModelState.AddModelError("Username", error.Description);
            else if (error.Code.Contains("Email") || error.Code == "DuplicateEmail")
                ModelState.AddModelError("Email", error.Description);
            else
                ModelState.AddModelError("", error.Description);
        }

        return View(model);
    }

    // log out
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // upload img

    [Authorize]
    public IActionResult UploadProfileImage()
    {
        return View();
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> UploadProfileImage(IFormFile file)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return RedirectToAction("Index", "Home");

        if (file == null)
            return RedirectToAction("Index", "Profile");

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var allowedContentTypes = new[] { "image/jpeg", "image/png" };

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension) || !allowedContentTypes.Contains(file.ContentType))
        {
            ModelState.AddModelError("file", "Only JPG and PNG files are allowed.");
            return View("UploadProfileImage");
        }

        var imageUrl = await _s3Service.UploadFileAsync(file, "user-profile");

        user.ProfilePicture = imageUrl;
        await _userManager.UpdateAsync(user);

        return RedirectToAction("Index", "Home");
    }

    // login
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        //find user by email first, then sign in using username
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            ModelState.AddModelError("Email", "Invalid email or password");
            ModelState.AddModelError("Password", "Invalid email or password");
            return View(model);
        }

        // Sign in using username
        var result = await _signInManager.PasswordSignInAsync(
            user.UserName!,
            model.Password!,
            model.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }
        else
            Console.WriteLine("Failed");

        ModelState.AddModelError("Email", "Invalid email or password");
        ModelState.AddModelError("Password", "Invalid email or password");
        return View(model);
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ExternalLogin(string provider, string? returnUrl = null)
    {
        var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
        var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        return Challenge(properties, provider);
    }

    [AllowAnonymous]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
    {
        if (remoteError != null)
        {
            return RedirectToAction(nameof(Login));
        }

        var info = await _signInManager.GetExternalLoginInfoAsync();
        if (info == null)
        {
            return RedirectToAction(nameof(Login));
        }

        //sign in external login
        var signInResult = await _signInManager.ExternalLoginSignInAsync(
            info.LoginProvider,
            info.ProviderKey,
            isPersistent: false);

        if (signInResult.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }

        // ไม่มี account → เอา email จาก Google
        // var email = info.Principal.FindFirstValue(System.Security.Claims.ClaimTypes.Email);
        // var name = info.Principal.FindFirstValue(System.Security.Claims.ClaimTypes.Name);
        var email = info.Principal.FindFirstValue(ClaimTypes.Email);
        var name = info.Principal.FindFirstValue(ClaimTypes.Name);
        var givenName = info.Principal.FindFirstValue(ClaimTypes.GivenName);

        if (email == null)
            return RedirectToAction(nameof(Login));

        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
        {
            var rawName = givenName ?? name ?? email.Split('@')[0];
            var username = new string(rawName.Where(c => char.IsLetterOrDigit(c)).ToArray());
            username = username.Substring(0, Math.Min(20, username.Length));

            if (await _userManager.FindByNameAsync(username) != null)
                username = username.Substring(0, Math.Min(15, username.Length)) + new Random().Next(1000, 9999);

            user = new ApplicationUser
            {
                UserName = username,
                Email = email
            };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
                return RedirectToAction(nameof(Login));
        }

        // ผูก Google เข้ากับ account
        await _userManager.AddLoginAsync(user, info);

        await _signInManager.SignInAsync(user, isPersistent: false);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ForgotPassword(string Email)
    {
        if (string.IsNullOrEmpty(Email))
        {
            ModelState.AddModelError("", "Please enter your email.");
            return View();
        }

        var user = await _userManager.FindByEmailAsync(Email);

        if (user == null)
        {
            ModelState.AddModelError("", "Email not found");
            return View();
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        return RedirectToAction("ResetPassword", new { email = Email, token = token });
    }

    [HttpGet]
    public IActionResult ResetPassword(string email, string token)
    {
        var model = new ResetPasswordViewModel
        {
            Email = email,
            Token = token
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            if (ModelState["ConfirmPassword"]?.Errors.Count > 0)
                ModelState.AddModelError("NewPassword", "Passwords do not match.");
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError("", "Invalid request.");
            return View(model);
        }

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        return RedirectToAction("Login");
    }

}
