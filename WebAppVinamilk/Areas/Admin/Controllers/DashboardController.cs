using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Models.ViewModels;
using WebAppVinamilk.Services;

namespace WebAppVinamilk.Areas.Admin.Controllers
{
    public class DashboardController : AdminBaseController
    {
        private readonly ApplicationDbContext _db;
        private readonly IThongKeService _thongKe;

        public DashboardController(ApplicationDbContext db, IThongKeService thongKe)
        {
            _db = db;
            _thongKe = thongKe;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var hoaDonHomNay = await _db.HoaDons
                .Where(h => h.NgayLap >= today && h.NgayLap < today.AddDays(1))
                .ToListAsync();

            var loCanHan = await _thongKe.LayDanhSachCanHanAsync(30);

            var vm = new DashboardViewModel
            {
                DoanhThuHomNay = hoaDonHomNay.Sum(h => h.TongTien),
                SoHoaDonHomNay = hoaDonHomNay.Count,
                TongSanPhamDangBan = await _db.SanPhams.CountAsync(s => s.TrangThai),
                SoLoCanHan = loCanHan.Count,
                HoaDonMoiNhat = await _db.HoaDons
                    .Include(h => h.NhanVien)
                    .Include(h => h.KhachHang)
                    .OrderByDescending(h => h.NgayLap)
                    .Take(10)
                    .ToListAsync()
            };

            return View(vm);
        }
    }
}
