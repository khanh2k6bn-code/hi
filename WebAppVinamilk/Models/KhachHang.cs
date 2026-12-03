using System.ComponentModel.DataAnnotations;

namespace WebAppVinamilk.Models
{
    public class KhachHang
    {
        [Key]
        [StringLength(15)]
        public string MaKH { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên khách hàng không được để trống")]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [StringLength(15)]
        public string DienThoai { get; set; } = string.Empty;

        [StringLength(200)]
        public string? DiaChi { get; set; }

        [Range(0, int.MaxValue)]
        public int DiemTichLuy { get; set; } = 0;

        public ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }
}
