using Microsoft.AspNetCore.Mvc;

namespace PharmacyManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        // GET: /Admin/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Admin/Login
        [HttpPost]
        public IActionResult Login(string password)
        {
            // Simple hardcoded admin password (change 'admin123' to whatever you prefer)
            if (password == "admin123")
            {
                HttpContext.Session.SetString("IsAdminLoggedIn", "true");
                return RedirectToAction("Index", "Products");
            }

            ModelState.AddModelError("", "Incorrect admin password!");
            return View();
        }

        // Logout action
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdminLoggedIn");
            return RedirectToAction("Index", "Home");
        }
    }
}