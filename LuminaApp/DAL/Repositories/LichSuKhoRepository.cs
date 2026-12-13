using LuminaApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    // DÙNG CHUNG (Ngọ, Vân, Duyên): ghi lịch sử kho trong CÙNG transaction với việc cập nhật SoLuongTon.
    //   await LichSuKhoRepository.GhiAsync(db, maBienThe, maTaiKhoan, "BanHang", -2, 0, maHoaDon, "ghi chú");  // trong transaction
    // GhiAsync khóa dòng, kiểm tra không âm, cập nhật SoLuongTon và ghi lịch sử; người gọi không tự cộng/trừ tồn.
    // Loại hợp lệ: NhapHang, BanHang, TraHang, DoiHang, HuyDon, DieuChinh.
    public class LichSuKhoRepository
    {
        public static readonly string[] LoaiHopLe = { "NhapHang", "BanHang", "TraHang", "DoiHang", "HuyDon", "DieuChinh" };

        public static TblLichSuKho Ghi(AppDbContext db, int maBienThe, int maTaiKhoan, string loai,
            int soLuongThayDoi, int soLuongTruoc, int? maChungTu = null, string? ghiChu = null)
        {
            if (!LoaiHopLe.Contains(loai))
                throw new ArgumentException("LoaiGiaoDich không hợp lệ: " + loai);
            if (soLuongTruoc + soLuongThayDoi < 0)
                throw new InvalidOperationException("Tồn kho không được âm.");

            var row = new TblLichSuKho
            {
                MaBienThe = maBienThe,
                MaTaiKhoan = maTaiKhoan,
                LoaiGiaoDich = loai,
                SoLuongThayDoi = soLuongThayDoi,
                SoLuongTruoc = soLuongTruoc,
                SoLuongSau = soLuongTruoc + soLuongThayDoi,
                MaChungTu = maChungTu,
                NgayGiaoDich = DateTime.Now,
                GhiChu = ghiChu
            };
            db.TblLichSuKhos.Add(row);
            return row;
        }

        // ĐIỀU CHỈNH TỒN AN TOÀN KHI NHIỀU NGƯỜI CÙNG THAO TÁC (trong giao dịch hiện tại của db):
        //  1) Khóa dòng biến thể (UPDLOCK) và đọc tồn THỰC TẾ trong DB, không tin số đã đọc trước đó;
        //  2) Từ chối nếu tồn sau thay đổi < 0 (không bán vượt, không tồn âm);
        //  3) Cập nhật SoLuongTon bằng một câu UPDATE tương đối (tồn = tồn + delta), không ghi đè giá trị cũ;
        //  4) Ghi lịch sử kho với số trước/sau đúng thực tế.
        // Người gọi KHÔNG tự cộng/trừ bt.SoLuongTon nữa. Dùng SQL trực tiếp vì entity MaLichSuKho là long
        // trong khi cột có thể là INT (EF lỗi ép kiểu khi đọc lại khóa vừa sinh).
        public static async Task<int> GhiAsync(AppDbContext db, int maBienThe, int maTaiKhoan, string loai,
            int soLuongThayDoi, int soLuongTruocBoQua, int? maChungTu = null, string? ghiChu = null)
        {
            if (!LoaiHopLe.Contains(loai))
                throw new ArgumentException("LoaiGiaoDich không hợp lệ: " + loai);

            var ds = await db.Database.SqlQuery<int>(
                $"SELECT SoLuongTon AS Value FROM dbo.tblBienThe WITH (UPDLOCK, ROWLOCK) WHERE MaBienThe = {maBienThe}").ToListAsync();
            if (ds.Count == 0) throw new InvalidOperationException("Không tìm thấy biến thể #" + maBienThe + ".");
            int truoc = ds[0], sau = truoc + soLuongThayDoi;
            if (sau < 0)
                throw new InvalidOperationException("Không đủ tồn kho (biến thể #" + maBienThe + ": còn " + truoc + ", cần " + (-soLuongThayDoi) + ").");

            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE dbo.tblBienThe SET SoLuongTon = SoLuongTon + {soLuongThayDoi} WHERE MaBienThe = {maBienThe}");

            // Đồng bộ đối tượng đang được EF theo dõi để SaveChanges sau đó không ghi đè lại
            var e = db.ChangeTracker.Entries<TblBienThe>().FirstOrDefault(x => x.Entity.MaBienThe == maBienThe);
            if (e != null)
            {
                e.Property(x => x.SoLuongTon).CurrentValue = sau;
                e.Property(x => x.SoLuongTon).OriginalValue = sau;
                e.Property(x => x.SoLuongTon).IsModified = false;
            }

            DateTime ngay = DateTime.Now;
            return await db.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO dbo.tblLichSuKho (MaBienThe, MaTaiKhoan, LoaiGiaoDich, SoLuongThayDoi, SoLuongTruoc, SoLuongSau, MaChungTu, NgayGiaoDich, GhiChu) VALUES ({maBienThe}, {maTaiKhoan}, {loai}, {soLuongThayDoi}, {truoc}, {sau}, {maChungTu}, {ngay}, {ghiChu})");
        }

        private readonly DbContextOptions<AppDbContext> _options;
        public LichSuKhoRepository(DbContextOptions<AppDbContext> options) { _options = options; }

        public async Task<List<TblLichSuKho>> GetTheoBienTheAsync(int maBienThe, int top = 100)
        {
            using var db = new AppDbContext(_options);
            return await db.TblLichSuKhos.AsNoTracking().Where(x => x.MaBienThe == maBienThe)
                .OrderByDescending(x => x.NgayGiaoDich).ThenByDescending(x => x.MaLichSuKho).Take(top).ToListAsync();
        }
    }
}
