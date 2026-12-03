using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Models;

namespace WebAppVinamilk.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<LoaiSanPham> LoaiSanPhams => Set<LoaiSanPham>();
        public DbSet<SanPham> SanPhams => Set<SanPham>();
        public DbSet<NhaCungCap> NhaCungCaps => Set<NhaCungCap>();
        public DbSet<LoHang> LoHangs => Set<LoHang>();
        public DbSet<NhanVien> NhanViens => Set<NhanVien>();
        public DbSet<TaiKhoan> TaiKhoans => Set<TaiKhoan>();
        public DbSet<KhachHang> KhachHangs => Set<KhachHang>();
        public DbSet<PhieuNhap> PhieuNhaps => Set<PhieuNhap>();
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps => Set<ChiTietPhieuNhap>();
        public DbSet<HoaDon> HoaDons => Set<HoaDon>();
        public DbSet<ChiTietHoaDon> ChiTietHoaDons => Set<ChiTietHoaDon>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LoaiSanPham>().ToTable("LoaiSanPham");
            modelBuilder.Entity<SanPham>().ToTable("SanPham", t =>
                t.HasCheckConstraint("CK_SanPham_GiaBan", "GiaBan > 0"));
            modelBuilder.Entity<NhaCungCap>().ToTable("NhaCungCap");
            modelBuilder.Entity<LoHang>().ToTable("LoHang", t =>
            {
                t.HasCheckConstraint("CK_LoHang_HSD", "HanSuDung > NgaySanXuat");
                t.HasCheckConstraint("CK_LoHang_Ton", "SoLuongTon >= 0");
            });
            modelBuilder.Entity<NhanVien>().ToTable("NhanVien");
            modelBuilder.Entity<TaiKhoan>().ToTable("TaiKhoan");
            modelBuilder.Entity<KhachHang>().ToTable("KhachHang", t =>
                t.HasCheckConstraint("CK_KhachHang_Diem", "DiemTichLuy >= 0"));
            modelBuilder.Entity<PhieuNhap>().ToTable("PhieuNhap");
            modelBuilder.Entity<ChiTietPhieuNhap>().ToTable("ChiTietPhieuNhap", t =>
            {
                t.HasCheckConstraint("CK_CTPN_SL", "SoLuongNhap > 0");
                t.HasCheckConstraint("CK_CTPN_Gia", "DonGiaNhap > 0");
            });
            modelBuilder.Entity<HoaDon>().ToTable("HoaDon", t =>
                t.HasCheckConstraint("CK_HoaDon_TongTien", "TongTien >= 0"));
            modelBuilder.Entity<ChiTietHoaDon>().ToTable("ChiTietHoaDon", t =>
            {
                t.HasCheckConstraint("CK_CTHD_SL", "SoLuong > 0");
                t.HasCheckConstraint("CK_CTHD_Gia", "DonGiaBan > 0");
            });

            // Khoa chinh ket hop (2NF)
            modelBuilder.Entity<ChiTietPhieuNhap>().HasKey(x => new { x.MaPN, x.MaLo });
            modelBuilder.Entity<ChiTietHoaDon>().HasKey(x => new { x.MaHD, x.MaLo });

            // Rang buoc UNIQUE
            modelBuilder.Entity<LoaiSanPham>().HasIndex(x => x.TenLoai).IsUnique();
            modelBuilder.Entity<KhachHang>().HasIndex(x => x.DienThoai).IsUnique();
            modelBuilder.Entity<TaiKhoan>().HasIndex(x => x.MaNV).IsUnique();

            // Tranh Multiple Cascade Paths trong SQL Server
            modelBuilder.Entity<ChiTietPhieuNhap>()
                .HasOne(x => x.LoHang).WithMany().HasForeignKey(x => x.MaLo).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChiTietHoaDon>()
                .HasOne(x => x.LoHang).WithMany().HasForeignKey(x => x.MaLo).OnDelete(DeleteBehavior.Restrict);

            // =========================================================================
            // SEED DU LIEU MAU VINAMILK (MAT KHAU MAC DINH: 123456)
            // =========================================================================
            string hash123456 = ComputeSha256("123456");

            modelBuilder.Entity<NhanVien>().HasData(
                new NhanVien { MaNV = "NV001", HoTen = "Nguyễn Thừa Khánh", ChucVu = "Quản lý cửa hàng", DienThoai = "0901000001", Email = "khanh.nt@vinamilk.vn", NgayVaoLam = new DateTime(2025, 9, 1), TrangThai = true },
                new NhanVien { MaNV = "NV002", HoTen = "Vũ Đức Dương", ChucVu = "Nhân viên bán hàng", DienThoai = "0901000002", Email = "duong.vd@vinamilk.vn", NgayVaoLam = new DateTime(2025, 10, 1), TrangThai = true },
                new NhanVien { MaNV = "NV003", HoTen = "Đinh Văn Quang", ChucVu = "Nhân viên kho", DienThoai = "0901000003", Email = "quang.dv@vinamilk.vn", NgayVaoLam = new DateTime(2025, 10, 15), TrangThai = true }
            );

            modelBuilder.Entity<TaiKhoan>().HasData(
                new TaiKhoan { TenDangNhap = "admin", MatKhauHash = hash123456, Quyen = "Admin", MaNV = "NV001", TrangThai = true },
                new TaiKhoan { TenDangNhap = "banhang", MatKhauHash = hash123456, Quyen = "BanHang", MaNV = "NV002", TrangThai = true },
                new TaiKhoan { TenDangNhap = "kho", MatKhauHash = hash123456, Quyen = "Kho", MaNV = "NV003", TrangThai = true }
            );

            modelBuilder.Entity<LoaiSanPham>().HasData(
                new LoaiSanPham { MaLoai = "LSP01", TenLoai = "Sữa tươi tiệt trùng & thanh trùng", MoTa = "Hộp 110ml, 180ml, 1L; thanh trùng bảo quản lạnh 2-6°C" },
                new LoaiSanPham { MaLoai = "LSP02", TenLoai = "Sữa bột trẻ em", MoTa = "Lon thiếc 400g, 800g, 850g; quản lý chặt mã lô NSX" },
                new LoaiSanPham { MaLoai = "LSP03", TenLoai = "Sữa bột người lớn & dinh dưỡng", MoTa = "Lon 400g, 900g; khách mua định kỳ theo liệu trình" },
                new LoaiSanPham { MaLoai = "LSP04", TenLoai = "Sữa chua ăn & sữa chua uống", MoTa = "Bảo quản lạnh liên tục, HSD 30-45 ngày" },
                new LoaiSanPham { MaLoai = "LSP05", TenLoai = "Sữa thực vật & nước giải khát", MoTa = "Sữa 9 loại hạt, đậu nành, yến mạch" },
                new LoaiSanPham { MaLoai = "LSP06", TenLoai = "Sữa đặc & sản phẩm chế biến", MoTa = "Ông Thọ, Ngôi Sao Phương Nam" }
            );

            modelBuilder.Entity<SanPham>().HasData(
                new SanPham { MaSP = "SP001", TenSP = "Sữa tươi Vinamilk Green Farm", MaLoai = "LSP01", DungTich_KL = "180ml", DonViTinh = "Thùng 48 hộp", GiaBan = 385000, TrangThai = true },
                new SanPham { MaSP = "SP002", TenSP = "Sữa tươi 100% Không đường", MaLoai = "LSP01", DungTich_KL = "1L", DonViTinh = "Hộp", GiaBan = 36000, TrangThai = true },
                new SanPham { MaSP = "SP003", TenSP = "Sữa bột Optimum A2 Pro+", MaLoai = "LSP02", DungTich_KL = "800g", DonViTinh = "Lon", GiaBan = 550000, TrangThai = true },
                new SanPham { MaSP = "SP004", TenSP = "Sữa bột Sure Prevent Gold", MaLoai = "LSP03", DungTich_KL = "900g", DonViTinh = "Lon", GiaBan = 620000, TrangThai = true },
                new SanPham { MaSP = "SP005", TenSP = "Sữa chua ăn Vinamilk Có đường", MaLoai = "LSP04", DungTich_KL = "100g", DonViTinh = "Lốc 4 hộp", GiaBan = 28000, TrangThai = true },
                new SanPham { MaSP = "SP006", TenSP = "Sữa chua uống men sống Probi", MaLoai = "LSP04", DungTich_KL = "65ml", DonViTinh = "Lốc 5 chai", GiaBan = 25000, TrangThai = true },
                new SanPham { MaSP = "SP007", TenSP = "Sữa 9 loại hạt Vinamilk Super Nut", MaLoai = "LSP05", DungTich_KL = "180ml", DonViTinh = "Lốc 4 hộp", GiaBan = 42000, TrangThai = true },
                new SanPham { MaSP = "SP008", TenSP = "Sữa đặc Ông Thọ Đỏ", MaLoai = "LSP06", DungTich_KL = "380g", DonViTinh = "Lon", GiaBan = 26000, TrangThai = true }
            );

            modelBuilder.Entity<NhaCungCap>().HasData(
                new NhaCungCap { MaNCC = "NCC01", TenNCC = "Tổng kho Vinamilk Miền Bắc (Tiên Sơn)", DienThoai = "02438889999", DiaChi = "KCN Tiên Sơn, Từ Sơn, Bắc Ninh" },
                new NhaCungCap { MaNCC = "NCC02", TenNCC = "Chi nhánh phân phối Vinamilk Hà Nội", DienThoai = "02437776666", DiaChi = "Quận Cầu Giấy, TP. Hà Nội" }
            );

            modelBuilder.Entity<KhachHang>().HasData(
                new KhachHang { MaKH = "KH001", HoTen = "Trần Thị Minh Anh", DienThoai = "0912345678", DiaChi = "Hoàng Quốc Việt, Cầu Giấy, Hà Nội", DiemTichLuy = 120 },
                new KhachHang { MaKH = "KH002", HoTen = "Lê Hoàng Nam", DienThoai = "0987654321", DiaChi = "Phạm Văn Đồng, Bắc Từ Liêm, Hà Nội", DiemTichLuy = 45 }
            );

            // Seed lo hang mau (bao gom 2 lo SP001 test FEFO va lo can date test canh bao do/vang)
            var today = DateTime.Today;
            modelBuilder.Entity<LoHang>().HasData(
                new LoHang { MaLo = "LO-GF-01", MaSP = "SP001", SoLoNSX = "VNM-GF2601", NgaySanXuat = today.AddDays(-20), HanSuDung = today.AddDays(120), SoLuongTon = 15 },
                new LoHang { MaLo = "LO-GF-02", MaSP = "SP001", SoLoNSX = "VNM-GF2602", NgaySanXuat = today.AddDays(-5), HanSuDung = today.AddDays(180), SoLuongTon = 30 },
                new LoHang { MaLo = "LO-ST-01", MaSP = "SP002", SoLoNSX = "VNM-ST2601", NgaySanXuat = today.AddDays(-10), HanSuDung = today.AddDays(22), SoLuongTon = 18 },
                new LoHang { MaLo = "LO-OP-01", MaSP = "SP003", SoLoNSX = "VNM-OP2601", NgaySanXuat = today.AddDays(-30), HanSuDung = today.AddDays(300), SoLuongTon = 25 },
                new LoHang { MaLo = "LO-SP-01", MaSP = "SP004", SoLoNSX = "VNM-SP2601", NgaySanXuat = today.AddDays(-25), HanSuDung = today.AddDays(280), SoLuongTon = 20 },
                new LoHang { MaLo = "LO-SC-01", MaSP = "SP005", SoLoNSX = "VNM-SC2601", NgaySanXuat = today.AddDays(-32), HanSuDung = today.AddDays(8), SoLuongTon = 12 },
                new LoHang { MaLo = "LO-PR-01", MaSP = "SP006", SoLoNSX = "VNM-PR2601", NgaySanXuat = today.AddDays(-15), HanSuDung = today.AddDays(25), SoLuongTon = 40 },
                new LoHang { MaLo = "LO-SN-01", MaSP = "SP007", SoLoNSX = "VNM-SN2601", NgaySanXuat = today.AddDays(-10), HanSuDung = today.AddDays(150), SoLuongTon = 35 },
                new LoHang { MaLo = "LO-OT-01", MaSP = "SP008", SoLoNSX = "VNM-OT2601", NgaySanXuat = today.AddDays(-20), HanSuDung = today.AddDays(240), SoLuongTon = 60 }
            );
        }

        public static string ComputeSha256(string raw)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}
