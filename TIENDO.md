# TIẾN ĐỘ DỰ ÁN – QUẢN LÝ THƯ VIỆN TƯ NHÂN (`QLThuVien_WinForms`)

## 1. Trạng thái các bước triển khai
- [x] **Bước 0:** Thiết lập quy chuẩn kiến trúc 3 lớp, 8 quy tắc nghiệp vụ thư viện.
- [x] **Bước 1:** Thiết kế CSDL `QuanLyThuVien` 12 bảng (`database.sql`) kèm dữ liệu mẫu.
- [x] **Bước 2:** Khởi tạo project `QuanLyThuVien` (.NET Framework 4.8, C# 7.3) & lớp lõi `Database.cs`.
- [x] **Bước 3:** Module mẫu chuẩn Đầu sách & Bản sách (`DauSach.cs`, `frmDauSach`).
- [x] **Bước 4:** Bảo mật PBKDF2-SHA256, khởi tạo Admin lần đầu (`frmKhoiTaoAdmin`), `frmDangNhap`, `frmMDI` phân quyền 3 vai trò (`Admin`/`Staff`/`Reader`).
- [x] **Bước 5:** Quản lý Danh mục (`DanhMuc.cs`, `frmDanhMuc`) & nâng cấp tìm kiếm/nhập thêm bản sách/cảnh báo hết sách sẵn trên `frmDauSach`.
- [x] **Bước 6:** Quản lý Độc giả (`DocGia.cs`, `frmDocGia`), Nhân viên (`NhanVien.cs`, `frmNhanVien`), Quy định (`QuyDinh.cs`, `frmQuyDinh`), Đổi mật khẩu (`frmDoiMatKhau`) & Cổng Độc giả (`frmDocGiaPortal`).
- [x] **Bước 7:** Lập phiếu mượn trong Transaction (`PhieuMuon.cs`, `frmMuonSach`) + In phiếu mượn.
- [x] **Bước 8:** Tra cứu, Trả lẻ từng cuốn, Báo mất sách & Quản lý phiếu phạt (`frmTraSach`, `PhieuPhat.cs`, `frmPhieuPhat`) + In biên lai.
- [x] **Bước 9:** Thống kê hoạt động thư viện, biểu đồ `Chart` & xuất Excel `ClosedXML` (`ThongKe.cs`, `frmThongKe`).
- [x] **Bước 10:** Rà soát chất lượng mã nguồn (Code Review) & 20 ca kiểm thử (`QA_CodeReview_TestCases.md`).
- [x] **Bước 11:** Cấu hình `App.config`, `README.md`, sơ đồ PlantUML (ERD & Use Case), dàn ý báo cáo & 10 câu hỏi phản biện (`BaoCao_PlantUML_PhanBien.md`).
- **Bước tiếp theo:** Mở solution trên Visual Studio 2022, cài/restore gói `ClosedXML` qua NuGet, chạy `database.sql` trên SQL Server và kiểm thử thực tế 20 Test Cases.

## 2. Danh sách tệp trong thư mục dự án (`QLThuVien_WinForms`)
- **CSDL & Cấu hình:** `database.sql`, `QuanLyThuVien.csproj`, `App.config`, `Program.cs`
- **Tầng dữ liệu (DAL):** `Database.cs`
- **Tầng nghiệp vụ (BLL):** `DauSach.cs`, `DanhMuc.cs`, `NhanVien.cs`, `DocGia.cs`, `QuyDinh.cs`, `PhieuMuon.cs`, `PhieuPhat.cs`, `ThongKe.cs`
- **Tầng giao diện (UI – mỗi Form đủ `.cs` & `.Designer.cs`):** `frmKhoiTaoAdmin`, `frmDangNhap`, `frmMDI`, `frmDoiMatKhau`, `frmDauSach`, `frmDanhMuc`, `frmDocGia`, `frmNhanVien`, `frmQuyDinh`, `frmDocGiaPortal`, `frmMuonSach`, `frmTraSach`, `frmPhieuPhat`, `frmThongKe`
- **Tài liệu:** `TIENDO.md`, `README.md`, `QA_CodeReview_TestCases.md`, `BaoCao_PlantUML_PhanBien.md`

## 3. Chữ ký phương thức `public` các lớp lõi & nghiệp vụ
- **`Database`:** `Execute(string sql, SqlParameter[] parameters = null)`, `ExecuteNonQuery(string sql, SqlParameter[] parameters = null)`, `ExecuteScalar(string sql, SqlParameter[] parameters = null)`, `BeginTran()`, `Commit()`, `Rollback()`
- **`DauSach`:** `LayDSDauSach()`, `TimDauSach(string tukhoa, string index_tl)`, `LayDSTheLoai()`, `LayDSTacGia()`, `LayDSNXB()`, `LayDSBanSachTheoDauSach(string index_ds)`, `SinhMaDauSach(string index_tl)`, `ThemDauSachVaBanSach(...)`, `CapNhatDauSach(...)`, `NhapThemBanSach(string index_ds, int soLuongThem)`, `XoaDauSach(string index_ds)`
- **`DanhMuc`:** `LayDSTheLoai()`, `ThemTheLoai(...)`, `CapNhatTheLoai(...)`, `XoaTheLoai(string index_tl)`, `LayDSTacGia()`, `ThemTacGia(...)`, `CapNhatTacGia(...)`, `XoaTacGia(string index_tg)`, `LayDSNXB()`, `ThemNXB(...)`, `CapNhatNXB(...)`, `XoaNXB(string index_nxb)`
- **`NhanVien`:** `static TaoHashMatKhau(...)`, `static KiemTraMatKhau(...)`, `KiemTraCoAdmin()`, `SinhMaNhanVien()`, `DangNhap(string tenDangNhap, string matKhau)`, `LayDSNhanVien()`, `ThemNhanVienVaTaiKhoan(...)`, `CapNhatNhanVien(...)`, `KhoaMoTaiKhoanNhanVien(...)`, `DatLaiMatKhau(string index_nv, string matKhauMoi)`, `DoiMatKhau(int maTK, string matKhauCu, string matKhauMoi)`
- **`DocGia`:** `LayDSDocGia()`, `TimDocGia(string tukhoa)`, `SinhMaDocGia()`, `ThemDocGiaVaTaiKhoan(...)`, `CapNhatDocGia(...)`, `KhoaMoTheDocGia(string index_dg, bool hoatDong)`, `LayThongTinCaNhan(string index_dg)`, `CapNhatThongTinCaNhan(...)`, `LaySachDangMuonCuaDocGia(string index_dg)`, `LayLichSuMuonTraCuaDocGia(string index_dg)`, `LayPhieuPhatCuaDocGia(string index_dg)`
- **`QuyDinh`:** `LayQuyDinh()`, `CapNhatQuyDinh(int soSachMuonToiDa, int soNgayMuonToiDa, decimal mucPhatMoiNgay, decimal tyLeBoiThuongMatSach)`
- **`PhieuMuon`:** `LayDSDocGia()`, `DemSoSachDangMuon(string index_dg)`, `LayDSBanSachCoSan(string tukhoa)`, `LapPhieuMuon(string index_dg, string index_nv, DataTable dtGioMuon)`, `TimPhieuMuon(...)`, `LayChiTietPhieuMuon(string index_pm)`, `LayThongTinInPhieuMuon(string index_pm)`, `TraMotCuonSach(int index_ctpm)`, `BaoMatSach(int index_ctpm)`
- **`PhieuPhat`:** `TimPhieuPhat(string tuKhoaDG, string loaiPhat, string trangThaiTT)`, `XacNhanThanhToan(int index_pp)`, `LayThongTinInPhieuPhat(int index_pp)`
- **`ThongKe`:** `LayTongQuan(DateTime tuNgay, DateTime denNgay)`, `LayLuotMuonTheoNgay(DateTime tuNgay, DateTime denNgay)`, `LayTop10DauSach(DateTime tuNgay, DateTime denNgay)`, `LayDSQuaHan()`

## 4. Quy ước kỹ thuật đã chốt
- 1 project duy nhất `QuanLyThuVien` (.NET Framework 4.8, C# 7.3), không DTO, không Entity Framework, không LINQ/lambda/`async`/`await`.
- 100% truy vấn có tham số dùng `SqlParameter`; kết nối đọc từ `App.config`.
- Mọi nghiệp vụ đa bảng (thêm đầu sách + bản sách, thêm nhân viên/độc giả + tài khoản, khóa thẻ, lập phiếu mượn, trả lẻ từng cuốn, báo mất sách) chạy trong `Transaction`.
- Đã kiểm tra biên dịch sạch (0 lỗi, 0 cảnh báo) với Roslyn `-langversion:7.3`.
