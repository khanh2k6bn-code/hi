using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Services;

namespace WebAppVinamilk.Areas.Admin.Controllers
{
    public class NhapKhoController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;
        private readonly INhapKhoService _nhapKhoService;

        public NhapKhoController(ApplicationDbContext db, INhapKhoService nhapKhoService)
        {
            _db = db;
            _nhapKhoService = nhapKhoService;
        }

        public async Task<IActionResult> Index()
        {
            var phieuNhaps = await _db.PhieuNhaps
                .Include(p => p.NhaCungCap)
                .Include(p => p.NhanVien)
                .OrderByDescending(p => p.NgayNhap)
                .ToListAsync();

            ViewBag.LoHangs = await _db.LoHangs
                .Include(l => l.SanPham)
                .OrderBy(l => l.HanSuDung)
                .ToListAsync();

            return View(phieuNhaps);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.NhaCungCaps = await _db.NhaCungCaps.OrderBy(n => n.TenNCC).ToListAsync();
            ViewBag.SanPhams = await _db.SanPhams.Where(s => s.TrangThai).OrderBy(s => s.TenSP).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string maNCC, List<ChiTietNhapInput> items)
        {
            string maNV = HttpContext.Session.GetString("MaNV") ?? "NV001";
            var result = await _nhapKhoService.TaoPhieuNhapAsync(maNV, maNCC, items);
            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                ViewBag.NhaCungCaps = await _db.NhaCungCaps.OrderBy(n => n.TenNCC).ToListAsync();
                ViewBag.SanPhams = await _db.SanPhams.Where(s => s.TrangThai).OrderBy(s => s.TenSP).ToListAsync();
                return View();
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Details), new { id = result.MaPN });
        }

        public async Task<IActionResult> Details(string id)
        {
            var pn = await _db.PhieuNhaps
                .Include(p => p.NhaCungCap)
                .Include(p => p.NhanVien)
                .Include(p => p.ChiTietPhieuNhaps)
                    .ThenInclude(ct => ct.LoHang!)
                        .ThenInclude(l => l.SanPham)
                .FirstOrDefaultAsync(p => p.MaPN == id);

            if (pn == null) return NotFound();
            return View(pn);
        }
    }
}
