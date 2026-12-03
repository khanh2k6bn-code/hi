using Microsoft.AspNetCore.Mvc;
using WebAppVinamilk.Models.ViewModels;
using WebAppVinamilk.Services;

namespace WebAppVinamilk.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        public AccountController(IAuthService authService) => _authService = authService;

        [HttpGet]
        public IActionResult Login()
        {
            var quyen = HttpContext.Session.GetString("Quyen");
            if (!string.IsNullOrEmpty(quyen))
            {
                if (quyen == "Admin") return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                if (quyen == "BanHang") return RedirectToAction("Index", "BanHang", new { area = "User" });
                if (quyen == "Kho") return RedirectToAction("Index", "Kho", new { area = "User" });
            }
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var tk = await _authService.ValidateLoginAsync(model.TenDangNhap.Trim(), model.MatKhau);
            if (tk == null)
            {
                ViewBag.Error = "Sai tên đăng nhập, mật khẩu hoặc tài khoản đã bị khóa.";
                return View(model);
            }

            HttpContext.Session.SetString("TenDangNhap", tk.TenDangNhap);
            HttpContext.Session.SetString("Quyen", tk.Quyen);
            HttpContext.Session.SetString("MaNV", tk.MaNV);
            HttpContext.Session.SetString("HoTen", tk.NhanVien?.HoTen ?? tk.TenDangNhap);

            if (tk.Quyen == "Admin")
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            if (tk.Quyen == "Kho")
                return RedirectToAction("Index", "Kho", new { area = "User" });

            return RedirectToAction("Index", "BanHang", new { area = "User" });
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("TenDangNhap")))
                return RedirectToAction("Login");
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var username = HttpContext.Session.GetString("TenDangNhap");
            if (string.IsNullOrEmpty(username)) return RedirectToAction("Login");
            if (!ModelState.IsValid) return View(model);

            var result = await _authService.ChangePasswordAsync(username, model.MatKhauCu, model.MatKhauMoi);
            if (!result.Success)
            {
                ViewBag.Error = result.Message;
                return View(model);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
