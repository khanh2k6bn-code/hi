using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppVinamilk.Models
{
    public class SanPham
    {
        [Key]
        [Required(ErrorMessage = "Mã sản phẩm không được để trống")]
        [StringLength(15)]
        public string MaSP { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(150)]
        public string TenSP { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loại sản phẩm")]
        [StringLength(10)]
        public string MaLoai { get; set; } = string.Empty;

        [Required(ErrorMessage = "Dung tích / khối lượng không được để trống")]
        [StringLength(30)]
        public string DungTich_KL { get; set; } = string.Empty;

        [Required(ErrorMessage = "Đơn vị tính không được để trống")]
        [StringLength(30)]
        public string DonViTinh { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,0)")]
        [Range(1, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn 0")]
        public decimal GiaBan { get; set; }

        public bool TrangThai { get; set; } = true;

        [ForeignKey("MaLoai")]
        public LoaiSanPham? LoaiSanPham { get; set; }

        public ICollection<LoHang> LoHangs { get; set; } = new List<LoHang>();
    }
}
