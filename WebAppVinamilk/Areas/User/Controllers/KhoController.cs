using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Services;

namespace WebAppVinamilk.Areas.User.Controllers
{
    public class KhoController : UserBaseController
    {
        private readonly ApplicationDbContext _db;
        private readonly INhapKhoService _nhapKhoService;
        private readonly IThongKeService _thongKeService;

        public KhoController(ApplicationDbContext db, INhapKhoService nhapKhoService, IThongKeService thongKeService)
        {
            _db = db;
            _nhapKhoService = nhapKhoService;
            _thongKeService = thongKeService;
        }

        private bool CoQuyenKho()
        {
            var q = HttpContext.Session.GetString("Quyen");
            return q == "Kho" || q == "Admin";
        }

        public async Task<IActionResult> Index()
        {
            if (!CoQuyenKho())
            {
                TempData["Error"] = "Tài khoản Bán hàng không có quyền truy cập phân hệ Kho.";
                return RedirectToAction("Index", "BanHang", new { area = "User" });
            }

            ViewBag.CanhBaoCanHan = await _thongKeService.LayDanhSachCanHanAsync(30);
            var loHangs = await _db.LoHangs
                .Include(l => l.SanPham)
                .OrderBy(l => l.HanSuDung)
                .ToListAsync();
            return View(loHangs);
        }

        [HttpGet]
        public async Task<IActionResult> NhapHang()
        {
            if (!CoQuyenKho()) return RedirectToAction("Index", "BanHang", new { area = "User" });

            ViewBag.NhaCungCaps = await _db.NhaCungCaps.OrderBy(n => n.TenNCC).ToListAsync();
            ViewBag.SanPhams = await _db.SanPhams.Where(s => s.TrangThai).OrderBy(s => s.TenSP).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NhapHang(string maNCC, List<ChiTietNhapInput> items)
        {
            if (!CoQuyenKho()) return RedirectToAction("Index", "BanHang", new { area = "User" });

            string maNV = HttpContext.Session.GetString("MaNV") ?? "NV003";
            var res = await _nhapKhoService.TaoPhieuNhapAsync(maNV, maNCC, items);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                ViewBag.NhaCungCaps = await _db.NhaCungCaps.OrderBy(n => n.TenNCC).ToListAsync();
                ViewBag.SanPhams = await _db.SanPhams.Where(s => s.TrangThai).OrderBy(s => s.TenSP).ToListAsync();
                return View();
            }

            TempData["Success"] = res.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
