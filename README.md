# Hệ Thống Quản Lý Cửa Hàng Sữa Vinamilk (ASP.NET Core 8.0 MVC - C#)

Đồ án học phần **Lập trình .NET** — Trường Đại học Điện lực (Khoa Điện toán và Công nghệ số Năng lượng / Công nghệ Phần mềm).

- **Nhóm sinh viên thực hiện:** Nguyễn Thừa Khánh, Vũ Đức Dương, Đinh Văn Quang (Lớp D19CNPM5)
- **Giảng viên hướng dẫn:** ThS. Cấn Đức Hiệp
- **Ngôn ngữ chính:** C# (.NET 8.0)
- **Công nghệ sử dụng:** ASP.NET Core 8.0 MVC, Entity Framework Core 8.0 (Code-First), Microsoft SQL Server, Bootstrap 5, Chart.js.

---

## 1. Tính năng nổi bật

1. **Đăng nhập & Phân quyền 3 vai trò (`Admin`, `BanHang`, `Kho`):**
   - Mã hóa mật khẩu một chiều bằng thuật toán **SHA-256** (`ApplicationDbContext.ComputeSha256`).
   - Quản lý phiên làm việc qua Session, bảo vệ chặt chẽ các phân hệ qua `AdminBaseController` và `UserBaseController`.
   - Hỗ trợ đổi mật khẩu, khóa/mở khóa tài khoản nhân viên (xóa mềm, giữ toàn vẹn lịch sử hóa đơn và phiếu nhập).
2. **Quản lý danh mục sữa & Nhà cung cấp:**
   - Quản lý Nhóm sản phẩm (`LoaiSanPham`), Sản phẩm sữa (`SanPham`), Tổng kho/Nhà cung cấp (`NhaCungCap`).
   - Tự động tổng hợp tồn kho khả dụng của từng mã sữa từ các lô còn hạn sử dụng.
3. **Quản lý nhập kho & Lô hạn sử dụng (Lot/Date):**
   - Lập phiếu nhập nhiều dòng mặt hàng kèm Số lô NSX, Ngày sản xuất, Hạn sử dụng, Số lượng và Đơn giá nhập.
   - Ràng buộc kiểm tra tự động: `HanSuDung > NgaySanXuat` và **chặn nhập lô cận hạn dưới 30 ngày**.
   - Bọc trong giao dịch **Database Transaction** bảo toàn toàn vẹn dữ liệu.
4. **Bán hàng POS xuất kho tự động theo nguyên tắc FEFO & Tích điểm:**
   - **FEFO (First Expired, First Out):** Tự động ưu tiên trừ tồn kho ở lô có hạn sử dụng gần nhất trước; tự động tách trừ nhiều lô khi lô đầu không đủ số lượng.
   - Tra cứu thành viên theo SĐT, đổi điểm giảm giá (`1 điểm = 1.000đ`) và tự động cộng điểm thưởng (`10.000đ = 1 điểm`).
   - Hỗ trợ xem chi tiết và **in hóa đơn thanh toán** trực tiếp (`window.print()`).
5. **Báo cáo thống kê & Cảnh báo cận date:**
   - Dashboard tổng quan 4 chỉ số KPI (Doanh thu hôm nay, Số hóa đơn, Sản phẩm đang bán, Lô cận hạn) và danh sách hóa đơn gần nhất.
   - Biểu đồ cột thống kê doanh thu theo nhóm sữa bằng **Chart.js** và Top sản phẩm bán chạy.
   - Cảnh báo tự động các lô sắp hết hạn: **mức đỏ (≤ 10 ngày)** và **mức vàng (11–30 ngày)**.

---

## 2. Cấu trúc thư mục dự án

