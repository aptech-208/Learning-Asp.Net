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

        //Show List
        public IActionResult Table()
        {
            var result = _Context.Users.ToList();
            return View(result);
        }

        //Create Data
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

        //Get Id
        public IActionResult Details()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var result = _Context.Users.Find(id);
            return View (result);
        }

        //Update
        [HttpGet]
      public IActionResult Edit(int id)
        {
            var result = _Context.Users.Find(id);
            return View(result);
        }
        [HttpPost]
        public IActionResult Edit (int id, User users)
        {
            var result = _Context.Users.Find(id);
            if(result == null)
            {
                return NotFound();
            }
            result.Name = users.Name;
            result.Email = users.Email;
            _Context.Users.Update(result);
            _Context.SaveChanges();
            return RedirectToAction("Table");
        }

        //Delete
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = _Context.Users.Find(id);
            
            return View(result);
        }
        [HttpPost]
        public IActionResult Delete(int id,User user)
        {
            var result = _Context.Users.Find(id);
            _Context.Users.Remove(result);
            _Context.SaveChanges();

            return RedirectToAction("Table");
        }

    }
}
