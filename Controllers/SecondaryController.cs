using Microsoft.AspNetCore.Mvc;

namespace Practice.Controllers
{
    public class SecondaryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
