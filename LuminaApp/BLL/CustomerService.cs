using LuminaApp.DAL.Entities;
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
            return await _repository.GetAllAsync();
        }

        public async Task<List<CustomerDTO>> SearchAsync(string keyword)
        {
            return await _repository.SearchAsync(keyword);
        }

        public async Task AddAsync(CustomerDTO customer)
        {
            string error = await ValidateAsync(customer, isUpdate: false);
            if (!string.IsNullOrEmpty(error))
                throw new ArgumentException(error);

            if (string.IsNullOrWhiteSpace(customer.TrangThai))
                customer.TrangThai = "Hoạt động";

            await _repository.AddAsync(customer);
        }

        public async Task UpdateAsync(CustomerDTO customer)
        {
            string error = await ValidateAsync(customer, isUpdate: true);
            if (!string.IsNullOrEmpty(error))
                throw new ArgumentException(error);

            if (string.IsNullOrWhiteSpace(customer.TrangThai))
                customer.TrangThai = "Hoạt động";

            await _repository.UpdateAsync(customer);
        }

        public async Task DeleteAsync(int maKhachHang)
        {
            if (maKhachHang <= 0)
                throw new ArgumentException("Khách hàng không hợp lệ!");

            await _repository.DeleteAsync(maKhachHang);
        }

        private async Task<string> ValidateAsync(CustomerDTO customer, bool isUpdate)
        {
            if (isUpdate && customer.MaKhachHang <= 0)
                return "Vui lòng chọn khách hàng cần cập nhật!";

            if (string.IsNullOrWhiteSpace(customer.TenKhachHang))
                return "Vui lòng nhập tên khách hàng!";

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
            }

            return string.Empty;
        }
        public async Task<CustomerPurchaseHistoryViewDTO?> GetPurchaseHistoryViewAsync(int maKhachHang)
        {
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