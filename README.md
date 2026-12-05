# 📱 Hệ Thống Quản Lý Cửa Hàng Điện Thoại

Ứng dụng Desktop được phát triển bằng **C# .NET 10** với Windows Forms, hỗ trợ quản lý toàn bộ hoạt động kinh doanh của cửa hàng bán điện thoại.

## 🎯 Tính Năng Chính

### 📦 Quản Lý Sản Phẩm
- ✅ Xem danh sách sản phẩm
- ✅ Thêm, sửa, xóa sản phẩm
- ✅ Tìm kiếm sản phẩm
- ✅ Quản lý thông số kỹ thuật: RAM, bộ nhớ trong, màn hình, CPU, camera, pin...
- ✅ Quản lý giá nhập, giá bán

### 📊 Quản Lý Kho
- 📋 Theo dõi số lượng tồn kho
- 📋 Cập nhật tồn kho theo từng giao dịch

### 👥 Quản Lý Khách Hàng
- 👤 Lưu thông tin khách hàng
- 👤 Quản lý lịch sử mua hàng

### 💼 Quản Lý Nhân Viên
- 👨‍💼 Quản lý thông tin nhân viên
- 👨‍💼 Phân quyền người dùng

### 🏭 Quản Lý Nhà Cung Cấp & Hàng Sản Xuất
- 🏢 Quản lý thông tin nhà cung cấp
- 📋 Phân loại hàng sản xuất (Apple, Samsung, Xiaomi...)

### 📥 Quản Lý Nhập Hàng
- 📊 Tạo phiếu nhập hàng
- 📝 Theo dõi lịch sử nhập hàng

### 🧾 Quản Lý Hóa Đơn
- 💳 Tạo hóa đơn bán hàng
- 🔍 Lịch sử bán hàng
- 💰 Tính toán doanh thu

### 🔧 Quản Lý Bảo Hành
- ⚙️ Quản lý yêu cầu bảo hành
- 📋 Theo dõi trạng thái bảo hành

### 📈 Thống Kê & Báo Cáo
- 📊 Báo cáo doanh thu
- 📉 Phân tích bán hàng
- 🎯 Thống kê tồn kho

## 🏗️ Kiến Trúc Dự Án

Dự án tuân theo mô hình **N-Tier Architecture**:

```
QuanLyCuaHangDienThoai.sln
├── QLCHDienThoai.DTO          (Data Transfer Object - Lớp dữ liệu)
├── QLCHDienThoai.DAL          (Data Access Layer - Truy cập cơ sở dữ liệu)
├── QLCHDienThoai.BUS          (Business Logic Layer - Logic xử lý)
└── QLCHDienThoai.GUI          (Presentation Layer - Giao diện người dùng)
```

### 📂 Cấu Trúc Thư Mục

**QLCHDienThoai.DTO** - Định nghĩa các class dữ liệu
```
- SanPhamDTO.cs
- KhachHangDTO.cs
- NhanVienDTO.cs
- HoaDonDTO.cs
- ...
```

**QLCHDienThoai.DAL** - Kết nối và truy vấn cơ sở dữ liệu
```
- Database.cs (Quản lý kết nối)
- SanPhamDAL.cs (Truy cập bảng SanPham)
- KhachHangDAL.cs
- ...
```

**QLCHDienThoai.BUS** - Xử lý logic kinh doanh
```
- SanPhamBUS.cs (Xử lý logic sản phẩm)
- KhachHangBUS.cs
- ...
```

**QLCHDienThoai.GUI** - Giao diện người dùng
```
- FrmMain.cs (Form chính)
- FrmSanPham.cs (Quản lý sản phẩm)
- FrmKho.cs (Quản lý kho)
- FrmKhachHang.cs
- ...
```

## 🛠️ Công Nghệ Sử Dụng

| Công Nghệ | Phiên Bản |
|-----------|---------|
| **.NET** | 10 |
| **C#** | Latest |
| **Windows Forms** | .NET 10 |
| **SQL Server** | LocalDB hoặc SQL Server Express |
| **Microsoft.Data.SqlClient** | Latest |

## 📋 Yêu Cầu Hệ Thống

- **OS**: Windows 7 trở lên
- **.NET Runtime**: .NET 10 SDK
- **Database**: SQL Server LocalDB hoặc SQL Server Express
- **RAM**: Tối thiểu 2GB
- **Dung lượng**: ~500MB

## 🚀 Hướng Dẫn Cài Đặt & Chạy

### 1. **Clone Repository**
```bash
git clone https://github.com/trinhminhduc060306-jpg/quanlycuahangbandienthoai.git
cd QuanLyCuaHangDienThoai
```

