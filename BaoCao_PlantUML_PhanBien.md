# TÀI LIỆU KỸ THUẬT: SƠ ĐỒ PLANTUML, DÀN Ý BÁO CÁO & 10 CÂU HỎI PHẢN BIỆN

Dự án: **Phần mềm Quản lý Thư viện Tư nhân (`QuanLyThuVien`)**

---

## 1. Sơ đồ ERD 12 thực thể (PlantUML)

```plantuml
@startuml ERD_QuanLyThuVien
hide circle
skinparam linetype ortho

entity "QUYDINH" as QUYDINH {
  * MaQuyDinh : INT <<PK>>
  --
  SoSachMuonToiDa : INT
  SoNgayMuonToiDa : INT
  MucPhatMoiNgay : DECIMAL(12,0)
  TyLeBoiThuongMatSach : DECIMAL(4,2)
}

entity "TAIKHOAN" as TAIKHOAN {
  * MaTK : INT <<PK, IDENTITY>>
  --
  TenDangNhap : VARCHAR(50) <<UQ>>
  MatKhauHash : VARCHAR(255)
  MatKhauSalt : VARCHAR(255)
  VaiTro : NVARCHAR(20)
  TrangThai : BIT
  NgayTao : DATETIME
}

entity "NHANVIEN" as NHANVIEN {
  * MaNV : VARCHAR(15) <<PK>>
  --
  MaTK : INT <<FK, UQ>>
  HoTen : NVARCHAR(100)
  NgaySinh : DATE
  SoDienThoai : VARCHAR(15)
  DiaChi : NVARCHAR(200)
  NgayVaoLam : DATE
  TrangThai : BIT
}

entity "DOCGIA" as DOCGIA {
  * MaDG : VARCHAR(15) <<PK>>
  --
  MaTK : INT <<FK, UQ>>
  HoTen : NVARCHAR(100)
  NgaySinh : DATE
  SoDienThoai : VARCHAR(15)
  DiaChi : NVARCHAR(200)
  NgayDangKy : DATE
  TrangThaiThe : NVARCHAR(20)
}

entity "THELOAI" as THELOAI {
  * MaTheLoai : VARCHAR(15) <<PK>>
  --
  TenTheLoai : NVARCHAR(100)
  MoTa : NVARCHAR(255)
}

entity "TACGIA" as TACGIA {
  * MaTacGia : VARCHAR(15) <<PK>>
  --
  TenTacGia : NVARCHAR(100)
  TieuSu : NVARCHAR(500)
}

entity "NHAXUATBAN" as NHAXUATBAN {
  * MaNXB : VARCHAR(15) <<PK>>
  --
  TenNXB : NVARCHAR(150)
  DiaChi : NVARCHAR(200)
  SoDienThoai : VARCHAR(15)
}

entity "DAUSACH" as DAUSACH {
  * MaDauSach : VARCHAR(20) <<PK>>
  --
  TenSach : NVARCHAR(200)
  MaTheLoai : VARCHAR(15) <<FK>>
  MaTacGia : VARCHAR(15) <<FK>>
  MaNXB : VARCHAR(15) <<FK>>
  NamXuatBan : INT
  GiaBia : DECIMAL(12,0)
  MoTa : NVARCHAR(500)
  SoLuongTong : INT
  SoLuongSanSang : INT
}

entity "BANSACH" as BANSACH {
  * MaBanSach : VARCHAR(25) <<PK>>
  --
  MaDauSach : VARCHAR(20) <<FK>>
  TinhTrang : NVARCHAR(20)
  NgayNhap : DATE
}

entity "PHIEUMUON" as PHIEUMUON {
  * MaPM : VARCHAR(20) <<PK>>
  --
  MaDG : VARCHAR(15) <<FK>>
  MaNV : VARCHAR(15) <<FK>>
  NgayMuon : DATE
  HanTra : DATE
  TrangThai : NVARCHAR(20)
}

entity "CHITIETPHIEUMUON" as CTPM {
  * MaCTPM : INT <<PK, IDENTITY>>
  --
  MaPM : VARCHAR(20) <<FK>>
  MaBanSach : VARCHAR(25) <<FK>>
  NgayTraThucTe : DATE
  TinhTrangTra : NVARCHAR(20)
}

entity "PHIEUPHAT" as PHIEUPHAT {
  * MaPhieuPhat : INT <<PK, IDENTITY>>
  --
  MaCTPM : INT <<FK>>
  MaDG : VARCHAR(15) <<FK>>
  LoaiPhat : NVARCHAR(20)
  SoNgayTre : INT
  SoTienPhat : DECIMAL(12,0)
  LyDo : NVARCHAR(255)
  TrangThaiThanhToan : NVARCHAR(20)
  NgayLap : DATETIME
}

TAIKHOAN ||--o| NHANVIEN : "1 - 0..1"
TAIKHOAN ||--o| DOCGIA : "1 - 0..1"
THELOAI ||--o{ DAUSACH : "phân loại"
TACGIA ||--o{ DAUSACH : "sáng tác"
NHAXUATBAN ||--o{ DAUSACH : "xuất bản"
DAUSACH ||--o{ BANSACH : "gồm bản vật lý"
DOCGIA ||--o{ PHIEUMUON : "mượn"
NHANVIEN ||--o{ PHIEUMUON : "lập phiếu"
PHIEUMUON ||--|{ CTPM : "chứa chi tiết"
BANSACH ||--o{ CTPM : "được mượn"
CTPM ||--o{ PHIEUPHAT : "phát sinh phạt"
DOCGIA ||--o{ PHIEUPHAT : "chịu phạt"
@enduml
```

