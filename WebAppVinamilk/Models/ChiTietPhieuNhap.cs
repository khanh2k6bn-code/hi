using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppVinamilk.Models
{
    public class ChiTietPhieuNhap
    {
        [StringLength(20)]
        public string MaPN { get; set; } = string.Empty;

        [StringLength(20)]
        public string MaLo { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SoLuongNhap { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        [Range(1, double.MaxValue)]
        public decimal DonGiaNhap { get; set; }

        [ForeignKey("MaPN")]
        public PhieuNhap? PhieuNhap { get; set; }

        [ForeignKey("MaLo")]
        public LoHang? LoHang { get; set; }
    }
}
