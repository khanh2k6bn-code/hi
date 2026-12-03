using WebAppVinamilk.Data;
using WebAppVinamilk.Models;

namespace WebAppVinamilk.Services
{
    public class ChiTietNhapInput
    {
        public string MaSP { get; set; } = string.Empty;
        public string SoLoNSX { get; set; } = string.Empty;
        public DateTime NgaySanXuat { get; set; }
        public DateTime HanSuDung { get; set; }
        public int SoLuongNhap { get; set; }
        public decimal DonGiaNhap { get; set; }
    }

    public interface INhapKhoService
    {
        Task<(bool Success, string Message, string? MaPN)> TaoPhieuNhapAsync(
            string maNV, string maNCC, List<ChiTietNhapInput> items);
    }

    public class NhapKhoService : INhapKhoService
    {
        private readonly ApplicationDbContext _db;
        public NhapKhoService(ApplicationDbContext db) => _db = db;

        public async Task<(bool Success, string Message, string? MaPN)> TaoPhieuNhapAsync(
            string maNV, string maNCC, List<ChiTietNhapInput> items)
        {
            if (string.IsNullOrWhiteSpace(maNCC))
                return (false, "Vui lòng chọn nhà cung cấp.", null);

            if (items == null || !items.Any())
                return (false, "Phiếu nhập phải có ít nhất 1 dòng hàng hóa.", null);

            foreach (var item in items)
            {
                if (string.IsNullOrWhiteSpace(item.MaSP) || string.IsNullOrWhiteSpace(item.SoLoNSX))
                    return (false, "Vui lòng điền đầy đủ mã sản phẩm và số lô NSX.", null);

                if (item.SoLuongNhap <= 0 || item.DonGiaNhap <= 0)
                    return (false, $"Lô {item.SoLoNSX}: Số lượng nhập và đơn giá nhập phải lớn hơn 0.", null);

                if (item.HanSuDung.Date <= item.NgaySanXuat.Date)
                    return (false, $"Lô {item.SoLoNSX}: Hạn sử dụng phải lớn hơn ngày sản xuất.", null);

                int soNgayConLai = (item.HanSuDung.Date - DateTime.Today).Days;
                if (soNgayConLai < 30)
                    return (false, $"Từ chối nhập kho: Lô {item.SoLoNSX} chỉ còn {soNgayConLai} ngày HSD (yêu cầu tối thiểu 30 ngày).", null);
            }

            using var tran = await _db.Database.BeginTransactionAsync();
            try
            {
                string maPN = $"PN{DateTime.Now:yyyyMMddHHmmss}";
                decimal tongTien = items.Sum(x => x.SoLuongNhap * x.DonGiaNhap);

                var phieuNhap = new PhieuNhap
                {
                    MaPN = maPN,
                    NgayNhap = DateTime.Now,
                    MaNV = maNV,
                    MaNCC = maNCC,
                    TongTienNhap = tongTien
                };
                _db.PhieuNhaps.Add(phieuNhap);

                int stt = 1;
                foreach (var item in items)
                {
                    string maLo = $"LO-{DateTime.Now:yyMMddHHmmss}-{stt++:D2}";
                    var loHang = new LoHang
                    {
                        MaLo = maLo,
                        MaSP = item.MaSP,
                        SoLoNSX = item.SoLoNSX.Trim(),
                        NgaySanXuat = item.NgaySanXuat.Date,
                        HanSuDung = item.HanSuDung.Date,
                        SoLuongTon = item.SoLuongNhap
                    };
                    _db.LoHangs.Add(loHang);

                    _db.ChiTietPhieuNhaps.Add(new ChiTietPhieuNhap
                    {
                        MaPN = maPN,
                        MaLo = maLo,
                        SoLuongNhap = item.SoLuongNhap,
                        DonGiaNhap = item.DonGiaNhap
                    });
                }

                await _db.SaveChangesAsync();
                await tran.CommitAsync();
                return (true, $"Nhập kho thành công! Mã phiếu: {maPN}", maPN);
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync();
                return (false, $"Lỗi lưu phiếu nhập: {ex.Message}", null);
            }
        }
    }
}
