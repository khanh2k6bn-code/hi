using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Models;

namespace WebAppVinamilk.Areas.Admin.Controllers
{
    public class LoaiSanPhamController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;
        public LoaiSanPhamController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.LoaiSanPhams.Include(l => l.SanPhams).OrderBy(l => l.MaLoai).ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoaiSanPham model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ mã loại và tên loại.";
                return RedirectToAction(nameof(Index));
            }
            if (await _db.LoaiSanPhams.AnyAsync(x => x.MaLoai == model.MaLoai || x.TenLoai == model.TenLoai))
            {
                TempData["Error"] = "Mã loại hoặc Tên loại đã tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            _db.LoaiSanPhams.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Thêm loại sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(LoaiSanPham model)
        {
            var entity = await _db.LoaiSanPhams.FindAsync(model.MaLoai);
            if (entity == null) return NotFound();

            entity.TenLoai = model.TenLoai;
            entity.MoTa = model.MoTa;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Cập nhật loại sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var entity = await _db.LoaiSanPhams.Include(x => x.SanPhams).FirstOrDefaultAsync(x => x.MaLoai == id);
            if (entity == null) return NotFound();
            if (entity.SanPhams.Any())
            {
                TempData["Error"] = "Không thể xóa loại sản phẩm đang chứa sản phẩm sữa.";
                return RedirectToAction(nameof(Index));
            }
            _db.LoaiSanPhams.Remove(entity);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa loại sản phẩm.";
            return RedirectToAction(nameof(Index));
        }
    }
}
