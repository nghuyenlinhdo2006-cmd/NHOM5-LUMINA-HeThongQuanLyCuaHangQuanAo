using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;
using LuminaApp.DAL.Entities;
using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using LuminaApp.DTO;

namespace LuminaApp.BLL
{
    public class SupplierService
    {
        private readonly SupplierRepository _supplierRepository;

        public SupplierService(SupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        public Task<int> LayMaTiepTheoAsync() => _supplierRepository.LayMaTiepTheoAsync();

        // Chuyển Entity sang DTO
        private SupplierDTO ChuyenSangDTO(TblNhaCungCap ncc)
        {
            SupplierDTO dto = new SupplierDTO();

            dto.MaNhaCungCap = ncc.MaNhaCungCap;
            dto.TenNhaCungCap = ncc.TenNhaCungCap;

            if (ncc.Sdt != null)
            {
                dto.Sdt = ncc.Sdt;
            }
            else
            {
                dto.Sdt = "";
            }

            if (ncc.DiaChi != null)
            {
                dto.DiaChi = ncc.DiaChi;
            }
            else
            {
                dto.DiaChi = "";
            }

            if (ncc.Email != null)
            {
                dto.Email = ncc.Email;
            }
            else
            {
                dto.Email = "";
            }

            dto.TrangThai = ncc.TrangThai;

            return dto;
        }

        // Chuyển DTO sang Entity
        private TblNhaCungCap ChuyenSangEntity(SupplierDTO ncc)
        {
            return new TblNhaCungCap
            {
                MaNhaCungCap = ncc.MaNhaCungCap,
                TenNhaCungCap = ncc.TenNhaCungCap,
                Sdt = ncc.Sdt,
                DiaChi = ncc.DiaChi,
                Email = ncc.Email,
                TrangThai = ncc.TrangThai
            };
        }

        // 1. Lấy danh sách nhà cung cấp
        public async Task<List<SupplierDTO>> GetAllAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.NhaCungCap);
            var danhSach = await _supplierRepository.GetAllAsync();

            List<SupplierDTO> ketQua = new List<SupplierDTO>();

            foreach (var ncc in danhSach)
            {
                ketQua.Add(ChuyenSangDTO(ncc));
            }

            return ketQua;
        }

        // 2. Tìm kiếm nhà cung cấp
        public async Task<List<SupplierDTO>> SearchAsync(string tuKhoa)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.NhaCungCap);
            var danhSach = await _supplierRepository.SearchAsync(tuKhoa);
            if (!string.IsNullOrWhiteSpace(tuKhoa))   // bổ sung kết quả khớp không phân biệt dấu / hoa thường
            {
                var them = (await _supplierRepository.GetAllAsync()).Where(n => (VanBan.Khop(n.TenNhaCungCap, tuKhoa) || VanBan.Khop(n.Sdt, tuKhoa)) && danhSach.All(d => d.MaNhaCungCap != n.MaNhaCungCap));
                danhSach = danhSach.Concat(them).ToList();
            }

            List<SupplierDTO> ketQua = new List<SupplierDTO>();

            foreach (var ncc in danhSach)
            {
                ketQua.Add(ChuyenSangDTO(ncc));
            }

            return ketQua;
        }

        private async Task KiemTraAsync(SupplierDTO ncc, int? boQua)
        {
            ncc.TenNhaCungCap = (ncc.TenNhaCungCap ?? "").Trim();
            if (ncc.TenNhaCungCap.Length == 0) throw new InvalidOperationException("Vui lòng nhập tên nhà cung cấp.");
            if (ncc.TenNhaCungCap.Length > 150) throw new InvalidOperationException("Tên nhà cung cấp tối đa 150 ký tự.");
            ncc.Sdt = (ncc.Sdt ?? "").Replace(" ", "").Trim();
            ncc.Email = (ncc.Email ?? "").Trim();
            ncc.DiaChi = (ncc.DiaChi ?? "").Trim();
            if (ncc.DiaChi.Length > 255) throw new InvalidOperationException("Địa chỉ tối đa 255 ký tự.");
            if (ncc.Email.Length > 0 && (ncc.Email.Length > 100 || !System.Text.RegularExpressions.Regex.IsMatch(ncc.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")))
                throw new InvalidOperationException("Email không hợp lệ.");
            if (ncc.Sdt.Length > 0)
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(ncc.Sdt, @"^0\d{9,10}$"))
                    throw new InvalidOperationException("Số điện thoại không hợp lệ (10-11 số, bắt đầu bằng 0).");
                var ds = await _supplierRepository.GetAllAsync();
                if (ds.Any(x => x.Sdt == ncc.Sdt && x.MaNhaCungCap != boQua))
                    throw new InvalidOperationException("Số điện thoại đã tồn tại ở nhà cung cấp khác.");
            }
        }

        // 3. Thêm nhà cung cấp
        public async Task AddAsync(SupplierDTO ncc)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.NhaCungCap);
            await KiemTraAsync(ncc, null);
            ncc.TrangThai = "Đang hoạt động";

            var nhaCungCap = ChuyenSangEntity(ncc);

            await _supplierRepository.AddAsync(nhaCungCap);
        }

        // 4. Cập nhật nhà cung cấp
        public async Task UpdateAsync(SupplierDTO ncc)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.NhaCungCap);
            await KiemTraAsync(ncc, ncc.MaNhaCungCap);
            var nhaCungCap = ChuyenSangEntity(ncc);

            await _supplierRepository.UpdateAsync(nhaCungCap);
        }

        // 5. Ngừng hoạt động nhà cung cấp
        public async Task NgungHoatDongAsync(int maNCC)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.NhaCungCap);
            await _supplierRepository.NgungHoatDongAsync(maNCC);
        }
    }
}

