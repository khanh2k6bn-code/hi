using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppVinamilk.Models
{
    public class ChiTietHoaDon
    {
        [StringLength(20)]
        public string MaHD { get; set; } = string.Empty;

        [StringLength(20)]
        public string MaLo { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SoLuong { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal DonGiaBan { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal ThanhTien { get; set; }

        [ForeignKey("MaHD")]
        public HoaDon? HoaDon { get; set; }

        [ForeignKey("MaLo")]
        public LoHang? LoHang { get; set; }
    }
}
