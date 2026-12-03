using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Models;

namespace WebAppVinamilk.Areas.User.Controllers
{
    public class KhachHangController : UserBaseController
    {
        private readonly ApplicationDbContext _db;
        public KhachHangController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index(string? keyword)
        {
            var query = _db.KhachHangs.Include(k => k.HoaDons).AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(k => k.HoTen.Contains(kw) || k.DienThoai.Contains(kw) || k.MaKH.Contains(kw));
            }
            ViewBag.Keyword = keyword;
            return View(await query.OrderByDescending(k => k.DiemTichLuy).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KhachHang model)
        {
            if (string.IsNullOrWhiteSpace(model.HoTen) || string.IsNullOrWhiteSpace(model.DienThoai))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ họ tên và số điện thoại.";
                return RedirectToAction(nameof(Index));
            }
            if (await _db.KhachHangs.AnyAsync(k => k.DienThoai == model.DienThoai.Trim()))
            {
                TempData["Error"] = "Số điện thoại này đã được đăng ký thành viên.";
                return RedirectToAction(nameof(Index));
            }

            model.MaKH = $"KH{DateTime.Now:yyMMddHHmmss}";
            model.DienThoai = model.DienThoai.Trim();
            model.DiemTichLuy = 0;

            _db.KhachHangs.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Thêm khách hàng '{model.HoTen}' thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}
