using Microsoft.AspNetCore.Mvc;

namespace WebAppVinamilk.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var quyen = HttpContext.Session.GetString("Quyen");
            if (quyen == "Admin")
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            if (quyen == "BanHang")
                return RedirectToAction("Index", "BanHang", new { area = "User" });
            if (quyen == "Kho")
                return RedirectToAction("Index", "Kho", new { area = "User" });

            return RedirectToAction("Login", "Account");
        }

        public IActionResult Error() => View();
    }
}
