using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using WebAppVinamilk.Data;
using WebAppVinamilk.Models;

namespace WebAppVinamilk.Services
{
    public interface IAuthService
    {
        string HashPassword(string password);
        Task<TaiKhoan?> ValidateLoginAsync(string username, string password);
        Task<(bool Success, string Message)> ChangePasswordAsync(string username, string oldPassword, string newPassword);
    }

    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _db;
        public AuthService(ApplicationDbContext db) => _db = db;

        public string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }

        public async Task<TaiKhoan?> ValidateLoginAsync(string username, string password)
        {
            string hash = HashPassword(password);
            return await _db.TaiKhoans
                .Include(t => t.NhanVien)
                .FirstOrDefaultAsync(t =>
                    t.TenDangNhap == username &&
                    t.MatKhauHash == hash &&
                    t.TrangThai &&
                    t.NhanVien != null && t.NhanVien.TrangThai);
        }

        public async Task<(bool Success, string Message)> ChangePasswordAsync(string username, string oldPassword, string newPassword)
        {
            var tk = await _db.TaiKhoans.FindAsync(username);
            if (tk == null) return (false, "Không tìm thấy tài khoản.");
            if (tk.MatKhauHash != HashPassword(oldPassword))
                return (false, "Mật khẩu hiện tại không chính xác.");

            tk.MatKhauHash = HashPassword(newPassword);
            await _db.SaveChangesAsync();
            return (true, "Đổi mật khẩu thành công!");
        }
    }
}