```text
ProjectLapTrinh.Net/
├── .gitattributes                      # Cấu hình GitHub Linguist hiển thị 100% C#
├── .gitignore
├── Database/
│   └── QLCuaHangSuaVinamilk.sql        # Kịch bản T-SQL 11 bảng, SP FEFO, SP Cảnh báo & Trigger
├── docs/
│   └── images/                         # Ảnh minh họa giao diện hiển thị trong README
├── WebAppVinamilk.sln                  # File Solution mở bằng Visual Studio 2022
├── WebAppVinamilk/
│   ├── Areas/
│   │   ├── Admin/                      # Phân hệ Quản lý (Quyen = "Admin")
│   │   │   ├── Controllers/            # Dashboard, SanPham, LoaiSanPham, NhaCungCap, NhapKho, NhanVien, TaiKhoan, Report
│   │   │   └── Views/
│   │   └── User/                       # Phân hệ Nhân viên (Quyen = "BanHang" | "Kho")
│   │       ├── Controllers/            # Home, BanHang (POS FEFO), KhachHang, Kho
│   │       └── Views/
│   ├── Controllers/                    # AccountController, HomeController
│   ├── Data/
│   │   └── ApplicationDbContext.cs     # Cấu hình 11 bảng 3NF + Seed dữ liệu mẫu Vinamilk
│   ├── Models/                         # 11 Entity + thư mục ViewModels
│   ├── Services/                       # AuthService, NhapKhoService, BanHangService, ThongKeService
│   ├── Views/                          # Màn hình Login, Đổi mật khẩu, Layout dùng chung
│   ├── wwwroot/                        # CSS, JS giao diện phẳng Vinamilk
│   ├── appsettings.json                # Chuỗi kết nối SQL Server
│   └── Program.cs
└── README.md
```

---

## 3. Cơ sở dữ liệu (11 bảng chuẩn 3NF)

1. `LoaiSanPham` — Nhóm sữa (Sữa tươi, Sữa bột trẻ em, Sữa bột người lớn, Sữa chua, Sữa thực vật, Sữa đặc).
2. `SanPham` — Danh mục sản phẩm sữa Vinamilk (`CK_SanPham_GiaBan: GiaBan > 0`).
3. `NhaCungCap` — Tổng kho / Nhà phân phối Vinamilk.
4. `LoHang` — Chi tiết từng lô NSX, ngày sản xuất, hạn sử dụng, số lượng tồn (`HanSuDung > NgaySanXuat`, `SoLuongTon >= 0`).
5. `NhanVien` — Hồ sơ nhân sự cửa hàng.
6. `TaiKhoan` — Tài khoản đăng nhập (SHA-256) và phân quyền (`Admin`, `BanHang`, `Kho`).
7. `KhachHang` — Khách hàng thành viên tích điểm (`DienThoai` duy nhất).
8. `PhieuNhap` — Phiếu nhập kho.
9. `ChiTietPhieuNhap` — Chi tiết lô nhập (khóa chính kết hợp `MaPN, MaLo`).
10. `HoaDon` — Hóa đơn bán hàng.
11. `ChiTietHoaDon` — Chi tiết lô xuất theo FEFO (khóa chính kết hợp `MaHD, MaLo`).

---

## 4. Hướng dẫn cài đặt và chạy dự án

### 4.1. Yêu cầu môi trường
- **Visual Studio 2022** (đã cài workload *ASP.NET and web development*)
- **.NET 8.0 SDK**
- **Microsoft SQL Server 2019 / 2022** (hoặc SQL Server Express / Visual Studio LocalDB) và **SSMS**

### 4.2. Các bước cài đặt và khởi chạy

**Bước 1: Clone hoặc giải nén mã nguồn**
```bash
git clone https://github.com/khanh2k6bn-code/ProjectLapTrinh.Net.git
cd ProjectLapTrinh.Net
```
Sau đó mở tệp **`WebAppVinamilk.sln`** bằng **Visual Studio 2022**.

**Bước 2: Cấu hình chuỗi kết nối SQL Server**
Mở file `WebAppVinamilk/appsettings.json` và cập nhật `Server` cho khớp với máy của bạn:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=QLCuaHangSuaVinamilk;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

