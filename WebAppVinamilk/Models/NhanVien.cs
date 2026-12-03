using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppVinamilk.Models
{
    public class NhanVien
    {
        [Key]
        [Required(ErrorMessage = "Mã nhân viên không được để trống")]
        [StringLength(10)]
        public string MaNV { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chức vụ không được để trống")]
        [StringLength(50)]
        public string ChucVu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [StringLength(15)]
        public string DienThoai { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Email { get; set; }

        [Column(TypeName = "date")]
        public DateTime NgayVaoLam { get; set; } = DateTime.Today;

        public bool TrangThai { get; set; } = true;

        public TaiKhoan? TaiKhoan { get; set; }
    }
}
