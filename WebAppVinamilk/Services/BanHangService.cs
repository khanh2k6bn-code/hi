using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Models;

namespace WebAppVinamilk.Services
{
    public class CartItemInput
    {
        public string MaSP { get; set; } = string.Empty;
        public int SoLuong { get; set; }
    }

    public interface IBanHangService
    {
        Task<(bool Success, string Message, string? MaHD)> ThanhToanFEFOAsync(
            string maNV, string? sdtKhachHang, int diemSuDung, List<CartItemInput> cart);
    }

    public class BanHangService : IBanHangService
    {
        private readonly ApplicationDbContext _db;
        public BanHangService(ApplicationDbContext db) => _db = db;

        public async Task<(bool Success, string Message, string? MaHD)> ThanhToanFEFOAsync(
            string maNV, string? sdtKhachHang, int diemSuDung, List<CartItemInput> cart)
        {
            if (cart == null || !cart.Any())
                return (false, "Giỏ hàng đang trống.", null);

            if (diemSuDung < 0)
                return (false, "Điểm sử dụng không hợp lệ.", null);

            var groupedCart = cart
                .Where(x => x.SoLuong > 0)
                .GroupBy(x => x.MaSP)
                .Select(g => new { MaSP = g.Key, SoLuong = g.Sum(x => x.SoLuong) })
                .ToList();

            if (!groupedCart.Any())
                return (false, "Số lượng sản phẩm mua phải lớn hơn 0.", null);

            using var tran = await _db.Database.BeginTransactionAsync();
            try
            {
                KhachHang? khachHang = null;
                if (!string.IsNullOrWhiteSpace(sdtKhachHang))
                {
                    khachHang = await _db.KhachHangs.FirstOrDefaultAsync(k => k.DienThoai == sdtKhachHang.Trim());
                    if (khachHang == null)
                        return (false, $"Không tìm thấy khách hàng có SĐT {sdtKhachHang}.", null);

                    if (diemSuDung > khachHang.DiemTichLuy)
                        return (false, $"Điểm sử dụng ({diemSuDung}) vượt quá điểm hiện có ({khachHang.DiemTichLuy}).", null);
                }
                else
                {
                    diemSuDung = 0;
                }

                string maHD = $"HD{DateTime.Now:yyyyMMddHHmmss}";
                decimal tongTamTinh = 0;
                var dsChiTiet = new List<ChiTietHoaDon>();

                foreach (var item in groupedCart)
                {
                    var sp = await _db.SanPhams.FindAsync(item.MaSP);
                    if (sp == null || !sp.TrangThai)
                        return (false, $"Sản phẩm {item.MaSP} không tồn tại hoặc đã ngừng kinh doanh.", null);

                    // Nguyen tac FEFO: Chi lay lo con ton > 0 va chua het han, uu tien HanSuDung gan nhat
                    var loKhaDung = await _db.LoHangs
                        .Where(l => l.MaSP == item.MaSP && l.SoLuongTon > 0 && l.HanSuDung > DateTime.Today)
                        .OrderBy(l => l.HanSuDung)
                        .ToListAsync();

                    int tongTon = loKhaDung.Sum(l => l.SoLuongTon);
                    if (tongTon < item.SoLuong)
                        return (false, $"Sản phẩm '{sp.TenSP}' chỉ còn tồn {tongTon} {sp.DonViTinh} (không đủ {item.SoLuong}).", null);

                    int canXuat = item.SoLuong;
                    foreach (var lo in loKhaDung)
                    {
                        if (canXuat <= 0) break;
                        int layTuLo = Math.Min(lo.SoLuongTon, canXuat);

                        lo.SoLuongTon -= layTuLo;
                        canXuat -= layTuLo;

                        decimal thanhTien = layTuLo * sp.GiaBan;
                        tongTamTinh += thanhTien;

                        dsChiTiet.Add(new ChiTietHoaDon
                        {
                            MaHD = maHD,
                            MaLo = lo.MaLo,
                            SoLuong = layTuLo,
                            DonGiaBan = sp.GiaBan,
                            ThanhTien = thanhTien
                        });
                    }
                }

                // Quy doi diem: 1 diem = 1.000 VND
                decimal giamGia = khachHang != null ? diemSuDung * 1000m : 0m;
                if (giamGia > tongTamTinh) giamGia = tongTamTinh;
                decimal tongThanhToan = tongTamTinh - giamGia;

                var hoaDon = new HoaDon
                {
                    MaHD = maHD,
                    NgayLap = DateTime.Now,
                    MaNV = maNV,
                    MaKH = khachHang?.MaKH,
                    GiamGia = giamGia,
                    TongTien = tongThanhToan
                };

                _db.HoaDons.Add(hoaDon);
                _db.ChiTietHoaDons.AddRange(dsChiTiet);

                // Tich diem: 10.000 VND = 1 diem (550.000d -> +55 diem)
                if (khachHang != null)
                {
                    int diemCongThem = (int)(tongThanhToan / 10000m);
                    khachHang.DiemTichLuy = khachHang.DiemTichLuy - diemSuDung + diemCongThem;
                }

                await _db.SaveChangesAsync();
                await tran.CommitAsync();
                return (true, $"Thanh toán thành công! Mã hóa đơn: {maHD}", maHD);
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync();
                return (false, $"Lỗi thanh toán: {ex.Message}", null);
            }
        }
    }
}
