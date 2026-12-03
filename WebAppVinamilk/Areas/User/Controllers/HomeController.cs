using Microsoft.AspNetCore.Mvc;

namespace WebAppVinamilk.Areas.User.Controllers
{
    public class HomeController : UserBaseController
    {
        public IActionResult Index()
        {
            var quyen = HttpContext.Session.GetString("Quyen");
            if (quyen == "Kho")
                return RedirectToAction("Index", "Kho", new { area = "User" });

            return RedirectToAction("Index", "BanHang", new { area = "User" });
        }
    }
}
