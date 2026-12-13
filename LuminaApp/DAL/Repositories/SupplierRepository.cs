using System;
﻿
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LuminaApp.DAL;
using LuminaApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.DAL.Repositories
{
    public class SupplierRepository
    {
        // Sử dụng DbContextFactory để tạo DbContext riêng cho mỗi thao tác
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public SupplierRepository(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // 1. Lấy danh sách nhà cung cấp
        public async Task<List<TblNhaCungCap>> GetAllAsync()
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                return await context.Set<TblNhaCungCap>()
                    .ToListAsync();
            }
        }

        // Mã sẽ được cấp cho nhà cung cấp tiếp theo (cột IDENTITY không dùng lại mã đã xóa/bỏ qua)
        public async Task<int> LayMaTiepTheoAsync()
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                var cn = context.Database.GetDbConnection();
                await cn.OpenAsync();
                try
                {
                    using var cmd = cn.CreateCommand();
                    cmd.CommandText = "SELECT CAST(IDENT_CURRENT('dbo.tblNhaCungCap') + IDENT_INCR('dbo.tblNhaCungCap') AS int)";
                    return Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }
                finally { await cn.CloseAsync(); }
            }
        }

        // 2. Tìm kiếm nhà cung cấp
        public async Task<List<TblNhaCungCap>> SearchAsync(string tuKhoa)
        {
            // Nếu không nhập từ khóa thì lấy tất cả
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return await GetAllAsync();
            }

            tuKhoa = tuKhoa.Trim();

            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                var danhSach = context.Set<TblNhaCungCap>();

                // Nếu từ khóa là số thì tìm theo mã, tên hoặc số điện thoại
                if (int.TryParse(tuKhoa, out int maNCC))
                {
                    return await danhSach
                        .Where(ncc =>
                            ncc.MaNhaCungCap == maNCC ||
                            ncc.TenNhaCungCap.Contains(tuKhoa) ||
                            (ncc.Sdt != null && ncc.Sdt.Contains(tuKhoa)))
                        .ToListAsync();
                }

                // Nếu không phải số thì tìm theo tên hoặc số điện thoại
                return await danhSach
                    .Where(ncc =>
                        ncc.TenNhaCungCap.Contains(tuKhoa) ||
                        (ncc.Sdt != null && ncc.Sdt.Contains(tuKhoa)))
                    .ToListAsync();
            }
        }

        // 3. Thêm nhà cung cấp
        public async Task AddAsync(TblNhaCungCap nhaCungCap)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                context.Set<TblNhaCungCap>().Add(nhaCungCap);

                await context.SaveChangesAsync();
            }
        }

        // 4. Cập nhật thông tin nhà cung cấp
        public async Task UpdateAsync(TblNhaCungCap nhaCungCap)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                context.Set<TblNhaCungCap>().Update(nhaCungCap);

                await context.SaveChangesAsync();
            }
        }

        // 5. Ngừng hoạt động nhà cung cấp
        public async Task NgungHoatDongAsync(int maNCC)
        {
            using (AppDbContext context = _contextFactory.CreateDbContext())
            {
                var nhaCungCap = await context.Set<TblNhaCungCap>()
                    .FindAsync(maNCC);

                if (nhaCungCap != null)
                {
                    nhaCungCap.TrangThai = "Ngừng hoạt động";

                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
