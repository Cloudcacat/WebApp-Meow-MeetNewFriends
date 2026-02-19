using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
    private readonly S3Service _s3Service;

    public AccountController(S3Service s3Service)
    {
        _s3Service = s3Service;
    }

    public IActionResult Index()
    {
        return View();
    }
}

