using LuminaApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class TaiKhoanRepository
    {
        private readonly AppDbContext _context;

        public TaiKhoanRepository(AppDbContext context)
        {
            _context = context;
        }

        // Lấy tài khoản kèm vai trò theo tên đăng nhập
        public async Task<TblTaiKhoan?> GetByTenDangNhapAsync(string tenDangNhap)
        {
            return await _context.TblTaiKhoans
                .Include(t => t.MaVaiTroNavigation)
                .FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);
        }

        // Các tài khoản mẫu còn mật khẩu giữ chỗ (chưa thiết lập)
        public async Task<List<TblTaiKhoan>> GetChuaThietLapMatKhauAsync(string giaTriGiuCho)
        {
            return await _context.TblTaiKhoans
                .Where(t => t.MatKhau == giaTriGiuCho)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
