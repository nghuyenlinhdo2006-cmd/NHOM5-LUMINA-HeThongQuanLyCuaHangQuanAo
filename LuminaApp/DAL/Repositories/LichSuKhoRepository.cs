using LuminaApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    // DÙNG CHUNG (Ngọ, Vân, Duyên): ghi lịch sử kho trong CÙNG transaction với việc cập nhật SoLuongTon.
    //   var bt = await db.TblBienThes.FindAsync(maBienThe);
    //   LichSuKhoRepository.Ghi(db, bt.MaBienThe, maTaiKhoan, "BanHang", -2, bt.SoLuongTon, maHoaDon, "ghi chú");
    //   bt.SoLuongTon -= 2;
    //   await db.SaveChangesAsync();
    // Chỉ thêm vào context, người gọi tự SaveChanges. Hợp lệ: NhapHang, BanHang, TraHang, DoiHang, HuyDon, DieuChinh.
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
