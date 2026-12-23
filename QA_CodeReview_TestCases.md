# BÁO CÁO RÀ SOÁT MÃ NGUỒN (CODE REVIEW) & 20 CA KIỂM THỬ (TEST CASES)

Dự án: **Phần mềm Quản lý Thư viện Tư nhân (`QuanLyThuVien`)**

---

## PHẦN 1: KẾT QUẢ RÀ SOÁT MÃ NGUỒN THỰC TẾ (CODE REVIEW)

### 1. Tổng quan kiểm định tự động & thủ công (38 tệp `.cs`)
| Hạng mục kiểm tra | Kết quả | Ghi chú |
| :--- | :---: | :--- |
| Biên dịch chuẩn C# 7.3 / .NET Framework 4.8 | **ĐẠT (0 lỗi, 0 cảnh báo)** | Kiểm chứng bằng Roslyn `csc.dll -langversion:7.3` |
| Chuẩn không LINQ / Lambda / `async`/`await` / DTO | **ĐẠT 100%** | Không có `System.Linq`, `=>`, `async`, `await` |
| Tách bạch kiến trúc 3 lớp (Form không có SQL / không gọi `Database`) | **ĐẠT 100%** | Toàn bộ SQL tập trung tại 8 lớp nghiệp vụ |
| Tham số hóa 100% SQL bằng `SqlParameter` (chống SQL Injection) | **ĐẠT 100%** | Không nối chuỗi, không `string.Format` |
| Quản lý kết nối & Transaction (`BeginTran` / `Commit` / `Rollback`) | **ĐẠT 100%** | 10/10 Transaction đều bọc `try...catch` và giải phóng trong `finally` |
| Kiểm tra phân quyền 2 lớp (Menu `frmMDI` + `Form_Load` từng Form Admin) | **ĐẠT 100%** | `frmNhanVien`, `frmQuyDinh`, `frmThongKe` chặn lại nếu `VaiTro != "Admin"` |

### 2. Các vấn đề phát hiện trong đợt rà soát & đã khắc phục
| Mức độ | Tệp & Phương thức | Vấn đề phát hiện | Cách khắc phục đã áp dụng |
| :---: | :--- | :--- | :--- |
| **Trung bình** | `frmDangNhap.cs` → `btnDangNhap_Click` | Chưa giới hạn số lần nhập sai mật khẩu liên tiếp (nguy cơ dò mật khẩu thủ công/brute-force cục bộ). | Bổ sung bộ đếm `soLanSai` tối đa 5 lần; báo rõ số lần thử còn lại và khóa nút Đăng nhập khi vượt ngưỡng. |
| **Nhẹ** | `frmMuonSach.cs` → `Doc_PrintPage` & `frmPhieuPhat.cs` → `Doc_PrintPage` | Khởi tạo các đối tượng GDI `Font` chưa bọc `using (...)`, có thể rò rỉ handle GDI khi xem trước/in nhiều trang liên tục. | Bọc toàn bộ `Font` trong khối `using (...)` để giải phóng tài nguyên GDI ngay khi kết thúc vẽ mỗi trang. |
| **Nhẹ** | `database.sql` → `UQ_NHANVIEN_MaTK`, `UQ_DOCGIA_MaTK` | Nếu dùng `CONSTRAINT UNIQUE (MaTK)` trực tiếp trên SQL Server sẽ chỉ cho phép tối đa 1 dòng `MaTK IS NULL`. | Chuyển sang Filtered Unique Index `WHERE MaTK IS NOT NULL` để cho phép nhiều hồ sơ mẫu chưa cấp tài khoản mà vẫn giữ quan hệ `1 - 0..1` chặt chẽ. |

---

## PHẦN 2: BẢNG 20 CA KIỂM THỬ (TEST CASES)

