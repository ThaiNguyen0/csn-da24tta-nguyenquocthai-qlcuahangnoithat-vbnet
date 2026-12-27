# Quản Lý Cửa Hàng Bán Đồ Nội Thất (VB.NET WinForms)

## 1. Giới thiệu đề tài
Ứng dụng desktop hỗ trợ quản lý hoạt động kinh doanh tại cửa hàng bán đồ nội thất, bao gồm quản lý danh mục, sản phẩm/nhập kho, nhà cung cấp, khách hàng, nhân viên và đơn hàng.

## 2. Công nghệ sử dụng
- **Ngôn ngữ & Framework:** Visual Basic .NET (`net10.0-windows`, Windows Forms)
- **IDE:** Visual Studio 2022 / 2026
- **Cơ sở dữ liệu:** Microsoft SQL Server (`(localdb)\MSSQLLocalDB`)
- **Thư viện kết nối:** `Microsoft.Data.SqlClient` (v5.2.2)

## 3. Cấu trúc thư mục
```text
├── README.md               # Tài liệu hướng dẫn dự án
├── setup/                  # Tập tin cài đặt & dữ liệu mẫu CSDL
│   └── QLCuaHangNoiThat.sql
├── scr/                    # Mã nguồn chương trình
│   ├── CuaHangNoiThat.slnx
│   └── CuaHangNoiThat/
├── progress-report/        # Báo cáo tiến độ hàng tuần (bắt buộc)
└── thesis/                 # Tài liệu văn bản đồ án (bắt buộc)
    ├── doc/                # Tài liệu dạng .DOC / .DOCX
    ├── pdf/                # Tài liệu dạng .PDF
    ├── html/               # Tài liệu dạng web
    ├── abs/                # Báo cáo đồ án (.PPT, .AVI, ...)
    └── refs/               # Tài liệu tham khảo
```
<img width="1587" height="2245" alt="Poster NCKH" src="https://github.com/user-attachments/assets/ef9bcaa6-c1e2-4de6-9940-0432b84161d9" />

## 4. Hướng dẫn cài đặt và chạy chương trình
1. **Cài đặt cơ sở dữ liệu:**
   - Mở SQL Server Management Studio (SSMS) hoặc công cụ quản trị SQL Server (kết nối tới `(localdb)\MSSQLLocalDB`).
   - Mở và chạy toàn bộ script `setup/QLCuaHangNoiThat.sql` để khởi tạo database `QLCuaHangNoiThat` và dữ liệu mẫu.
2. **Cấu hình chuỗi kết nối (nếu cần):**
   - Kiểm tra chuỗi kết nối `ChuoiKetNoi` trong file `scr/CuaHangNoiThat/ThaotacCSDL.vb`.
   - Mặc định đang trỏ tới:
     `Data Source=(localdb)\MSSQLLocalDB; Database=QLCuaHangNoiThat; Integrated Security=True; TrustServerCertificate=True;`
3. **Chạy ứng dụng:**
   - Mở file `scr/CuaHangNoiThat.slnx` bằng Visual Studio.
   - Nhấn `F5` hoặc nút **Start** để biên dịch và chạy chương trình.

## 5. Thông tin liên lạc nhóm tác giả
- **Họ và tên:** Nguyễn Quốc Thái
- **MSSV:** 110124165
- **Lớp:** DA24TTA
- **Email:** quocthainguyen247@gmail.com
- **Số điện thoại:** 0913573987
- **Giảng viên hướng dẫn:** Nguyễn Trần Diễm Hạnh
