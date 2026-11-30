using Microsoft.AspNetCore.Mvc;

namespace Practice.Controllers
{
    public class SecondaryController : Controller
    {
        public IActionResult Index()
        {
            //TempData["h2Page"] = "Working With Temp Data, Used for one time use & Doesnt need to be in the same Method | Apis & Key Value";

            return View();
        }

        public IActionResult Details ()
        {
            //ViewBag & ViewData can crosswork together, ViewBags Property Based and will work with personal sole Data While ViewData works with Apis and key values
            ViewBag.headPage = "Welcome to Secondary Controller ViewBag Prototype";
            ViewData["bodyPage"] = "This is my second controller Details ViewData page";
            TempData["h2Page"]= "Working With Temp Data, Used for one time use & Doesnt need to be in the same Method | Apis & Key Value";
            return View();
        }
    }
}