### 2. **Cài Đặt .NET 10**
```bash
# Tải .NET 10 SDK từ: https://dotnet.microsoft.com/download
```

### 3. **Cấu Hình Cơ Sở Dữ Liệu**

**File**: `QLCHDienThoai.DAL/Database.cs`

```csharp
private static readonly string connectionString =
	@"Server=(localdb)\MSSQLLocalDB;
	  Database=QLCHDienThoai;
	  Integrated Security=True;
	  TrustServerCertificate=True;";
```

### 4. **Mở Solution & Build**
```bash
# Mở file: QuanLyCuaHangDienThoai.slnx
# Nhấn: Ctrl + Shift + B để build

# Hoặc dùng terminal:
dotnet build
```

### 5. **Chạy Ứng Dụng**
```bash
# Từ Visual Studio: Nhấn F5
# Hoặc từ terminal:
dotnet run --project QLCHDienThoai.GUI
```

## 📊 Sơ Đồ Cơ Sở Dữ Liệu

### Bảng Chính
- **SanPham** - Danh sách sản phẩm
- **Hang** - Hãng sản xuất
- **LoaiSanPham** - Loại sản phẩm
- **KhachHang** - Thông tin khách hàng
- **NhanVien** - Thông tin nhân viên
- **HoaDon** - Hóa đơn bán hàng
- **ChiTietHoaDon** - Chi tiết hóa đơn
- **NhaCungCap** - Nhà cung cấp
- **PhieuNhapHang** - Phiếu nhập hàng
- **BaoHanh** - Yêu cầu bảo hành

## 💻 Hướng Dẫn Sử Dụng

### Đăng Nhập
1. Nhập tên người dùng và mật khẩu
2. Chọn "Đăng nhập"

### Giao Diện Chính
- **Sidebar**: Menu chức năng bên trái
- **Header**: Thông tin người dùng bên phải
- **Content Area**: Nội dung chức năng được chọn

### Quản Lý Sản Phẩm
1. Chọn **"Quản lý sản phẩm"** từ Sidebar
2. **Xem danh sách**: DataGridView hiển thị sản phẩm
3. **Thêm mới**: Điền thông tin → Nhấn "Thêm"
4. **Sửa**: Chọn sản phẩm → Sửa thông tin → Nhấn "Sửa"
5. **Xóa**: Chọn sản phẩm → Nhấn "Xóa"
6. **Tìm kiếm**: Nhập từ khóa → Nhấn "Tìm kiếm"

## 🔒 Bảo Mật & Quyền Hạn

- Xác thực người dùng (Username/Password)
- Phân quyền dựa trên vai trò (Admin, Nhân viên kinh doanh, Kế toán...)
- Mã hóa mật khẩu trong Database

## 🐛 Xử Lý Lỗi

- ✅ Try-catch toàn cục trong các hàm chính
- ✅ Validation dữ liệu nhập vào
- ✅ Kiểm tra kết nối cơ sở dữ liệu
- ✅ Thông báo lỗi chi tiết cho người dùng

## 📝 Quy Ước Code

- **Naming**: PascalCase cho class/method, camelCase cho biến cục bộ
- **Comments**: Tiếng Việt cho chú thích
- **Indentation**: 4 spaces
- **Language**: C# 11+

## 🚧 Tính Năng Sắp Tới

- 🔔 Thông báo hàng sắp hết
- 📊 Dashboard thống kê
- 📧 Gửi email báo cáo
- 📱 Ứng dụng Mobile
- ☁️ Đồng bộ Cloud

## 🤝 Đóng Góp

Chúng tôi hoan nghênh các đóng góp! Vui lòng:

1. Fork repository
2. Tạo branch feature (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Mở Pull Request

## 📄 Giấy Phép

Dự án này được cấp phép dưới **MIT License** - xem file `LICENSE` để chi tiết.

## 👨‍💻 Tác Giả

- **Trịnh Minh Đức** - Developer chính
- GitHub: [@trinhminhduc060306-jpg](https://github.com/trinhminhduc060306-jpg)

## 📞 Liên Hệ & Hỗ Trợ

- 📧 Email: [trinhminhduc060306@gmail.com]
- 💬 GitHub Issues: [https://github.com/trinhminhduc060306-jpg/quanlycuahangbandienthoai/issues](https://github.com/trinhminhduc060306-jpg/quanlycuahangbandienthoai/issues)

## 🙏 Lời Cảm Ơn

Cảm ơn tất cả những người đã hỗ trợ và đóng góp cho dự án này!

---

**Phiên bản**: 1.0.0  
**Cập nhật lần cuối**: 2024  
**Trạng thái**: Đang phát triển 🚀
