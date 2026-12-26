using Microsoft.AspNetCore.Mvc;

namespace YerindeTeknikServis.Areas.Admin.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Settings()
        {
            return View();
        }
    }
}
