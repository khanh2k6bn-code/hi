using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Models;

namespace WebAppVinamilk.Areas.Admin.Controllers
{
    public class NhaCungCapController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;
        public NhaCungCapController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            return View(await _db.NhaCungCaps.OrderBy(n => n.MaNCC).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NhaCungCap model)
        {
            if (!ModelState.IsValid || await _db.NhaCungCaps.AnyAsync(n => n.MaNCC == model.MaNCC))
            {
                TempData["Error"] = "Thông tin nhà cung cấp không hợp lệ hoặc mã đã tồn tại.";
                return RedirectToAction(nameof(Index));
            }
            _db.NhaCungCaps.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Thêm nhà cung cấp thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(NhaCungCap model)
        {
            var ncc = await _db.NhaCungCaps.FindAsync(model.MaNCC);
            if (ncc == null) return NotFound();
            ncc.TenNCC = model.TenNCC;
            ncc.DienThoai = model.DienThoai;
            ncc.DiaChi = model.DiaChi;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Cập nhật nhà cung cấp thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}
