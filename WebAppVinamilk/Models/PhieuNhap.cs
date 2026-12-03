using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppVinamilk.Models
{
    public class PhieuNhap
    {
        [Key]
        [StringLength(20)]
        public string MaPN { get; set; } = string.Empty;

        public DateTime NgayNhap { get; set; } = DateTime.Now;

        [Required]
        [StringLength(10)]
        public string MaNV { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string MaNCC { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,0)")]
        public decimal TongTienNhap { get; set; } = 0;

        [ForeignKey("MaNV")]
        public NhanVien? NhanVien { get; set; }

        [ForeignKey("MaNCC")]
        public NhaCungCap? NhaCungCap { get; set; }

        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();
    }
}
