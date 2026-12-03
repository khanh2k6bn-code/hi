using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Models;

namespace WebAppVinamilk.Areas.Admin.Controllers
{
    public class SanPhamController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;
        public SanPhamController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index(string? keyword, string? maLoai)
        {
            var query = _db.SanPhams
                .Include(s => s.LoaiSanPham)
                .Include(s => s.LoHangs)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(s => s.MaSP.Contains(kw) || s.TenSP.Contains(kw));
            }

            if (!string.IsNullOrWhiteSpace(maLoai))
            {
                query = query.Where(s => s.MaLoai == maLoai);
            }

            ViewBag.Keyword = keyword;
            ViewBag.MaLoai = maLoai;
            ViewBag.LoaiSanPhams = new SelectList(await _db.LoaiSanPhams.OrderBy(l => l.TenLoai).ToListAsync(), "MaLoai", "TenLoai", maLoai);

            var list = await query.OrderBy(s => s.MaSP).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.LoaiSanPhams = new SelectList(await _db.LoaiSanPhams.OrderBy(l => l.TenLoai).ToListAsync(), "MaLoai", "TenLoai");
            return View(new SanPham { TrangThai = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SanPham model)
        {
            if (model.GiaBan <= 0)
                ModelState.AddModelError("GiaBan", "Giá bán phải lớn hơn 0.");

            if (await _db.SanPhams.AnyAsync(s => s.MaSP == model.MaSP))
                ModelState.AddModelError("MaSP", "Mã sản phẩm đã tồn tại.");

            if (!ModelState.IsValid)
            {
                ViewBag.LoaiSanPhams = new SelectList(await _db.LoaiSanPhams.OrderBy(l => l.TenLoai).ToListAsync(), "MaLoai", "TenLoai", model.MaLoai);
                return View(model);
            }

            _db.SanPhams.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Thêm sản phẩm '{model.TenSP}' thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var sp = await _db.SanPhams.FindAsync(id);
            if (sp == null) return NotFound();
            ViewBag.LoaiSanPhams = new SelectList(await _db.LoaiSanPhams.OrderBy(l => l.TenLoai).ToListAsync(), "MaLoai", "TenLoai", sp.MaLoai);
            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SanPham model)
        {
            if (model.GiaBan <= 0)
                ModelState.AddModelError("GiaBan", "Giá bán phải lớn hơn 0.");

            if (!ModelState.IsValid)
            {
                ViewBag.LoaiSanPhams = new SelectList(await _db.LoaiSanPhams.OrderBy(l => l.TenLoai).ToListAsync(), "MaLoai", "TenLoai", model.MaLoai);
                return View(model);
            }

            var sp = await _db.SanPhams.FindAsync(model.MaSP);
            if (sp == null) return NotFound();

            sp.TenSP = model.TenSP;
            sp.MaLoai = model.MaLoai;
            sp.DungTich_KL = model.DungTich_KL;
            sp.DonViTinh = model.DonViTinh;
            sp.GiaBan = model.GiaBan;
            sp.TrangThai = model.TrangThai;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Cập nhật sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            var sp = await _db.SanPhams.FindAsync(id);
            if (sp == null) return NotFound();

            sp.TrangThai = !sp.TrangThai;
            await _db.SaveChangesAsync();
            TempData["Success"] = sp.TrangThai ? "Đã mở kinh doanh lại sản phẩm." : "Đã ngừng kinh doanh sản phẩm (xóa mềm).";
            return RedirectToAction(nameof(Index));
        }
    }
}