- Nếu dùng **SQL Server Express**: đổi `Server=.` thành `Server=.\SQLEXPRESS`
- Nếu dùng **Visual Studio LocalDB**: đổi `Server=.` thành `Server=(localdb)\mssqllocaldb`

**Bước 3: Khởi tạo Cơ sở dữ liệu & Seed Data**
- **Cách 1 (Tự động — Khuyên dùng):** Nhấn **F5** (hoặc nút `▶ https`) trong Visual Studio 2022. Hệ thống đã cấu hình `db.Database.EnsureCreated()` trong `Program.cs` để tự động tạo cơ sở dữ liệu `QLCuaHangSuaVinamilk`, toàn bộ 11 bảng và nạp sẵn dữ liệu mẫu Vinamilk.
- **Cách 2 (Dùng Package Manager Console):** Mở *Tools → NuGet Package Manager → Package Manager Console*, chạy:
  ```powershell
  Add-Migration InitialCreate
  Update-Database
  ```
- *(Tùy chọn)* Mở file `Database/QLCuaHangSuaVinamilk.sql` trong SSMS nếu muốn tạo thêm Stored Procedures (`SP_LayLoHangFEFO`, `SP_CanhBaoLoCanHan`).

**Bước 4: Chạy ứng dụng trên trình duyệt**
- Chạy bằng **Visual Studio 2022**: nhấn **F5** (profile `https`).
- Hoặc chạy bằng **.NET CLI**:
  ```bash
  dotnet run --project WebAppVinamilk
  ```
- Truy cập địa chỉ: **`https://localhost:7150`** hoặc **`http://localhost:5150`**.

---

## 5. Tài khoản đăng nhập mặc định (Seed Data)

Tất cả tài khoản mẫu đều có mật khẩu mặc định là **`123456`** (đã băm SHA-256 trong CSDL):

| Vai trò | Họ tên nhân viên | Tên đăng nhập | Mật khẩu | Đường dẫn sau đăng nhập |
| :--- | :--- | :--- | :--- | :--- |
| **Quản lý (`Admin`)** | Nguyễn Thừa Khánh | `admin` | `123456` | `/Admin/Dashboard` (Toàn quyền hệ thống) |
| **Bán hàng (`BanHang`)** | Vũ Đức Dương | `banhang` | `123456` | `/User/BanHang` (POS FEFO, Hóa đơn, Khách hàng) |
| **Kho (`Kho`)** | Đinh Văn Quang | `kho` | `123456` | `/User/Kho` (Nhập hàng, Quản lý lô & HSD) |

---

## 6. Giao diện chạy thực tế của hệ thống

### 6.1. Cấu trúc dự án & Khởi chạy trên Visual Studio 2022
Giao diện Visual Studio 2022 hiển thị Solution `WebAppVinamilk`, kiến trúc 2 phân hệ `Areas/Admin` và `Areas/User`, lớp dịch vụ nghiệp vụ `Services/` cùng `Program.cs` tự động khởi tạo cơ sở dữ liệu.

![Cấu trúc Visual Studio 2022](docs/images/01-visual-studio-structure.png)

### 6.2. Màn hình Đăng nhập hệ thống (`/Account/Login`)
Xác thực tài khoản qua SHA-256, kiểm tra trạng thái hoạt động và điều hướng tự động đúng phân hệ theo vai trò (`Admin`, `BanHang`, `Kho`).

![Màn hình Đăng nhập](docs/images/02-login.png)

### 6.3. Trang chủ Tổng quan Quản trị — Admin Dashboard (`/Admin/Dashboard`)
Hiển thị 4 chỉ số KPI theo thời gian thực (Doanh thu hôm nay, Số hóa đơn, Số mã sữa đang bán, Số lô hàng cận hạn ≤ 30 ngày), lối tắt tác vụ nhanh và danh sách hóa đơn gần nhất.

![Trang chủ Admin Dashboard](docs/images/03-admin-dashboard.png)

