using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppVinamilk.Models
{
    public class LoHang
    {
        [Key]
        [StringLength(20)]
        public string MaLo { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string MaSP { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string SoLoNSX { get; set; } = string.Empty;

        [Column(TypeName = "date")]
        public DateTime NgaySanXuat { get; set; }

        [Column(TypeName = "date")]
        public DateTime HanSuDung { get; set; }

        [Range(0, int.MaxValue)]
        public int SoLuongTon { get; set; }

        [ForeignKey("MaSP")]
        public SanPham? SanPham { get; set; }
    }
}
