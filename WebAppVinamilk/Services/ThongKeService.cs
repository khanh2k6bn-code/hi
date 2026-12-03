using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Models.ViewModels;

namespace WebAppVinamilk.Services
{
    public interface IThongKeService
    {
        Task<List<LoCanHanDto>> LayDanhSachCanHanAsync(int soNgay = 30);
        Task<ThongKeViewModel> LayBaoCaoThongKeAsync(DateTime tuNgay, DateTime denNgay);
    }

    public class ThongKeService : IThongKeService
    {
        private readonly ApplicationDbContext _db;
        public ThongKeService(ApplicationDbContext db) => _db = db;

        public async Task<List<LoCanHanDto>> LayDanhSachCanHanAsync(int soNgay = 30)
        {
            DateTime hanMoc = DateTime.Today.AddDays(soNgay);
            var list = await _db.LoHangs
                .Include(l => l.SanPham)
                .Where(l => l.SoLuongTon > 0 && l.HanSuDung <= hanMoc)
                .OrderBy(l => l.HanSuDung)
                .ToListAsync();

            return list.Select(l => new LoCanHanDto
            {
                MaLo = l.MaLo,
                MaSP = l.MaSP,
                TenSP = l.SanPham?.TenSP ?? l.MaSP,
                SoLoNSX = l.SoLoNSX,
                HanSuDung = l.HanSuDung,
                SoNgayConLai = (l.HanSuDung.Date - DateTime.Today).Days,
                SoLuongTon = l.SoLuongTon
            }).ToList();
        }

        public async Task<ThongKeViewModel> LayBaoCaoThongKeAsync(DateTime tuNgay, DateTime denNgay)
        {
            DateTime start = tuNgay.Date;
            DateTime end = denNgay.Date.AddDays(1).AddTicks(-1);

            var hoaDons = await _db.HoaDons
                .Where(h => h.NgayLap >= start && h.NgayLap <= end)
                .ToListAsync();

            var chiTiets = await _db.ChiTietHoaDons
                .Include(c => c.HoaDon)
                .Include(c => c.LoHang!)
                    .ThenInclude(l => l.SanPham!)
                        .ThenInclude(sp => sp.LoaiSanPham)
                .Where(c => c.HoaDon != null && c.HoaDon.NgayLap >= start && c.HoaDon.NgayLap <= end)
                .ToListAsync();

            var doanhThuNhom = chiTiets
                .GroupBy(c => c.LoHang?.SanPham?.LoaiSanPham?.TenLoai ?? "Khác")
                .Select(g => new DoanhThuTheoNhomDto
                {
                    TenLoai = g.Key,
                    DoanhThu = g.Sum(x => x.ThanhTien)
                })
                .OrderByDescending(x => x.DoanhThu)
                .ToList();

            var topSanPham = chiTiets
                .GroupBy(c => new { MaSP = c.LoHang?.MaSP ?? "", TenSP = c.LoHang?.SanPham?.TenSP ?? "" })
                .Select(g => new TopSanPhamDto
                {
                    MaSP = g.Key.MaSP,
                    TenSP = g.Key.TenSP,
                    TongSoLuongBan = g.Sum(x => x.SoLuong),
                    TongDoanhThu = g.Sum(x => x.ThanhTien)
                })
                .OrderByDescending(x => x.TongSoLuongBan)
                .Take(10)
                .ToList();

            var loCanHan = await LayDanhSachCanHanAsync(30);

            return new ThongKeViewModel
            {
                TuNgay = tuNgay.Date,
                DenNgay = denNgay.Date,
                TongDoanhThu = hoaDons.Sum(h => h.TongTien),
                TongSoHoaDon = hoaDons.Count,
                DoanhThuTheoNhom = doanhThuNhom,
                TopSanPham = topSanPham,
                LoCanHan = loCanHan
            };
        }
    }
}