---

## 2. Sơ đồ Use Case 3 Actor chính (PlantUML)

```plantuml
@startuml UseCase_QuanLyThuVien
left to right direction

actor "Độc giả\n(Reader)" as Reader
actor "Nhân viên thư viện\n(Staff)" as Staff
actor "Quản trị viên\n(Admin)" as Admin

Admin --|> Staff

rectangle "Hệ thống Quản lý Thư viện Tư nhân" {
  usecase "Đăng nhập" as UC_Login
  usecase "Đổi mật khẩu" as UC_ChangePass

  ' Phân hệ Độc giả
  usecase "Tra cứu sách & số bản sẵn" as UC_SearchBook
  usecase "Xem sách đang mượn,\nlịch sử & khoản phạt" as UC_ViewReaderHistory
  usecase "Cập nhật SĐT & Địa chỉ cá nhân" as UC_UpdateProfile

  ' Phân hệ Nhân viên
  usecase "Quản lý Đầu sách & Bản sách" as UC_ManageBooks
  usecase "Quản lý Danh mục\n(Thể loại, Tác giả, NXB)" as UC_ManageCat
  usecase "Quản lý Độc giả & Khóa/Mở thẻ" as UC_ManageReaders
  usecase "Lập phiếu mượn & In phiếu" as UC_Borrow
  usecase "Kiểm tra điều kiện mượn\n(Thẻ, Hạn mức 5 cuốn, Bản sẵn)" as UC_CheckBorrow
  usecase "Xử lý trả sách từng cuốn" as UC_Return
  usecase "Tính phạt quá hạn" as UC_OverdueFine
  usecase "Ghi nhận mất sách & Bồi thường" as UC_LostBook
  usecase "Quản lý & Thu tiền phạt, In biên lai" as UC_CollectFine

  ' Phân hệ Quản trị
  usecase "Quản lý Nhân viên & Phân quyền" as UC_ManageStaff
  usecase "Quản lý Quy định thư viện" as UC_ManageRules
  usecase "Thống kê hoạt động & Xuất Excel" as UC_Stats
}

Reader --> UC_Login
Reader --> UC_ChangePass
Reader --> UC_SearchBook
Reader --> UC_ViewReaderHistory
Reader --> UC_UpdateProfile

Staff --> UC_Login
Staff --> UC_ChangePass
Staff --> UC_ManageBooks
Staff --> UC_ManageCat
Staff --> UC_ManageReaders
Staff --> UC_Borrow
Staff --> UC_Return
Staff --> UC_CollectFine

Admin --> UC_ManageStaff
Admin --> UC_ManageRules
Admin --> UC_Stats

UC_Borrow ..> UC_CheckBorrow : <<include>>
UC_OverdueFine ..> UC_Return : <<extend>>
UC_LostBook ..> UC_Return : <<extend>>
@enduml
```

