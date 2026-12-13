using LuminaApp.DAL.Entities;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LuminaApp.DAL.Repositories
{
    public class CustomerRepository
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public CustomerRepository(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // 1. Lấy danh sách khách hàng
        public async Task<List<CustomerDTO>> GetAllAsync()
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                return await context.Set<TblKhachHang>()
                    .OrderByDescending(kh => kh.MaKhachHang)
                    .Select(kh => new CustomerDTO
                    {
                        MaKhachHang = kh.MaKhachHang,
                        TenKhachHang = kh.TenKhachHang,
                        SDT = kh.Sdt,
                        Email = kh.Email,
                        DiaChi = kh.DiaChi,
                        TrangThai = kh.TrangThai
                    })
                    .ToListAsync();
            }
        }

        // 2. Tìm kiếm khách hàng
        public async Task<List<CustomerDTO>> SearchAsync(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return await GetAllAsync();
            }
            tuKhoa = tuKhoa.Trim();
            string tuKhoaKhongDauGach = tuKhoa.Replace("-", string.Empty);
            string digitsOnly = new string(tuKhoa.Where(char.IsDigit).ToArray());
            bool hasDigits = int.TryParse(digitsOnly, out int maKH);
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                var danhSach = context.Set<TblKhachHang>();
                return await danhSach
                    .Where(kh => (hasDigits && kh.MaKhachHang == maKH) ||
                    kh.MaKhachHang.ToString().Contains(tuKhoa) ||
                    kh.TenKhachHang.Contains(tuKhoa) ||
                    (kh.Sdt != null && (kh.Sdt.Contains(tuKhoa) || kh.Sdt.Contains(tuKhoaKhongDauGach))))
                .OrderByDescending(kh => kh.MaKhachHang)
                .Select(kh => new CustomerDTO
                {
                    MaKhachHang = kh.MaKhachHang,
                    TenKhachHang = kh.TenKhachHang,
                    SDT = kh.Sdt,
                    Email = kh.Email,
                    DiaChi = kh.DiaChi,
                    TrangThai = kh.TrangThai
                })
                .ToListAsync();
            }
        }

        // 3. Kiểm tra trùng số điện thoại
        public async Task<bool> IsPhoneExistsAsync(string sdt, int? excludeMaKH = null)
        {
            if (string.IsNullOrWhiteSpace(sdt))
                return false;

            string normalized = sdt.Trim();

            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                return await context.Set<TblKhachHang>()
                    .AnyAsync(kh =>
                        kh.Sdt == normalized &&
                        (!excludeMaKH.HasValue || kh.MaKhachHang != excludeMaKH.Value));
            }
        }

        public async Task<bool> IsEmailExistsAsync(string email, int? excludeMaKH = null)
        {
            string e = (email ?? "").Trim();
            if (e.Length == 0) return false;
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                return await context.Set<TblKhachHang>().AnyAsync(kh => kh.Email == e && (!excludeMaKH.HasValue || kh.MaKhachHang != excludeMaKH.Value));
            }
        }

        // 4. Thêm khách hàng mới
        public async Task AddAsync(CustomerDTO dto)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                var entity = new TblKhachHang
                {
                    TenKhachHang = dto.TenKhachHang.Trim(),
                    Sdt = string.IsNullOrWhiteSpace(dto.SDT) ? null : dto.SDT.Trim(),
                    Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
                    DiaChi = string.IsNullOrWhiteSpace(dto.DiaChi) ? null : dto.DiaChi.Trim(),
                    TrangThai = string.IsNullOrWhiteSpace(dto.TrangThai) ? "Hoạt động" : dto.TrangThai.Trim()
                };

                context.Set<TblKhachHang>().Add(entity);
                await context.SaveChangesAsync();
            }
        }
        public async Task<int> GetNextMaKhachHangAsync()
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                // Lấy tên bảng thực tế được EF Core ánh xạ cho TblKhachHang
                var tableName = context.Model.FindEntityType(typeof(TblKhachHang))?.GetTableName() ?? "tblKhachHang";

                // Truy vấn trực tiếp giá trị IDENTITY hiện tại của bảng
                var conn = context.Database.GetDbConnection();
                if (conn.State != System.Data.ConnectionState.Open)
                    await conn.OpenAsync();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"SELECT CAST(ISNULL(IDENT_CURRENT('{tableName}'), 0) AS INT)";
                var result = await cmd.ExecuteScalarAsync();

                int currentIdentity = Convert.ToInt32(result);

                // Kiểm tra nếu bảng chưa có dữ liệu lần nào (IDENTITY = 1 nhưng chưa có dòng nào)
                bool hasAnyRow = await context.Set<TblKhachHang>().AnyAsync();
                if (!hasAnyRow && currentIdentity == 1)
                    return 1;

                return currentIdentity + 1;
            }
        }

        // 5. Cập nhật thông tin khách hàng
        public async Task UpdateAsync(CustomerDTO dto)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                var entity = await context.Set<TblKhachHang>()
                    .FindAsync(dto.MaKhachHang);

                if (entity == null) throw new InvalidOperationException("Không tìm thấy khách hàng cần cập nhật.");
                if (entity != null)
                {
                    entity.TenKhachHang = dto.TenKhachHang.Trim();
                    entity.Sdt = string.IsNullOrWhiteSpace(dto.SDT) ? null : dto.SDT.Trim();
                    entity.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
                    entity.DiaChi = string.IsNullOrWhiteSpace(dto.DiaChi) ? null : dto.DiaChi.Trim();
                    if (!string.IsNullOrWhiteSpace(dto.TrangThai))
                        entity.TrangThai = dto.TrangThai.Trim();

                    await context.SaveChangesAsync();
                }
            }
        }
        public async Task DeleteAsync(int maKhachHang)
        {
            using AppDbContext context = _contextFactory.CreateDbContext();
            var khachHang = await context.Set<TblKhachHang>()
                .FirstOrDefaultAsync(kh => kh.MaKhachHang == maKhachHang);

            if (khachHang == null)
            {
                throw new Exception("Không tìm thấy khách hàng cần xóa.");
            }

            if (await context.TblHoaDons.AnyAsync(h => h.MaKhachHang == maKhachHang))
                throw new InvalidOperationException("Khách hàng đã phát sinh giao dịch, không được xóa. Hãy chuyển sang trạng thái ngừng.");
            context.Set<TblKhachHang>().Remove(khachHang);
            await context.SaveChangesAsync();
        }
        public async Task<bool> DaCoGiaoDichAsync(int ma)
        {
            using AppDbContext context = _contextFactory.CreateDbContext();
            return await context.TblHoaDons.AnyAsync(h => h.MaKhachHang == ma);
        }

        public async Task DatTrangThaiAsync(int ma, string trangThai)
        {
            using AppDbContext context = _contextFactory.CreateDbContext();
            var kh = await context.Set<TblKhachHang>().FindAsync(ma) ?? throw new InvalidOperationException("Không tìm thấy khách hàng.");
            kh.TrangThai = trangThai;
            await context.SaveChangesAsync();
        }

        // Lịch sử mua hàng đầy đủ: từng đơn kèm tên sản phẩm, màu/cỡ, số lượng, đơn giá
        public async Task<LichSuKhachDTO?> LayLichSuChiTietAsync(int maKhachHang)
        {
            using AppDbContext db = _contextFactory.CreateDbContext();
            var kh = await db.TblKhachHangs.AsNoTracking().FirstOrDefaultAsync(k => k.MaKhachHang == maKhachHang);
            if (kh == null) return null;
            var hds = await db.TblHoaDons.AsNoTracking().Where(h => h.MaKhachHang == maKhachHang).OrderByDescending(h => h.NgayLap).ToListAsync();
            var ids = hds.Select(h => h.MaHoaDon).ToList();
            var ct = await db.TblChiTietBans.AsNoTracking().Where(c => ids.Contains(c.MaHoaDon))
                .Select(c => new
                {
                    c.MaHoaDon, c.SoLuong, c.DonGiaBan, c.ThanhTien,
                    SanPham = c.MaBienTheNavigation.MaSanPhamNavigation.TenSanPham,
                    Mau = c.MaBienTheNavigation.MaMauSacNavigation.TenMauSac, Co = c.MaBienTheNavigation.MaKichCoNavigation.TenKichCo
                }).ToListAsync();
            int soPhieuDoi = await db.TblPhieuDoiTras.CountAsync(p => ids.Contains(p.MaHoaDon) && p.TrangThai != "DaHuy");

            var don = hds.Select(h =>
            {
                var dong = ct.Where(c => c.MaHoaDon == h.MaHoaDon).Select(c => new DongLichSuDTO
                {
                    SanPham = c.SanPham, MauCo = c.Mau + " / " + c.Co, SoLuong = c.SoLuong, DonGia = c.DonGiaBan, ThanhTien = c.ThanhTien ?? c.SoLuong * c.DonGiaBan
                }).ToList();
                return new DonLichSuDTO
                {
                    MaHoaDon = h.MaHoaDon, NgayLap = h.NgayLap, TrangThai = h.TrangThai, GiamGia = h.GiamGia, TongTien = h.TongTien,
                    PhuongThuc = h.PhuongThucThanhToan ?? "", SoLuong = dong.Sum(d => d.SoLuong), Dong = dong
                };
            }).ToList();
            var xong = don.Where(d => d.TrangThai == "DaHoanTat").ToList();
            return new LichSuKhachDTO
            {
                MaKhachHang = kh.MaKhachHang, Ten = kh.TenKhachHang, TrangThai = kh.TrangThai, Sdt = kh.Sdt, Email = kh.Email, DiaChi = kh.DiaChi,
                TongDonHoanTat = xong.Count, TongChiTieu = xong.Sum(d => d.TongTien), SoPhieuDoi = soPhieuDoi, Don = don
            };
        }

        public async Task<CustomerPurchaseHistoryViewDTO?> GetPurchaseHistoryViewAsync(int maKhachHang)
        {
            using AppDbContext context = _contextFactory.CreateDbContext();

            var khachHang = await context.Set<TblKhachHang>()
                .AsNoTracking()
                .FirstOrDefaultAsync(kh => kh.MaKhachHang == maKhachHang);

            if (khachHang == null)
                return null;

            var hoaDons = await context.Set<TblHoaDon>()
                .AsNoTracking()
                .Where(hd => hd.MaKhachHang == maKhachHang)
                .OrderByDescending(hd => hd.NgayLap)
                .ToListAsync();

            var maHoaDonList = hoaDons.Select(hd => hd.MaHoaDon).ToList();

            var chiTietRows = await (
                from ct in context.Set<TblChiTietBan>().AsNoTracking()
                join bt in context.Set<TblBienThe>().AsNoTracking()
                    on ct.MaBienThe equals bt.MaBienThe
                where maHoaDonList.Contains(ct.MaHoaDon)
                select new
                {
                    ct.MaHoaDon,
                    ct.SoLuong,
                    ct.ThanhTien,
                    bt.MaBienThe,
                    bt.MaSanPham,
                    bt.MaMauSac,
                    bt.MaKichCo
                })
                .ToListAsync();

            var items = hoaDons.Select(hd =>
            {
                var ctCuaHoaDon = chiTietRows.Where(x => x.MaHoaDon == hd.MaHoaDon).ToList();
                var dauTien = ctCuaHoaDon.FirstOrDefault();

                string moTaSp = dauTien == null
                    ? (string.IsNullOrWhiteSpace(hd.GhiChu) ? "Không có chi tiết sản phẩm" : hd.GhiChu!)
                    : ctCuaHoaDon.Count == 1
                        ? $"SP #{dauTien.MaSanPham} · Màu #{dauTien.MaMauSac} · Cỡ #{dauTien.MaKichCo}"
                        : $"SP #{dauTien.MaSanPham} · Màu #{dauTien.MaMauSac} · Cỡ #{dauTien.MaKichCo} (+{ctCuaHoaDon.Count - 1} dòng khác)";

                int tongSl = ctCuaHoaDon.Sum(x => x.SoLuong);

                return new CustomerOrderHistoryItemDTO
                {
                    MaHoaDon = hd.MaHoaDon,
                    NgayLap = hd.NgayLap,
                    MoTaSanPham = moTaSp,
                    SoLuong = tongSl,
                    TongTien = hd.TongTien,
                    TrangThai = hd.TrangThai
                };
            }).ToList();

            int soLanDoiTra = hoaDons.Count(hd =>
                (!string.IsNullOrWhiteSpace(hd.LoaiHoaDon) && hd.LoaiHoaDon.Contains("Đổi", StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(hd.LoaiHoaDon) && hd.LoaiHoaDon.Contains("Trả", StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(hd.TrangThai) && hd.TrangThai.Contains("Đổi", StringComparison.OrdinalIgnoreCase)));

            return new CustomerPurchaseHistoryViewDTO
            {
                MaKhachHang = khachHang.MaKhachHang,
                TenKhachHang = khachHang.TenKhachHang,
                TrangThaiKhachHang = khachHang.TrangThai,
                SDT = khachHang.Sdt,
                Email = khachHang.Email,
                DiaChi = khachHang.DiaChi,
                TongDon = hoaDons.Count,
                TongChiTieu = hoaDons.Sum(hd => hd.TongTien),
                SoLanDoiTra = soLanDoiTra,
                DonHangs = items
            };
        }
    }
}
