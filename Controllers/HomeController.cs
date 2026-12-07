using Microsoft.AspNetCore.Mvc;
using Practice.Data;
using Practice.Models.Entity;

namespace Practice.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _Context;
        public HomeController(ApplicationDbContext context)
        {
            _Context = context;
        }

        public IActionResult Index()
        {
            return View();
        
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Services()
        {
            return View();
        }
        public IActionResult Table()
        {
            var result = _Context.Users.ToList();
            return View(result);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(User users)
        {
            var result = _Context.Users.Add(users);
            _Context.SaveChanges();

            return RedirectToAction("Table");
        }


    }
}
