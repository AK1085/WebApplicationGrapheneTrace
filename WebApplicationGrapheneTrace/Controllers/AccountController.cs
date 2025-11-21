using Microsoft.AspNetCore.Mvc;

namespace WebApplicationGrapheneTrace.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
