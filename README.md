# LUMINA – HỆ THỐNG QUẢN LÝ CỬA HÀNG THỜI TRANG

## 1. Giới thiệu

LUMINA là phần mềm quản lý cửa hàng thời trang được xây dựng bằng C# Windows Forms và SQL Server.

Hệ thống hỗ trợ quản lý:
- Sản phẩm và biến thể sản phẩm.
- Danh mục, màu sắc, kích thước và thương hiệu.
- Khách hàng và nhà cung cấp.
- Nhập hàng và quản lý tồn kho.
- Bán hàng và hóa đơn.
- Đổi trả sản phẩm.
- Thống kê và báo cáo.

Dự án được phát triển theo hình thức làm việc nhóm, mỗi thành viên phụ trách một hoặc nhiều module chức năng.

## 2. Công nghệ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ | C# |
| Giao diện | Windows Forms |
| Framework | .NET 10 |
| Cơ sở dữ liệu | Microsoft SQL Server |
| ORM | Entity Framework Core 10 |
| IDE | Visual Studio |
| Quản lý mã nguồn | Git và GitHub |

## 3. Cấu trúc dự án

```text
NHOM5-LUMINA-HeThongQuanLyCuaHangQuanAo/
│
├── Database/
│   ├── LuminaDB.sql        (1/2: tạo cấu trúc database)
│   └── LuminaData.sql      (2/2: dữ liệu mẫu)
│
├── LuminaApp/
│   ├── DAL/
│   │   ├── Entities/
│   │   ├── Repositories/
│   │   ├── AppDbContext.cs
│   │   └── DatabaseChecker.cs
│   │
│   ├── DTO/
│   │
│   ├── BLL/
│   │
│   ├── GUI/
│   │   ├── Login/
│   │   ├── Shared/
│   │   └── Views/
│   │
│   ├── Helpers/
│   │
│   ├── appsettings.example.json
│   ├── Form1.cs
│   ├── Program.cs
│   └── LuminaApp.csproj
│
├── .gitignore
└── README.md
```

### Vai trò các tầng

Dự án sử dụng mô hình 3 tầng:

- **GUI (Presentation Layer):** Xây dựng giao diện và tiếp nhận thao tác từ người dùng.
- **BLL (Business Logic Layer):** Xử lý nghiệp vụ và kiểm tra dữ liệu.
- **DAL (Data Access Layer):** Làm việc với cơ sở dữ liệu thông qua Entity Framework Core.

**DTO:** Là các lớp đối tượng dùng để truyền dữ liệu giữa các tầng.

Quy tắc: Không viết trực tiếp câu lệnh truy vấn database trong GUI. Các thao tác dữ liệu cần đi qua BLL và DAL.

## 4. Yêu cầu môi trường

Trước khi chạy dự án, thành viên cần cài đặt:

1. Visual Studio có hỗ trợ phát triển ứng dụng .NET.
2. .NET 10 SDK.
3. Microsoft SQL Server.
4. SQL Server Management Studio (SSMS).
5. Git.

## 5. Hướng dẫn cài đặt và chạy dự án

### Bước 1: Clone repository

Mở Terminal hoặc Git Bash và chạy:

```bash
git clone https://github.com/nguyenlinhdo2006-cmd/NHOM5-LUMINA-HeThongQuanLyCuaHangQuanAo.git
```

Di chuyển vào thư mục dự án:

```bash
cd NHOM5-LUMINA-HeThongQuanLyCuaHangQuanAo
```

### Bước 2: Tạo cơ sở dữ liệu

1. Mở SQL Server Management Studio (SSMS).
2. Kết nối SQL Server bằng Windows Authentication.
3. Mở và chạy file `Database/LuminaDB.sql` trước: tạo database `LuminaDB`, 16 bảng, ràng buộc và chỉ mục.
4. Tiếp theo mở và chạy `Database/LuminaData.sql` để nạp dữ liệu mẫu (tài khoản, sản phẩm, phiếu nhập, hóa đơn...).
5. Đăng nhập lần đầu bằng tài khoản mẫu `admin`, `kho01`, `banhang01` hoặc `ketoan01` với mật khẩu `Lumina@123`.
6. Cơ sở dữ liệu không dùng trigger/stored procedure/view; nghiệp vụ nằm ở tầng BLL/DAL của ứng dụng.

**Lưu ý:** Chỉ chạy script trên cơ sở dữ liệu mới, chưa được tạo trước đó. Không chạy lại script một cách tùy tiện trên database đang có dữ liệu.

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