### 6.4. Quản lý Sản phẩm sữa Vinamilk (`/Admin/SanPham`)
Hỗ trợ tìm kiếm theo mã/tên sản phẩm, lọc theo nhóm sữa (`LSP01`–`LSP06`), hiển thị quy cách đóng gói, giá bán, tổng tồn kho còn hạn và trạng thái kinh doanh.

![Quản lý sản phẩm sữa](docs/images/04-san-pham.png)

### 6.5. Lập phiếu Nhập kho & Khai báo lô Hạn sử dụng (`/Admin/NhapKho/Create`)
Cho phép nhập nhiều dòng sản phẩm từ Tổng kho Vinamilk, khai báo Số lô NSX, Ngày SX, HSD và tự động chặn lô cận hạn dưới 30 ngày.

![Lập phiếu nhập kho](docs/images/05-nhap-kho.png)

### 6.6. Bán hàng POS xuất kho tự động theo FEFO & Tích điểm (`/User/BanHang`)
Tự động ưu tiên trừ lô có hạn sử dụng gần nhất (FEFO), tra cứu khách hàng thành viên theo SĐT (ví dụ `0912345678`), quy đổi điểm giảm giá và xuất hóa đơn in trực tiếp (`/User/BanHang/InHoaDon`).

![Giao diện Bán hàng POS FEFO](docs/images/06-ban-hang-fefo.png)

### 6.7. Thống kê Doanh thu & Cảnh báo lô hàng Cận date (`/Admin/Report`)
Lọc doanh thu theo khoảng thời gian, hiển thị biểu đồ cột doanh thu theo nhóm sữa (Chart.js), Top sản phẩm bán chạy và bảng cảnh báo lô hàng sắp hết hạn phân tầng màu đỏ (`≤ 10 ngày`) và màu vàng (`11–30 ngày`).

![Thống kê doanh thu và cảnh báo cận date](docs/images/07-thong-ke-can-date.png)

---

## 7. Kịch bản kiểm thử nhanh (12 Test Cases theo Báo cáo)

- **TC01–TC03 (Phân quyền & Bảo mật):** Đăng nhập `admin`, thử nhập sai mật khẩu, thử tài khoản `banhang` truy cập `/Admin/NhanVien` (hệ thống tự chặn).
- **TC04–TC05 (Danh mục sữa):** Vào `/Admin/SanPham`, thêm sản phẩm hợp lệ và thử nhập `GiaBan <= 0` (kiểm tra báo lỗi).
- **TC06–TC07 (Nhập kho & HSD):** Vào `/Admin/NhapKho/Create`, nhập lô HSD còn 6 tháng (lưu thành công), nhập lô HSD còn 10 ngày (bị chặn do `< 30 ngày`).
- **TC08–TC10 (POS FEFO & Tích điểm):** Vào `/User/BanHang`, bán `SP001` (đã seed sẵn 2 lô `LO-GF-01` và `LO-GF-02` — kiểm tra lô HSD sớm hơn bị trừ trước), nhập số lượng vượt tồn (báo lỗi), nhập SĐT `0912345678` thanh toán đơn 550.000đ (cộng 55 điểm).
- **TC11–TC12 (Báo cáo & Cận date):** Vào `/Admin/Report`, kiểm tra biểu đồ doanh thu theo nhóm sữa và lô sữa chua `LO-SC-01` (còn 8 ngày) được tô đỏ ở đầu danh sách.

---

## 8. Hướng dẫn đẩy dự án lên GitHub

Mở Terminal (PowerShell hoặc Git Bash) ngay tại thư mục gốc chứa file `WebAppVinamilk.sln` và chạy:

```bash
git init
git add .
git commit -m "Cap nhat README huong dan chay giao dien va cau hinh 100% C#"
git branch -M main
git remote add origin https://github.com/khanh2k6bn-code/ProjectLapTrinh.Net.git
git push -u origin main
```

*(Nếu kho GitHub đã có commit trước đó, chạy `git pull origin main --allow-unrelated-histories` trước khi `git push -u origin main`.)*