| Mã TC | Chức năng | Các bước thực hiện | Dữ liệu đầu vào | Kết quả mong đợi |
| :---: | :--- | :--- | :--- | :--- |
| **TC-01** | Khởi tạo Admin lần đầu | 1. Chạy `database.sql` mới.<br>2. Chạy ứng dụng. | Họ tên: `Nguyễn Minh Quân`, User: `admin`, Pass: `Admin@123` | Tự mở `frmKhoiTaoAdmin`, lưu `TAIKHOAN` (PBKDF2 + Salt) và `NHANVIEN` (`NV001`), chuyển sang `frmDangNhap`. |
| **TC-02** | Đăng nhập sai nhiều lần | 1. Mở `frmDangNhap`.<br>2. Nhập sai mật khẩu 5 lần liên tiếp. | User: `admin`, Pass: `sai12345` (5 lần) | Mỗi lần báo *"Sai tên đăng nhập hoặc mật khẩu"* kèm số lần còn lại; sau lần thứ 5 khóa nút Đăng nhập. |
| **TC-03** | Phân quyền `Admin` vs `Staff` | 1. Admin tạo tài khoản `Staff` (`staff1`).<br>2. Đăng xuất và đăng nhập bằng `staff1`. | User: `staff1`, VaiTro: `Staff` | Vào `frmMDI`, menu **Nhân viên**, **Quản trị (Quy định)** và **Thống kê** bị ẩn hoàn toàn. |
| **TC-04** | Phân quyền `Reader` (Cổng độc giả) | 1. Tạo độc giả kèm tài khoản `dg001`.<br>2. Đăng nhập bằng `dg001`. | User: `dg001`, VaiTro: `Reader` | Mở thẳng `frmDocGiaPortal`, không vào `frmMDI`; chỉ được tra cứu, xem sách đang mượn/lịch sử/phạt và sửa SĐT/địa chỉ. |
| **TC-05** | Chặn Admin tự khóa chính mình | 1. Đăng nhập `admin` (`NV001`).<br>2. Mở `frmNhanVien`, chọn `NV001`, nhấn **Xóa (Khóa)**. | `MaNV = NV001` | Hệ thống chặn thao tác, cảnh báo *"Không thể tự khóa tài khoản Admin đang đăng nhập"*. |
| **TC-06** | Thêm đầu sách & tự sinh bản sách | 1. Mở `frmDauSach`, nhấn **Thêm**.<br>2. Nhập tên sách, chọn TL01, SL = 3, nhấn **Lưu**. | Tên: `Design Patterns`, TL: `TL01`, Giá: `220000`, SL: `3` | Sinh mã `TL01.003` và tự tạo 3 bản sách `TL01.003.01`, `.02`, `.03` trạng thái `CoSan`; `SoLuongTong = SoLuongSanSang = 3`. |
| **TC-07** | Chặn giá bìa âm & tên sách rỗng | 1. Mở `frmDauSach`, nhấn **Thêm**.<br>2. Để trống tên sách hoặc nhập Giá bìa `-50000`, nhấn **Lưu**. | `TenSach = ""`, `GiaBia = -50000` | Chặn lưu, hiển thị cảnh báo tiếng Việt rõ ràng và focus vào ô sai. |
| **TC-08** | Nhập thêm bản sách nối tiếp STT | 1. Chọn đầu sách `TL01.001` (đang có `.01`..`.04`).<br>2. Nhập thêm `2` cuốn. | `MaDauSach = TL01.001`, SL thêm = `2` | Tự sinh `TL01.001.05`, `TL01.001.06` (`CoSan`), `SoLuongTong` và `SoLuongSanSang` đều tăng thêm 2. |
| **TC-09** | Chặn xóa Thể loại đang có đầu sách | 1. Mở `frmDanhMuc`, tab **Thể loại**.<br>2. Chọn `TL01`, nhấn **Xóa** → Yes. | `MaTheLoai = TL01` | Báo lỗi nghiệp vụ rõ số đầu sách đang sử dụng `TL01`, không xóa khỏi CSDL. |
| **TC-10** | Kiểm tra SĐT độc giả hợp lệ | 1. Mở `frmDocGia`, nhấn **Thêm**.<br>2. Nhập SĐT `123456789` (không bắt đầu bằng 0 hoặc thiếu số). | `SoDienThoai = "123456789"` | Chặn lưu, báo *"Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0"*. |
| **TC-11** | Khóa thẻ độc giả chặn đăng nhập & mượn | 1. Chọn độc giả `DG001`, nhấn **Xóa (Khóa)**.<br>2. Thử đăng nhập `dg001` và thử lập phiếu mượn cho `DG001`. | `MaDG = DG001` (`TrangThaiThe = Khoa`) | `dg001` bị chặn đăng nhập; trên `frmMuonSach` hiển thị đỏ *"THẺ ĐANG BỊ KHÓA!"* và chặn lập phiếu. |
| **TC-12** | Tìm kiếm với ký tự nháy đơn `'` (Chống SQL Injection) | 1. Vào `frmDauSach` / `frmDocGia` / `frmTraSach`.<br>2. Nhập `' OR '1'='1` vào ô tìm kiếm và bấm **Tìm kiếm**. | `tukhoa = "' OR '1'='1"` | Không phát sinh `SqlException`, không trả về toàn bộ dữ liệu trái phép (nhờ `SqlParameter`). |
| **TC-13** | Lập phiếu mượn thành công & đồng bộ tồn | 1. Mở `frmMuonSach`, chọn `DG001`.<br>2. Chọn 2 bản sách `TL01.001.01`, `TL01.002.01`, nhấn **Lập phiếu mượn**. | `DG001`, 2 bản sách `CoSan` | Tạo `PHIEUMUON` (`DangMuon`), 2 dòng `CHITIETPHIEUMUON` (`ChuaTra`), 2 `BANSACH` thành `DangMuon`, `SoLuongSanSang` mỗi đầu sách giảm 1, hỏi xem trước & in phiếu. |
| **TC-14** | Biên: Vượt giới hạn 5 cuốn trên nhiều phiếu | 1. Cho `DG001` mượn phiếu 1 (3 cuốn).<br>2. Mở phiếu 2 cho `DG001`, thêm 2 cuốn rồi thử thêm cuốn thứ 3 (tổng 6 cuốn). | `dangMuon = 3`, thêm mới `3` cuốn (`QuyDinh = 5`) | Chặn ngay trên Form và cả trong Transaction `PhieuMuon.LapPhieuMuon`, báo vượt hạn mức 5 cuốn. |
| **TC-15** | Biên: Mượn lại bản sách đang `DangMuon` hoặc `Mat` | 1. Trên quầy A chọn `TL01.001.01` vào giỏ.<br>2. Quầy B lập phiếu mượn `TL01.001.01` trước.<br>3. Quầy A bấm **Lập phiếu mượn**. | Bản sách đã chuyển sang `DangMuon` | `UPDATE BANSACH ... WHERE TinhTrang = 'CoSan'` trả về `0`, Transaction tự `Rollback` toàn bộ phiếu A và báo sách không còn có sẵn. |
| **TC-16** | Trả lẻ từng cuốn & tự hoàn tất phiếu | 1. Mở `frmTraSach`, chọn phiếu đang có 2 cuốn chưa trả.<br>2. Trả cuốn 1 → kiểm tra trạng thái phiếu.<br>3. Trả cuốn 2 → kiểm tra trạng thái phiếu. | Phiếu có 2 bản sách `ChuaTra` | Sau cuốn 1: cuốn 1 về `CoSan`, `SoLuongSanSang + 1`, phiếu vẫn `DangMuon` (`1/2`). Sau cuốn 2: phiếu tự động chuyển `HoanTat`. |
| **TC-17** | Trả sách quá hạn tự sinh phiếu phạt | 1. Lùi `HanTra` của phiếu về 3 ngày trước trong SQL.<br>2. Vào `frmTraSach`, bấm **Xác nhận trả cuốn này**. | `HanTra = Today - 3`, `MucPhatMoiNgay = 5000` | `TinhTrangTra = QuaHan`, bản sách về `CoSan`, tự sinh `PHIEUPHAT` (`LoaiPhat = QuaHan`, `SoNgayTre = 3`, `SoTienPhat = 15.000 đ`, `ChuaThanhToan`). |
| **TC-18** | Báo mất sách & tính bồi thường | 1. Chọn 1 cuốn `ChuaTra` (Giá bìa `110.000đ`).<br>2. Bấm **Báo mất sách & Bồi thường** → Yes. | `GiaBia = 110000`, `TyLeBoiThuongMatSach = 1.00` | `TinhTrangTra = MatSach`, `BANSACH.TinhTrang = Mat` (không xóa, `SoLuongSanSang` KHÔNG tăng), tự sinh `PHIEUPHAT` (`MatSach`, `110.000 đ`). |
| **TC-19** | Xác nhận thu phạt & chặn thu 2 lần | 1. Mở `frmPhieuPhat`, chọn phiếu `ChuaThanhToan`, bấm **Xác nhận thanh toán** → Yes.<br>2. Bấm **Xác nhận thanh toán** lần nữa trên chính phiếu đó. | 1 phiếu phạt chưa thanh toán | Lần 1: chuyển `DaThanhToan`, hỏi in biên lai. Lần 2: chặn và báo phiếu phạt đã được thanh toán. |
| **TC-20** | Biên: Thống kê & Xuất Excel khi không có dữ liệu | 1. Đăng nhập `Admin`, mở `frmThongKe`.<br>2. Chọn khoảng ngày tương lai (VD: `01/01/2030` – `31/01/2030`), bấm **Xem thống kê** rồi bấm **Xuất báo cáo Excel**. | Khoảng ngày không có phiếu mượn/phạt nào | Không lỗi `DBNull` hay chia cho 0 (mọi chỉ số hiển thị `0`), biểu đồ rỗng sạch, xuất tệp `.xlsx` hợp lệ đủ 3 sheet (`TongQuan`, `Top10DauSach`, `SachQuaHan`). |