Không đưa file `appsettings.json` chứa cấu hình cá nhân hoặc thông tin nhạy cảm lên GitHub.

### Bước 4: Mở và chạy ứng dụng

1. Mở file solution `.sln` bằng Visual Studio.
2. Chọn project `LuminaApp` làm Startup Project.
3. Chờ NuGet restore hoàn tất.
4. Kiểm tra cấu hình kết nối database.
5. Nhấn `F5` để chạy chương trình.

## 6. Phân công thành viên

Mỗi thành viên làm việc trên nhánh Git riêng.

| Thành viên | Nhánh Git |
|---|---|
| Ngo | `Ngo` |
| Duyen | `Duyen` |
| Linh | `Linh` |
| Van | `Van` |
| Thu | `Thu` |

Không tự ý push trực tiếp lên nhánh `main`.

## 7. Quy trình làm việc với Git

### 7.1. Lần đầu lấy dự án

Clone repository theo hướng dẫn ở mục 5.

Sau đó chuyển sang nhánh cá nhân. Ví dụ thành viên Ngo:

```bash
git switch -c Ngo
git push -u origin Ngo
```

Các thành viên khác thay `Ngo` bằng tên nhánh được phân công.

Nếu nhánh cá nhân đã tồn tại trên GitHub, sử dụng:

```bash
git fetch origin
git switch Ngo
git pull origin Ngo
```

### 7.2. Trước khi bắt đầu code

Cập nhật nhánh cá nhân:

```bash
git switch Ngo
git pull origin Ngo
```

Khi cần cập nhật những thay đổi mới nhất từ nhánh `main`:

```bash
git fetch origin
git merge origin/main
```

Nếu có xung đột, cần xử lý và kiểm tra lại trước khi tiếp tục.

### 7.3. Sau khi hoàn thành công việc

Kiểm tra các file đã thay đổi:

```bash
git status
```

Thêm và commit code:

```bash
git add .
git commit -m "Hoan thanh module quan ly ..."
```

Đẩy code lên nhánh cá nhân:

```bash
git push origin Ngo
```

### 7.4. Tích hợp code vào main

1. Truy cập repository trên GitHub.
2. Tạo Pull Request từ nhánh cá nhân vào `main`.
3. Kiểm tra các thay đổi.
4. Thành viên phụ trách tích hợp xem xét và xử lý xung đột nếu có.
5. Chỉ merge khi code đã được kiểm tra.

**Lưu ý:** Không tự ý push trực tiếp lên `main` hoặc merge Pull Request khi chưa được nhóm thống nhất.

## 8. Quy định khi phát triển code

Để tránh xung đột và giữ dự án thống nhất, các thành viên cần tuân thủ:

- Giữ nguyên cấu trúc thư mục hiện tại.
- Không tự ý đổi tên class, file hoặc phương thức đang được module khác sử dụng.
- Tuân thủ mô hình GUI – BLL – DAL.
- Không đưa thông tin kết nối database cá nhân lên GitHub.
- Không xóa hoặc sửa code của thành viên khác khi chưa trao đổi.
- Kiểm tra Build Solution trước khi commit.
- Đặt tên class, phương thức và biến rõ ràng, thống nhất.
- Trao đổi với nhóm trước khi thay đổi cấu trúc database hoặc các bảng dùng chung.

## 9. Trạng thái dự án

Dự án đang trong quá trình phát triển và tích hợp các chức năng.

| Module | Trạng thái |
|---|---|
| Đăng nhập và giao diện chính | Đang phát triển |
| Nhà cung cấp | Đã hoàn thành chức năng cơ bản |
| Sản phẩm và biến thể | Chưa hoàn thành |
| Khách hàng | Chưa hoàn thành |
| Nhập hàng | Chưa hoàn thành |
| Bán hàng | Chưa hoàn thành |
| Đổi trả | Chưa hoàn thành |
| Thống kê và báo cáo | Chưa hoàn thành |

Trạng thái sẽ được cập nhật trong quá trình phát triển dự án.

## 10. Liên hệ và phối hợp nhóm

Mọi thành viên cần trao đổi với nhóm trước khi thay đổi các thành phần dùng chung như database, Entity, DTO, BLL và cấu hình dự án.

Mục tiêu là đảm bảo các module có thể tích hợp với nhau và toàn bộ hệ thống hoạt động thống nhất.