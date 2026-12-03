using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppVinamilk.Models
{
    public class HoaDon
    {
        [Key]
        [StringLength(20)]
        public string MaHD { get; set; } = string.Empty;

        public DateTime NgayLap { get; set; } = DateTime.Now;

        [Required]
        [StringLength(10)]
        public string MaNV { get; set; } = string.Empty;

        [StringLength(15)]
        public string? MaKH { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal GiamGia { get; set; } = 0;

        [Column(TypeName = "decimal(18,0)")]
        public decimal TongTien { get; set; }

        [ForeignKey("MaNV")]
        public NhanVien? NhanVien { get; set; }

        [ForeignKey("MaKH")]
        public KhachHang? KhachHang { get; set; }

        public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }
}
