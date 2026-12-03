using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Models;

namespace WebAppVinamilk.Areas.Admin.Controllers
{
    public class NhanVienController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;
        public NhanVienController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.NhanViens.Include(n => n.TaiKhoan).OrderBy(n => n.MaNV).ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NhanVien model)
        {
            if (!ModelState.IsValid || await _db.NhanViens.AnyAsync(n => n.MaNV == model.MaNV))
            {
                TempData["Error"] = "Thông tin nhân viên không hợp lệ hoặc Mã NV đã tồn tại.";
                return RedirectToAction(nameof(Index));
            }
            model.TrangThai = true;
            _db.NhanViens.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Thêm nhân viên thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            var nv = await _db.NhanViens.Include(n => n.TaiKhoan).FirstOrDefaultAsync(n => n.MaNV == id);
            if (nv == null) return NotFound();
            nv.TrangThai = !nv.TrangThai;
            if (!nv.TrangThai && nv.TaiKhoan != null)
            {
                nv.TaiKhoan.TrangThai = false; // Khoa luon tai khoan khi NV nghi viec
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = nv.TrangThai ? "Đã kích hoạt lại nhân viên." : "Đã cập nhật nghỉ việc và khóa tài khoản liên kết.";
            return RedirectToAction(nameof(Index));
        }
    }
}
