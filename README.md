# LUMINA – Hệ thống quản lý cửa hàng thời trang

## 1. Giới thiệu

LUMINA là phần mềm quản lý cửa hàng thời trang được xây dựng bằng C# Windows Forms và SQL Server.

Dự án hỗ trợ quản lý sản phẩm, biến thể sản phẩm, khách hàng, nhà cung cấp, nhập hàng, bán hàng, đổi trả và thống kê báo cáo.

## 2. Công nghệ sử dụng

- Ngôn ngữ: C#
- Giao diện: Windows Forms
- Framework: .NET 10
- Cơ sở dữ liệu: Microsoft SQL Server
- ORM: Entity Framework Core 10
- IDE: Visual Studio

## 3. Cấu trúc dự án

```text
NHOM5-LUMINA-HeThongQuanLyCuaHangQuanAo/
│
├── Database/
│   └── LuminaDB.sql
│
├── LuminaApp/
│   ├── DAL/
│   │   ├── Entities/
│   │   ├── AppDbContext.cs
│   │   └── DatabaseChecker.cs
│   │
│   ├── appsettings.example.json
│   ├── Program.cs
│   └── LuminaApp.csproj
│
├── .gitignore
└── README.md
```

## 4. Hướng dẫn cài đặt và chạy dự án

### Bước 1: Clone repository

```bash
git clone https://github.com/nguyenlinhdo2006-cmd/NHOM5-LUMINA-HeThongQuanLyCuaHangQuanAo.git
```

### Bước 2: Tạo cơ sở dữ liệu

1. Mở SQL Server Management Studio (SSMS).
2. Kết nối SQL Server bằng Windows Authentication.
3. Mở file `Database/LuminaDB.sql`.
4. Chạy script để tạo cơ sở dữ liệu `LuminaDB`.

Lưu ý: Chỉ chạy script trên cơ sở dữ liệu mới, chưa được tạo trước đó.

### Bước 3: Cấu hình chuỗi kết nối

1. Mở thư mục `LuminaApp`.
2. Sao chép file `appsettings.example.json`.
3. Đổi tên bản sao thành `appsettings.json`.
4. Mở file và thay `YOUR_SERVER_NAME` bằng tên SQL Server instance trên máy cá nhân.

Ví dụ:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=LuminaDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Không đưa file `appsettings.json` chứa cấu hình cá nhân lên GitHub.

### Bước 4: Mở và chạy ứng dụng

1. Mở solution bằng Visual Studio.
2. Chọn project `LuminaApp` làm Startup Project.
3. Chờ NuGet restore hoàn tất.
4. Nhấn `F5` để chạy chương trình.

## 5. Phân công thành viên

Dự án được phát triển theo mô hình làm việc nhóm, mỗi thành viên phụ trách các module chức năng riêng.

| Thành viên | Nhánh Git |
|---|---|
| Ngo | Ngo |
| Duyen | Duyen |
| Linh | Linh |
| Van | Van |
| Thu | Thu |

## 6. Quy trình làm việc với Git

- Mỗi thành viên làm việc trên nhánh cá nhân.
- Commit những thay đổi thuộc phạm vi mình phụ trách.
- Push code lên nhánh cá nhân.
- Tạo Pull Request để đề xuất tích hợp vào `main`.
- Không tự ý push trực tiếp lên nhánh `main`.

## 7. Trạng thái dự án

Dự án đang trong quá trình phát triển và tích hợp các chức năng quản lý cửa