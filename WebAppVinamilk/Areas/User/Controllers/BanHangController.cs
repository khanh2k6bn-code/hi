using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Models.ViewModels;
using WebAppVinamilk.Services;

namespace WebAppVinamilk.Areas.User.Controllers
{
    public class BanHangController : UserBaseController
    {
        private readonly ApplicationDbContext _db;
        private readonly IBanHangService _banHangService;

        public BanHangController(ApplicationDbContext db, IBanHangService banHangService)
        {
            _db = db;
            _banHangService = banHangService;
        }

        private bool CoQuyenBanHang()
        {
            var q = HttpContext.Session.GetString("Quyen");
            return q == "BanHang" || q == "Admin";
        }

        public async Task<IActionResult> Index(string? keyword)
        {
            if (!CoQuyenBanHang())
            {
                TempData["Error"] = "Tài khoản Kho không có quyền truy cập quầy Bán hàng.";
                return RedirectToAction("Index", "Kho", new { area = "User" });
            }

            var query = _db.SanPhams
                .Include(s => s.LoaiSanPham)
                .Include(s => s.LoHangs)
                .Where(s => s.TrangThai)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(s => s.MaSP.Contains(kw) || s.TenSP.Contains(kw));
            }

            var sanPhams = await query.OrderBy(s => s.MaSP).ToListAsync();
            var today = DateTime.Today;

            var posList = sanPhams.Select(sp =>
            {
                var loConHan = sp.LoHangs
                    .Where(l => l.SoLuongTon > 0 && l.HanSuDung > today)
                    .OrderBy(l => l.HanSuDung)
                    .ToList();

                return new SanPhamPosDto
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    TenLoai = sp.LoaiSanPham?.TenLoai ?? "",
                    DungTich_KL = sp.DungTich_KL,
                    DonViTinh = sp.DonViTinh,
                    GiaBan = sp.GiaBan,
                    TongTonKhaDung = loConHan.Sum(l => l.SoLuongTon),
                    HanSuDungSomNhat = loConHan.FirstOrDefault()?.HanSuDung,
                    MaLoFefo = loConHan.FirstOrDefault()?.SoLoNSX
                };
            }).ToList();

            ViewBag.Keyword = keyword;
            return View(posList);
        }

        [HttpGet]
        public async Task<IActionResult> TimKhachHang(string sdt)
        {
            if (string.IsNullOrWhiteSpace(sdt)) return Json(new { found = false });
            var kh = await _db.KhachHangs.FirstOrDefaultAsync(k => k.DienThoai == sdt.Trim());
            if (kh == null) return Json(new { found = false });
            return Json(new
            {
                found = true,
                maKH = kh.MaKH,
                hoTen = kh.HoTen,
                diemTichLuy = kh.DiemTichLuy
            });
        }

        public class ThanhToanRequest
        {
            public string? SdtKhachHang { get; set; }
            public int DiemSuDung { get; set; }
            public List<CartItemInput> Cart { get; set; } = new();
        }

        [HttpPost]
        public async Task<IActionResult> ThanhToan([FromBody] ThanhToanRequest req)
        {
            if (!CoQuyenBanHang())
                return Json(new { success = false, message = "Không có quyền thực hiện thanh toán." });

            string maNV = HttpContext.Session.GetString("MaNV") ?? "NV002";
            var res = await _banHangService.ThanhToanFEFOAsync(maNV, req.SdtKhachHang, req.DiemSuDung, req.Cart);
            return Json(new { success = res.Success, message = res.Message, maHD = res.MaHD });
        }

        public async Task<IActionResult> InHoaDon(string id)
        {
            var hd = await _db.HoaDons
                .Include(h => h.NhanVien)
                .Include(h => h.KhachHang)
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(ct => ct.LoHang!)
                        .ThenInclude(l => l.SanPham)
                .FirstOrDefaultAsync(h => h.MaHD == id);

            if (hd == null) return NotFound();
            return View(hd);
        }

        public async Task<IActionResult> LichSuHoaDon()
        {
            var list = await _db.HoaDons
                .Include(h => h.NhanVien)
                .Include(h => h.KhachHang)
                .OrderByDescending(h => h.NgayLap)
                .Take(50)
                .ToListAsync();
            return View(list);
        }
    }
}
