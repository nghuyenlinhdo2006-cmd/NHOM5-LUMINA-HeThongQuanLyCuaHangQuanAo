using LuminaApp.DAL.Entities;
using LuminaApp.Common;
using LuminaApp.DAL.Repositories;
using LuminaApp.DTO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace LuminaApp.BLL
{
    public class CustomerService
    {
        private readonly CustomerRepository _repository;

        public CustomerService(CustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CustomerDTO>> GetAllAsync()
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.KhachHang);
            return await _repository.GetAllAsync();
        }

        public async Task<List<CustomerDTO>> SearchAsync(string keyword)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.KhachHang);
            var theoDb = await _repository.SearchAsync(keyword);
            if (string.IsNullOrWhiteSpace(keyword)) return theoDb;
            // bổ sung kết quả khớp không phân biệt dấu / hoa thường (vd "nguyen" khớp "Nguyễn")
            var tatCa = await _repository.GetAllAsync();
            var them = tatCa.Where(k => VanBan.Khop(k.TenKhachHang, keyword) || VanBan.Khop(k.SDT, keyword)).Where(k => theoDb.All(d => d.MaKhachHang != k.MaKhachHang));
            return theoDb.Concat(them).OrderByDescending(k => k.MaKhachHang).ToList();
        }

        public async Task AddAsync(CustomerDTO customer)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.KhachHang);
            string error = await ValidateAsync(customer, isUpdate: false);
            if (!string.IsNullOrEmpty(error))
                throw new ArgumentException(error);

            if (string.IsNullOrWhiteSpace(customer.TrangThai))
                customer.TrangThai = "Hoạt động";

            await _repository.AddAsync(customer);
        }

        public async Task UpdateAsync(CustomerDTO customer)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.KhachHang);
            string error = await ValidateAsync(customer, isUpdate: true);
            if (!string.IsNullOrEmpty(error))
                throw new ArgumentException(error);

            if (string.IsNullOrWhiteSpace(customer.TrangThai))
                customer.TrangThai = "Hoạt động";

            await _repository.UpdateAsync(customer);
        }

        public async Task DeleteAsync(int maKhachHang)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.KhachHang);
            if (maKhachHang <= 0)
                throw new ArgumentException("Khách hàng không hợp lệ!");

            await _repository.DeleteAsync(maKhachHang);
        }

        // Chưa có giao dịch -> xóa hẳn; đã có -> chuyển Ngừng hoạt động (giữ lịch sử). Trả về true nếu xóa thật.
        public async Task<bool> XoaHoacNgungAsync(int maKhachHang)
        {
            PhienDangNhap.YeuCauQuyenGhi(ChucNang.KhachHang);
            if (maKhachHang <= 0) throw new ArgumentException("Khách hàng không hợp lệ!");
            if (await _repository.DaCoGiaoDichAsync(maKhachHang))
            {
                await _repository.DatTrangThaiAsync(maKhachHang, "Ngừng hoạt động");
                return false;
            }
            await _repository.DeleteAsync(maKhachHang);
            return true;
        }

        private async Task<string> ValidateAsync(CustomerDTO customer, bool isUpdate)
        {
            if (isUpdate && customer.MaKhachHang <= 0)
                return "Vui lòng chọn khách hàng cần cập nhật!";

            if (string.IsNullOrWhiteSpace(customer.TenKhachHang))
                return "Vui lòng nhập tên khách hàng!";

            if (customer.TenKhachHang.Trim().Length > 100) return "Tên khách hàng tối đa 100 ký tự!";
            if ((customer.DiaChi ?? "").Trim().Length > 255) return "Địa chỉ tối đa 255 ký tự!";
            if ((customer.Email ?? "").Trim().Length > 100) return "Email tối đa 100 ký tự!";
            if (!string.IsNullOrWhiteSpace(customer.SDT)) customer.SDT = customer.SDT.Replace(" ", "").Trim();

            if (string.IsNullOrWhiteSpace(customer.SDT)) return "Vui lòng nhập số điện thoại khách hàng!";
            if (!string.IsNullOrWhiteSpace(customer.SDT))
            {
                string cleanPhone = customer.SDT.Replace(" ", "").Trim();
                if (!Regex.IsMatch(cleanPhone, @"^0\d{9,10}$"))
                    return "Số điện thoại không hợp lệ (cần bắt đầu bằng 0 và có 10–11 chữ số)!";

                if (await _repository.IsPhoneExistsAsync(customer.SDT, isUpdate ? customer.MaKhachHang : null))
                    return "Số điện thoại này đã tồn tại ở khách hàng khác!";
            }

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string email = customer.Email.Trim();
                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    return "Email không đúng định dạng!";
                if (await _repository.IsEmailExistsAsync(email, isUpdate ? customer.MaKhachHang : null))
                    return "Email này đã tồn tại ở khách hàng khác!";
            }

            return string.Empty;
        }
        public Task<LichSuKhachDTO?> LayLichSuChiTietAsync(int maKhachHang)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.KhachHang);
            return _repository.LayLichSuChiTietAsync(maKhachHang);
        }

        public async Task<CustomerPurchaseHistoryViewDTO?> GetPurchaseHistoryViewAsync(int maKhachHang)
        {
            PhienDangNhap.YeuCauQuyen(ChucNang.KhachHang);
            if (maKhachHang <= 0)
                return null;

            return await _repository.GetPurchaseHistoryViewAsync(maKhachHang);
        }
        public async Task<int> GetNextMaKhachHangAsync()
        {
            return await _repository.GetNextMaKhachHangAsync();
        }
    }
}