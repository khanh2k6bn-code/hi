using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppVinamilk.Models
{
    public class TaiKhoan
    {
        [Key]
        [Required]
        [StringLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required]
        [StringLength(64)]
        public string MatKhauHash { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Quyen { get; set; } = "BanHang"; // Admin | BanHang | Kho

        [Required]
        [StringLength(10)]
        public string MaNV { get; set; } = string.Empty;

        public bool TrangThai { get; set; } = true;

        [ForeignKey("MaNV")]
        public NhanVien? NhanVien { get; set; }
    }
}
