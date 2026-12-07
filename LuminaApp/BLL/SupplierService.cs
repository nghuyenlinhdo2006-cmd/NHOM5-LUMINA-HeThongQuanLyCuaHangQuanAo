using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;
using LuminaApp.DAL.Entities;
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
            var danhSach = await _supplierRepository.SearchAsync(tuKhoa);

            List<SupplierDTO> ketQua = new List<SupplierDTO>();

            foreach (var ncc in danhSach)
            {
                ketQua.Add(ChuyenSangDTO(ncc));
            }

            return ketQua;
        }

        // 3. Thêm nhà cung cấp
        public async Task AddAsync(SupplierDTO ncc)
        {
            ncc.TrangThai = "Đang hoạt động";

            var nhaCungCap = ChuyenSangEntity(ncc);

            await _supplierRepository.AddAsync(nhaCungCap);
        }

        // 4. Cập nhật nhà cung cấp
        public async Task UpdateAsync(SupplierDTO ncc)
        {
            var nhaCungCap = ChuyenSangEntity(ncc);

            await _supplierRepository.UpdateAsync(nhaCungCap);
        }

        // 5. Ngừng hoạt động nhà cung cấp
        public async Task NgungHoatDongAsync(int maNCC)
        {
            await _supplierRepository.NgungHoatDongAsync(maNCC);
        }
    }
}

