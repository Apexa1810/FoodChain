using Microsoft.AspNetCore.Mvc;

namespace FoodChain.Controllers
{
    public class NGOController : Controller
    {
        // GET: Register Page
        public IActionResult Register()
        {
            return View();
        }

        // POST: After clicking Register button
        [HttpPost]
        public IActionResult Register(string ngoName, string email)
        {
            // Later you will save into database

            // Redirect to Dashboard
            return RedirectToAction("Dashboard");
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Dashboard()
        {
            return View();
        }
    }
}