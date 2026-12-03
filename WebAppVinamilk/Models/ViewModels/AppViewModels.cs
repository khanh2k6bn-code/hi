using System.ComponentModel.DataAnnotations;

namespace WebAppVinamilk.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        public string MatKhau { get; set; } = string.Empty;
    }

    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại")]
        [DataType(DataType.Password)]
        public string MatKhauCu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
        [MinLength(6, ErrorMessage = "Mật khẩu mới tối thiểu 6 ký tự")]
        [DataType(DataType.Password)]
        public string MatKhauMoi { get; set; } = string.Empty;

        [Compare("MatKhauMoi", ErrorMessage = "Xác nhận mật khẩu mới không khớp")]
        [DataType(DataType.Password)]
        public string XacNhanMatKhau { get; set; } = string.Empty;
    }

    public class DashboardViewModel
    {
        public decimal DoanhThuHomNay { get; set; }
        public int SoHoaDonHomNay { get; set; }
        public int TongSanPhamDangBan { get; set; }
        public int SoLoCanHan { get; set; }
        public List<HoaDon> HoaDonMoiNhat { get; set; } = new();
    }

    public class SanPhamPosDto
    {
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public string TenLoai { get; set; } = string.Empty;
        public string DungTich_KL { get; set; } = string.Empty;
        public string DonViTinh { get; set; } = string.Empty;
        public decimal GiaBan { get; set; }
        public int TongTonKhaDung { get; set; }
        public DateTime? HanSuDungSomNhat { get; set; }
        public string? MaLoFefo { get; set; }
    }

    public class LoCanHanDto
    {
        public string MaLo { get; set; } = string.Empty;
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public string SoLoNSX { get; set; } = string.Empty;
        public DateTime HanSuDung { get; set; }
        public int SoNgayConLai { get; set; }
        public int SoLuongTon { get; set; }
        public string MucCanhBao => SoNgayConLai <= 0 ? "DaHetHan" : (SoNgayConLai <= 10 ? "NguyHiem" : "CanhBao");
    }

    public class DoanhThuTheoNhomDto
    {
        public string TenLoai { get; set; } = string.Empty;
        public decimal DoanhThu { get; set; }
    }

    public class TopSanPhamDto
    {
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public int TongSoLuongBan { get; set; }
        public decimal TongDoanhThu { get; set; }
    }

    public class ThongKeViewModel
    {
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public decimal TongDoanhThu { get; set; }
        public int TongSoHoaDon { get; set; }
        public List<DoanhThuTheoNhomDto> DoanhThuTheoNhom { get; set; } = new();
        public List<TopSanPhamDto> TopSanPham { get; set; } = new();
        public List<LoCanHanDto> LoCanHan { get; set; } = new();
    }

    public class CreateTaiKhoanViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [StringLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
        public string MatKhau { get; set; } = "123456";

        [Required]
        public string Quyen { get; set; } = "BanHang";

        [Required(ErrorMessage = "Vui lòng chọn nhân viên")]
        public string MaNV { get; set; } = string.Empty;
    }
}
