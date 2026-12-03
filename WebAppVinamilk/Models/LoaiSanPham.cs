using System.ComponentModel.DataAnnotations;

namespace WebAppVinamilk.Models
{
    public class LoaiSanPham
    {
        [Key]
        [Required(ErrorMessage = "Mã loại không được để trống")]
        [StringLength(10)]
        public string MaLoai { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên loại không được để trống")]
        [StringLength(100)]
        public string TenLoai { get; set; } = string.Empty;

        [StringLength(250)]
        public string? MoTa { get; set; }

        public ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }
}