---

## 3. Dàn ý báo cáo kỹ thuật hoàn chỉnh
1. **Chương 1: Tổng quan đề tài & Khảo sát nghiệp vụ**
   - Bối cảnh quản lý thư viện tư nhân, hiện trạng và mục tiêu phần mềm.
   - Phạm vi hệ thống, 3 nhóm người dùng (`Admin`, `Staff`, `Reader`) và 8 quy tắc nghiệp vụ cốt lõi (BR-01 đến BR-08).
2. **Chương 2: Phân tích & Mô hình hóa hệ thống (OOAD)**
   - Sơ đồ Use Case tổng quát, phân rã 5 phân hệ và kịch bản Use Case trọng tâm.
   - Sơ đồ lớp thực thể (12 lớp), sơ đồ lớp phân tích BCE và sơ đồ trạng thái (`BanSach`, `PhieuMuon`, `DocGia`).
   - Sơ đồ tuần tự (Sequence) cho luồng Đăng nhập, Lập phiếu mượn và Trả sách / Vi phạm.
3. **Chương 3: Thiết kế Cơ sở dữ liệu & Kiến trúc phần mềm**
   - Sơ đồ ERD 12 bảng, giải thích chuẩn hóa (tách `DAUSACH` – `BANSACH`, tách `PHIEUMUON` – `CHITIETPHIEUMUON`, tham số hóa `QUYDINH`).
   - Kiến trúc 3 lớp (DAL – BLL – UI) trên WinForms .NET Framework 4.8 & ADO.NET.
   - Thiết kế bảo mật mật khẩu PBKDF2-SHA256 và kiểm soát giao dịch Transaction.
4. **Chương 4: Cài đặt, Kiểm thử & Đóng gói triển khai**
   - Ảnh chụp và thuyết minh các màn hình chính.
   - Kết quả rà soát mã nguồn (Code Review) và bảng 20 ca kiểm thử (Test Cases).
   - Quy trình cấu hình `App.config` và đóng gói bản Release sang máy khách hàng.
5. **Chương 5: Kết luận & Hướng phát triển**
   - Kết quả đạt được, hạn chế và định hướng mở rộng (quét mã vạch ISBN/barcode, gửi email nhắc hạn trả tự động).

---

## 4. Bộ 10 câu hỏi phản biện chuyên sâu & Gợi ý trả lời

1. **Tại sao phải tách riêng `DAUSACH` và `BANSACH` thay vì chỉ lưu một cột `SoLuong` trong bảng Sách?**
   - *Trả lời:* Nếu chỉ lưu `SoLuong`, thư viện không thể biết chính xác *cuốn vật lý nào* (`TL01.001.02`) đang được độc giả nào giữ, cuốn nào bị mất, hoặc theo dõi lịch sử vòng đời từng cuốn. Tách `BANSACH` cho phép định danh từng cuốn (`CoSan`/`DangMuon`/`Mat`) và đối chiếu khớp với `DAUSACH.SoLuongSanSang`.
2. **Làm sao hệ thống hỗ trợ độc giả mượn 3 cuốn trong 1 phiếu nhưng trả lẻ từng cuốn vào các ngày khác nhau?**
   - *Trả lời:* Thuộc tính `NgayTraThucTe` và `TinhTrangTra` (`ChuaTra`, `DaTra`, `QuaHan`, `MatSach`) được đặt trên `CHITIETPHIEUMUON` thay vì `PHIEUMUON`. Mỗi lần trả 1 cuốn chỉ cập nhật dòng chi tiết tương ứng; `PHIEUMUON.TrangThai` chỉ chuyển sang `HoanTat` khi `COUNT(TinhTrangTra = 'ChuaTra') = 0`.
3. **Nếu 2 nhân viên tại 2 quầy cùng lập phiếu mượn cho cùng 1 mã bản sách `TL01.001.01` tại cùng thời điểm thì xử lý thế nào?**
   - *Trả lời:* Trong Transaction của `PhieuMuon.LapPhieuMuon`, câu lệnh khóa có điều kiện `UPDATE BANSACH SET TinhTrang = N'DangMuon' WHERE MaBanSach = @maBS AND TinhTrang = N'CoSan'` được thực thi nguyên tử. Quầy thứ 2 nhận `ExecuteNonQuery() == 0`, lập tức ném ngoại lệ và `Rollback` toàn bộ phiếu để tránh trùng mượn.
