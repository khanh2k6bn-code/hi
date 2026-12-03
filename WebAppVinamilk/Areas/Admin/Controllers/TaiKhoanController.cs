using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Models;
using WebAppVinamilk.Models.ViewModels;
using WebAppVinamilk.Services;

namespace WebAppVinamilk.Areas.Admin.Controllers
{
    public class TaiKhoanController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;
        private readonly IAuthService _authService;

        public TaiKhoanController(ApplicationDbContext db, IAuthService authService)
        {
            _db = db;
            _authService = authService;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _db.TaiKhoans.Include(t => t.NhanVien).OrderBy(t => t.TenDangNhap).ToListAsync();
            var nvChuaCoTK = await _db.NhanViens
                .Where(n => n.TrangThai && !_db.TaiKhoans.Any(t => t.MaNV == n.MaNV))
                .ToListAsync();
            ViewBag.NhanVienChuaCoTK = nvChuaCoTK;
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTaiKhoanViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Vui lòng điền đầy đủ thông tin tài khoản (mật khẩu tối thiểu 6 ký tự).";
                return RedirectToAction(nameof(Index));
            }
            if (await _db.TaiKhoans.AnyAsync(t => t.TenDangNhap == model.TenDangNhap || t.MaNV == model.MaNV))
            {
                TempData["Error"] = "Tên đăng nhập đã tồn tại hoặc nhân viên này đã có tài khoản.";
                return RedirectToAction(nameof(Index));
            }

            _db.TaiKhoans.Add(new TaiKhoan
            {
                TenDangNhap = model.TenDangNhap.Trim(),
                MatKhauHash = _authService.HashPassword(model.MatKhau),
                Quyen = model.Quyen,
                MaNV = model.MaNV,
                TrangThai = true
            });
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã cấp tài khoản '{model.TenDangNhap}' thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string tenDangNhap)
        {
            var tk = await _db.TaiKhoans.FindAsync(tenDangNhap);
            if (tk == null) return NotFound();
            tk.MatKhauHash = _authService.HashPassword("123456");
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã đặt lại mật khẩu của '{tenDangNhap}' về mặc định (123456).";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(string tenDangNhap)
        {
            var currentUser = HttpContext.Session.GetString("TenDangNhap");
            if (tenDangNhap == currentUser)
            {
                TempData["Error"] = "Không thể tự khóa tài khoản đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            var tk = await _db.TaiKhoans.FindAsync(tenDangNhap);
            if (tk == null) return NotFound();
            tk.TrangThai = !tk.TrangThai;
            await _db.SaveChangesAsync();
            TempData["Success"] = tk.TrangThai ? $"Đã mở khóa tài khoản '{tenDangNhap}'." : $"Đã khóa tài khoản '{tenDangNhap}'.";
            return RedirectToAction(nameof(Index));
        }
    }
}
