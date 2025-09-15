using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareerMate.Controllers
{
    public class ApplicationsPageController : Controller
    {
        [Authorize] // لازم تسجيل دخول
        [HttpGet("/apps")]
        public IActionResult Index() => View();
    }
}