4. **Tại sao không xóa bản ghi `BANSACH` khi độc giả làm mất sách?**
   - *Trả lời:* Xóa vật lý sẽ vi phạm khóa ngoại với `CHITIETPHIEUMUON` và làm mất toàn bộ lịch sử mượn/trả và đối chiếu bồi thường. Thay vào đó hệ thống chuyển `BANSACH.TinhTrang = N'Mat'` và không cộng lại `DAUSACH.SoLuongSanSang`.
5. **Tại sao chọn PBKDF2-SHA256 kèm Salt ngẫu nhiên thay vì SHA-256 đơn thuần hay MD5?**
   - *Trả lời:* SHA-256/MD5 băm quá nhanh và nếu không có Salt thì hai người dùng cùng mật khẩu sẽ có cùng chuỗi băm (dễ bị tấn công Rainbow Table). PBKDF2 với 100.000 vòng lặp làm chậm đáng kể tấn công dò mật khẩu, kết hợp Salt 32 bytes riêng cho từng tài khoản và so sánh thời gian hằng (constant-time).
6. **Tại sao phải kiểm tra lại quyền `Admin` trong `Form_Load` của `frmNhanVien`, `frmQuyDinh`, `frmThongKe` dù đã ẩn menu trên `frmMDI`?**
   - *Trả lời:* Ẩn menu chỉ là kiểm soát ở lớp điều hướng. Kiểm tra lại `frmMDI.VaiTro != "Admin"` ngay trong `Form_Load` đảm bảo nguyên tắc phòng vệ theo chiều sâu (defense-in-depth), ngăn mọi đường gọi mở Form trực tiếp vượt qua menu.
7. **Tại sao truy vấn lọc ngày dùng `NgayMuon >= @tungay AND NgayMuon < @denngay` (với `@denngay` là ngày kế tiếp) thay vì `BETWEEN`?**
   - *Trả lời:* Với cột `DATETIME` (như `PHIEUPHAT.NgayLap`), `BETWEEN '2026-01-01' AND '2026-01-31'` thực chất chỉ lấy tới `2026-01-31 00:00:00`, bỏ sót mọi giao dịch phát sinh trong ngày 31. Dùng nửa khoảng `[start, end + 1 ngày)` chính xác tuyệt đối cho cả `DATE` và `DATETIME` và tận dụng tốt Index.
8. **Tại sao không dùng `ON DELETE CASCADE` trong `database.sql`?**
   - *Trả lời:* `ON DELETE CASCADE` có nguy cơ xóa dây chuyền ngoài ý muốn toàn bộ lịch sử phiếu mượn, chi tiết mượn và phiếu phạt khi lỡ xóa độc giả hoặc đầu sách. Hệ thống kiểm tra ràng buộc chủ động ở tầng BLL và dùng xóa mềm/khóa trạng thái.
9. **Tham số hóa bằng bảng `QUYDINH` mang lại lợi ích gì trong thiết kế?**
   - *Trả lời:* Khi thư viện muốn đổi hạn mức từ 5 cuốn lên 7 cuốn, thời hạn từ 14 ngày sang 21 ngày hoặc tăng mức phạt quá hạn, `Admin` chỉ cần sửa trên `frmQuyDinh` — toàn bộ nghiệp vụ mượn/trả đọc động từ `QUYDINH` mà không cần sửa code hay biên dịch lại phần mềm.
10. **Cơ chế hoạt động của `Database.cs` khi vừa hỗ trợ truy vấn đơn lẻ vừa hỗ trợ `Transaction` là gì?**
    - *Trả lời:* Khi chưa gọi `BeginTran()`, mỗi lệnh `Execute`/`ExecuteNonQuery`/`ExecuteScalar` tự mở và đóng một `SqlConnection` cục bộ trong khối `using` để tránh rò rỉ kết nối. Khi đã gọi `BeginTran()`, các lệnh tự động tái sử dụng `sqlConn` và gắn `sqlTran` hiện hành cho đến khi `Commit()` hoặc `Rollback()` giải phóng trọn bộ trong khối `finally`.
