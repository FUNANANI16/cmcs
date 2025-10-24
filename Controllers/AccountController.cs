using Microsoft.AspNetCore.Mvc;

namespace cmcs.Controllers
{
    public class AccountController : Controller
    {
        // Login page
        public IActionResult Login()
        {
            return View();
        }

        // Register page
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string email, string password, string role)
        {
            // Prototype only - no real authentication yet
            if (role == "Lecturer")
                return RedirectToAction("Index", "Lecturer");
            else if (role == "Coordinator")
                return RedirectToAction("Index", "Coordinator");
            else if (role == "Manager")
                return RedirectToAction("Index", "Manager");

            // fallback
            return View();
        }
        public IActionResult Logout()
        {
            
            return RedirectToAction("Login", "Account");
        }


    }
}
