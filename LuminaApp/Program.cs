//namespace LuminaApp
//{
//    internal static class Program
//    {
//        /// <summary>
//        ///  The main entry point for the application.
//        /// </summary>
//        [STAThread]
//        static void Main()
//        {
//            // To customize application configuration such as set high DPI settings or default font,
//            // see https://aka.ms/applicationconfiguration.
//            ApplicationConfiguration.Initialize();
//            Application.Run(new Form1());
//        }
//    }
//}
using LuminaApp.BLL;
using LuminaApp.DAL.Repositories;
using LuminaApp.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LuminaApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using IHost host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Đọc chuỗi kết nối từ appsettings.json
                    string connectionString =
                        context.Configuration.GetConnectionString("DefaultConnection")
                        ?? throw new InvalidOperationException(
                            "Không tìm thấy chuỗi kết nối DefaultConnection.");

                    // Đăng ký AppDbContext vào hệ thống DI
                   
                    services.AddDbContextFactory<AppDbContext>(options =>
                        options.UseSqlServer(connectionString));

                    // Đăng ký DatabaseChecker
                    services.AddScoped<DatabaseChecker>();

                    // Đăng ký SupplierRepository
                    services.AddScoped<SupplierRepository>();

                    // Đăng ký SupplierService
                    services.AddScoped<SupplierService>();

                    // Đăng ký CustomerRepository & CustomerService
                    services.AddScoped<CustomerRepository>();
                    services.AddScoped<CustomerService>();

                    // Nếu có mở ucCustomers thông qua DI thì đăng ký thêm:
                    services.AddTransient<LuminaApp.GUI.ucCustomers>();

                    // Đăng ký Form1
                    services.AddTransient<Form1>();
                })
                .Build();

            // Tạo phạm vi sử dụng dịch vụ
            using IServiceScope scope = host.Services.CreateScope();

            // Lấy Form1 từ DI
            Form1 form = scope.ServiceProvider.GetRequiredService<Form1>();

            // Khởi chạy giao diện
            Application.Run(form);
            //Application.Run(new Form1());
        }
    }
}
