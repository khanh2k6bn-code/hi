using System.ComponentModel.DataAnnotations;

namespace WebAppVinamilk.Models
{
    public class NhaCungCap
    {
        [Key]
        [Required(ErrorMessage = "Mã nhà cung cấp không được để trống")]
        [StringLength(10)]
        public string MaNCC { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên nhà cung cấp không được để trống")]
        [StringLength(150)]
        public string TenNCC { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [StringLength(15)]
        public string DienThoai { get; set; } = string.Empty;

        [StringLength(250)]
        public string? DiaChi { get; set; }

        public ICollection<PhieuNhap> PhieuNhaps { get; set; } = new List<PhieuNhap>();
    }
}
