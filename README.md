# PHẦN MỀM QUẢN LÝ THƯ VIỆN TƯ NHÂN (`QuanLyThuVien`)

Ứng dụng desktop Windows Forms quản lý toàn diện hoạt động của thư viện tư nhân: danh mục sách, đầu sách & từng bản sách vật lý, độc giả, nhân viên, mượn sách theo hạn mức, trả lẻ từng cuốn, tự động tính phạt quá hạn/bồi thường mất sách, cổng tra cứu cho độc giả, in phiếu và thống kê xuất báo cáo Excel.

---

## 1. Công nghệ & Kiến trúc
- **Ngôn ngữ & Framework:** C# 7.3, Windows Forms (.NET Framework 4.8), Visual Studio 2022.
- **Cơ sở dữ liệu:** Microsoft SQL Server 2019 / 2022, kết nối ADO.NET (`System.Data.SqlClient`).
- **Thư viện xuất Excel:** `ClosedXML` (cài qua NuGet Package Manager).
- **Kiến trúc 3 lớp chặt chẽ trong 1 project duy nhất:**
  1. **Tầng truy cập dữ liệu (DAL):** `Database.cs` (đọc chuỗi kết nối từ `App.config`, quản lý `SqlConnection` & `SqlTransaction`).
  2. **Tầng nghiệp vụ (BLL):** `DauSach.cs`, `DanhMuc.cs`, `NhanVien.cs`, `DocGia.cs`, `QuyDinh.cs`, `PhieuMuon.cs`, `PhieuPhat.cs`, `ThongKe.cs`. Toàn bộ câu SQL đặt tại đây và sử dụng `SqlParameter`.
  3. **Tầng giao diện (UI):** 14 WinForms (`frm*.cs` + `frm*.Designer.cs`) mở chuẩn trên Visual Studio Designer, không chứa SQL.
- **Bảo mật:** Mật khẩu băm bằng **PBKDF2-SHA256** (`Rfc2898DeriveBytes`, 100.000 vòng lặp, Salt ngẫu nhiên 32 bytes), so sánh thời gian hằng (constant-time), phân quyền 3 vai trò `Admin` / `Staff` / `Reader`.

---

## 2. Cấu trúc thư mục dự án (`QLThuVien_WinForms`)
```text
QLThuVien_WinForms/
├── database.sql                  # Script tạo 12 bảng, khóa ngoại, chỉ mục & dữ liệu mẫu
├── QuanLyThuVien.csproj          # Project .NET Framework 4.8
├── App.config                    # Cấu hình chuỗi kết nối SQL Server
├── Program.cs                    # Khởi động, kiểm tra Admin lần đầu, điều hướng theo vai trò
├── Database.cs                   # Lớp kết nối & Transaction lõi
├── DauSach.cs, DanhMuc.cs, ...   # 8 lớp nghiệp vụ (BLL)
├── frm*.cs & frm*.Designer.cs    # 14 màn hình WinForms
├── TIENDO.md                     # Tiến độ & chữ ký phương thức
├── QA_CodeReview_TestCases.md    # Báo cáo Code Review & 20 ca kiểm thử
├── BaoCao_PlantUML_PhanBien.md   # Sơ đồ PlantUML (ERD, Use Case), dàn ý báo cáo & 10 câu hỏi phản biện
└── README.md                     # Tài liệu hướng dẫn cài đặt & sử dụng
```

---

## 3. Hướng dẫn cài đặt & chạy trên máy phát triển

### Bước 1: Dựng Cơ sở dữ liệu SQL Server
1. Mở **SQL Server Management Studio (SSMS)** và đăng nhập vào instance SQL Server trên máy:
   - Bản mặc định: `.` hoặc `localhost`
   - Bản SQL Server Express: `.\SQLEXPRESS`
   - Bản LocalDB: `(localdb)\MSSQLLocalDB`
2. Mở tệp `database.sql` và nhấn **Execute (F5)**.
3. Kiểm tra bảng kết quả cuối script xác nhận đủ 12 bảng đã tạo thành công cùng dữ liệu mẫu (`QUYDINH`, `THELOAI`, `TACGIA`, `NHAXUATBAN`, `DAUSACH`, `BANSACH`, `DOCGIA`).

### Bước 2: Cấu hình chuỗi kết nối (`App.config`)
Mở `App.config` và chỉnh giá trị `Data Source` khớp với máy SQL Server của bạn:
```xml
<add name="QuanLyThuVien"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyThuVien;Integrated Security=True;TrustServerCertificate=True;"
     providerName="System.Data.SqlClient" />
```

### Bước 3: Mở Project & cài gói `ClosedXML` trong Visual Studio 2022
1. Mở `QuanLyThuVien.csproj` bằng **Visual Studio 2022**.
2. Vào **Tools → NuGet Package Manager → Manage NuGet Packages for Solution** (hoặc chuột phải Solution → **Restore NuGet Packages**) để tải gói `ClosedXML` (`0.102.3`).
3. Nhấn **Build → Rebuild Solution (Ctrl+Shift+B)** rồi **F5** để chạy.

### Bước 4: Khởi tạo tài khoản Quản trị viên (Admin) lần đầu
- Vì bảo mật không lưu cứng mật khẩu trong mã nguồn hay SQL script, lần chạy đầu tiên ứng dụng sẽ tự mở form **Khởi tạo Quản trị viên đầu tiên (`frmKhoiTaoAdmin`)**.
- Nhập Họ tên, Tên đăng nhập (ví dụ: `admin`) và mật khẩu tối thiểu 8 ký tự.
- Sau khi tạo xong, đăng nhập bằng tài khoản `Admin` vừa tạo để quản lý sách, tạo tài khoản `Staff` (Nhân viên) và tạo/cấp tài khoản `Reader` (Độc giả).

---

## 4. Hướng dẫn đóng gói Release & Triển khai sang máy khách hàng
1. Trong Visual Studio 2022, chuyển chế độ biên dịch từ `Debug` sang **`Release`**.
2. Nhấn **Build → Build Solution**.
3. Copy toàn bộ thư mục `bin\Release\net48\` (bao gồm `QuanLyThuVien.exe`, `QuanLyThuVien.exe.config`, và các tệp `.dll` của ClosedXML) sang máy mới.
4. Trên máy mới:
   - Cài **.NET Framework 4.8 Runtime** (có sẵn trên Windows 10/11) và **SQL Server Express**.
   - Chạy `database.sql` để khởi tạo CSDL `QuanLyThuVien`.
   - Mở tệp `QuanLyThuVien.exe.config` bằng Notepad và sửa `Data Source=...` theo tên instance SQL Server trên máy khách hàng (không cần biên dịch lại code).
   - Chạy `QuanLyThuVien.exe` và khởi tạo tài khoản Admin đầu tiên.
