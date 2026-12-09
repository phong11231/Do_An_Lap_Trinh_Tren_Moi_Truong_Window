# ĐỒ ÁN: HỆ THỐNG QUẢN LÝ KHÁCH SẠN
**Môn: Lập trình trên môi trường Windows — C# WinForms & SQL Server**

---

## CHƯƠNG 1. TỔNG QUAN ĐỀ TÀI

### 1.1. Lý do chọn đề tài
Ngành khách sạn ngày càng phát triển, lượng khách và nghiệp vụ phát sinh lớn khiến việc quản lý thủ công (sổ sách, giấy tờ) trở nên chậm chạp, dễ sai sót và khó tra cứu. Việc xây dựng một phần mềm quản lý khách sạn giúp tin học hóa toàn bộ quy trình: quản lý phòng, tiện nghi, đặt phòng, dịch vụ và thanh toán một cách nhanh chóng, chính xác và có thể thống kê – báo cáo.

### 1.2. Mục tiêu đề tài
Xây dựng ứng dụng Windows Forms (C#) kết nối cơ sở dữ liệu SQL Server, cho phép:
- Quản lý danh mục: khu vực, loại phòng, phòng, tiện nghi, dịch vụ.
- Quản lý nghiệp vụ lễ tân: đặt phòng, nhận phòng (check-in), trả phòng (check-out).
- Quản lý tài sản: lắp đặt, luân chuyển tiện nghi và xử lý đền bù hư hỏng.
- Quản lý thanh toán: ghi nhận dịch vụ và lập hóa đơn.
- Phân quyền người dùng và thống kê – báo cáo doanh thu.

---

## CHƯƠNG 3. PHÂN TÍCH VÀ THIẾT KẾ

## 3.1. MÔ TẢ BÀI TOÁN

Một khách sạn có nhu cầu tin học hóa công tác **quản lý tài sản (tiện nghi)** và **quản lý việc thuê phòng**. Hệ thống được xây dựng nhằm thay thế cách quản lý thủ công, giúp lưu trữ, tra cứu và xử lý thông tin nhanh chóng, chính xác. Nội dung bài toán được mô tả như sau:

**a) Quản lý khu vực và phòng**
Khách sạn được chia thành nhiều **khu vực**, mỗi khu vực gồm nhiều **phòng**. Mỗi phòng được phân biệt bằng **số phòng**, có **số người ở tối đa** và **đơn giá thuê** tính theo ngày. Mỗi phòng thuộc một **loại phòng** nhất định (phòng thường, phòng VIP, phòng gia đình…). Mỗi phòng luôn có một **trạng thái** (trống, đã đặt, đang thuê, đang dọn, bảo trì) để hệ thống biết phòng nào có thể cho thuê.

**b) Quản lý tiện nghi**
Mỗi phòng được trang bị một số **tiện nghi** (ti vi, tủ lạnh, điện thoại, máy lạnh…). Các tiện nghi cùng loại được đánh **số thứ tự** để phân biệt. Một tiện nghi có thể được luân chuyển, lắp đặt cho nhiều phòng khác nhau; việc này được quản lý và theo dõi tình trạng thông qua **phiếu lắp đặt**. Khi nhân viên muốn luân chuyển hoặc trang bị tiện nghi cho phòng, phải lập phiếu lắp đặt ghi rõ **ngày lắp** và **tình trạng** của tiện nghi. Trong một ngày, một tiện nghi chỉ được lắp đặt cho một phòng duy nhất.

**c) Quản lý đặt và thuê phòng**
Khách hàng có thể liên hệ đặt phòng qua **điện thoại, website** hoặc **trực tiếp** tại quầy lễ tân. Nhân viên kiểm tra thông tin phòng còn trống và số người ở để tư vấn, chọn phòng phù hợp, đồng thời ghi nhận **họ tên, số CMND/CCCD, quốc tịch** của khách và những người ở cùng phòng. Hệ thống lập **phiếu đặt phòng** ghi rõ thông tin phòng, **ngày nhận**, **ngày trả dự kiến** và **tiền cọc**. Sau khi khách đến nhận phòng (check-in), trạng thái phòng được cập nhật tương ứng.

**d) Quản lý dịch vụ**
Trong quá trình lưu trú, khách có thể sử dụng thêm các **dịch vụ** (thuê xe, tắm hơi, ăn sáng, karaoke…). Mỗi dịch vụ có **mã dịch vụ, tên, đơn vị tính** và **đơn giá** riêng. Mỗi lần khách sử dụng dịch vụ, hệ thống ghi nhận bằng **phiếu sử dụng dịch vụ** gồm **ngày sử dụng** và **số lượng**. Nếu trong một ngày khách dùng một dịch vụ nhiều lần, chi phí được cộng dồn.

**e) Trả phòng, thanh toán và đền bù**
Khi khách trả phòng (check-out), nhân viên buồng phòng kiểm tra lại tiện nghi và tình trạng phòng, báo cho lễ tân. Nếu phát hiện **hư hỏng hoặc mất mát**, khách phải **đền bù** theo quy định của khách sạn (mức đền bù tùy theo từng tiện nghi và mức độ thiệt hại), được ghi nhận bằng **phiếu đền bù**. Sau đó, nhân viên lập **hóa đơn** gồm **tiền thuê phòng**, **tiền sử dụng dịch vụ** và **tiền đền bù (nếu có)**, hoàn tất quá trình thanh toán.

**f) Phân quyền và báo cáo**
Hệ thống có **tài khoản đăng nhập** và **phân quyền** theo vai trò (quản trị viên, nhân viên lễ tân). Ngoài ra, hệ thống cho phép **thống kê doanh thu** theo ngày/tháng, danh sách phòng đang thuê, tình trạng tiện nghi và lịch sử sử dụng dịch vụ.

---

## 3.2. QUY TRÌNH NGHIỆP VỤ (vòng đời một lượt khách)

| Bước | Tên bước | Nghiệp vụ |
|------|----------|-----------|
| 1 | **Đặt phòng** | Khách liên hệ (điện thoại/web/trực tiếp). Lễ tân kiểm tra phòng trống theo ngày, lập phiếu đặt phòng, thu tiền cọc. |
| 2 | **Nhận phòng (check-in)** | Xác nhận đặt phòng, kiểm tra giấy tờ (CCCD), gán phòng cụ thể, cập nhật trạng thái phòng → "đang thuê". |
| 3 | **Lưu trú & dùng dịch vụ** | Khách sử dụng dịch vụ; mỗi lần dùng được ghi vào phiếu sử dụng dịch vụ gắn với lượt đặt phòng. |
| 4 | **Trả phòng (check-out)** | Buồng phòng kiểm tra tiện nghi; nếu hư hỏng/mất mát thì lập phiếu đền bù. |
| 5 | **Lập hóa đơn & thanh toán** | Tổng hợp tiền phòng + dịch vụ + đền bù thành hóa đơn, trừ tiền cọc, thu thanh toán. |
| 6 | **Dọn phòng** | Buồng phòng dọn dẹp, cập nhật trạng thái phòng → "sẵn sàng" để cho thuê tiếp. |

**Quy tắc nghiệp vụ quan trọng:**
- Một phòng chỉ cho thuê được khi không có lượt đặt nào trùng khoảng thời gian (ngày nhận → ngày trả).
- Trạng thái phòng được cập nhật xuyên suốt: Trống → Đã đặt → Đang thuê → Đang dọn → Sẵn sàng (hoặc Bảo trì).

---

## 3.3. YÊU CẦU CHỨC NĂNG

**Nhóm 1 — Quản lý danh mục**
- Thêm/sửa/xóa: Khu vực, Loại phòng, Phòng, Tiện nghi, Dịch vụ.

**Nhóm 2 — Nghiệp vụ lễ tân**
- Lập phiếu đặt phòng; kiểm tra phòng trống theo ngày.
- Check-in, check-out; cập nhật trạng thái phòng.

**Nhóm 3 — Quản lý tài sản**
- Lập phiếu lắp đặt / luân chuyển tiện nghi.
- Lập phiếu đền bù khi hư hỏng.

**Nhóm 4 — Thanh toán**
- Ghi nhận phiếu sử dụng dịch vụ.
- Lập hóa đơn (phòng + dịch vụ + đền bù − cọc).

**Nhóm 5 — Hệ thống**
- Đăng nhập, phân quyền (Admin / Lễ tân).

**Nhóm 6 — Báo cáo – thống kê**
- Thống kê doanh thu theo ngày/tháng; danh sách phòng đang thuê.

---

## 3.4. DANH SÁCH CÁC THỰC THỂ (THIẾT KẾ CHI TIẾT — 16 bảng)

### Nhóm danh mục
| Bảng | Thuộc tính | Khóa / Ràng buộc |
|---|---|---|
| **Khu_Vuc** | Ma_Khu_Vuc, Ten_Khu_Vuc | PK: Ma_Khu_Vuc |
| **Phong** | Ma_Phong, Ma_Khu_Vuc, Loai_Phong, So_Nguoi_Toi_Da, Don_Gia_Theo_Ngay, Trang_Thai | PK: Ma_Phong · FK: Ma_Khu_Vuc |
| **Tien_Nghi** | Ma_Tien_Nghi, Ten_Tien_Nghi, Don_Gia_Den_Bu | PK: Ma_Tien_Nghi |
| **Dich_Vu** | Ma_Dich_Vu, Ten_Dich_Vu, Don_Vi_Tinh, Don_Gia_Rieng | PK: Ma_Dich_Vu |

### Nhóm con người
| Bảng | Thuộc tính | Khóa / Ràng buộc |
|---|---|---|
| **Khach_Hang** | Ma_Khach_Hang, Ten_Khach_Hang, CCCD, Quoc_Tich, So_Dien_Thoai | PK: Ma_Khach_Hang · UNIQUE: CCCD |
| **Nhan_Vien** | Ma_Nhan_Vien, Ten_Nhan_Vien, CCCD, Chuc_Vu | PK: Ma_Nhan_Vien · UNIQUE: CCCD |
| **Tai_Khoan** *(tùy)* | Ten_Dang_Nhap, Mat_Khau, Quyen, Ma_Nhan_Vien | PK: Ten_Dang_Nhap · FK: Ma_Nhan_Vien |

### Nhóm lắp đặt tiện nghi (nhiều–nhiều)
| Bảng | Thuộc tính | Khóa / Ràng buộc |
|---|---|---|
| **Phieu_Lap_Dat** | Ma_Phieu_Lap_Dat, Ma_Phong, Ma_Nhan_Vien, Ngay_Lap_Dat | PK · FK: Ma_Phong, Ma_Nhan_Vien |
| **Chi_Tiet_Phieu_Lap_Dat** | Ma_Phieu_Lap_Dat, Ma_Tien_Nghi, Tinh_Trang | PK ghép: (Ma_Phieu_Lap_Dat, Ma_Tien_Nghi) |

### Nhóm đặt phòng (TRỤC CHÍNH)
| Bảng | Thuộc tính | Khóa / Ràng buộc |
|---|---|---|
| **Phieu_Dat_Phong** | Ma_Phieu_Dat_Phong, Ma_Khach_Hang, Ma_Nhan_Vien, Ngay_Lap_Phieu, Ngay_Nhan_Phong, Ngay_Tra_Du_Kien, Tien_Coc | PK · FK: Ma_Khach_Hang, Ma_Nhan_Vien |
| **Chi_Tiet_Phieu_Dat_Phong** | Ma_Phieu_Dat_Phong, Ma_Phong, Gia_Phong_Luc_Dat | PK ghép: (Ma_Phieu_Dat_Phong, Ma_Phong) · FK: Ma_Phong |

### Nhóm dịch vụ (nhiều–nhiều)
| Bảng | Thuộc tính | Khóa / Ràng buộc |
|---|---|---|
| **Phieu_Su_Dung_Dich_Vu** | Ma_Phieu_SDDV, Ma_Phieu_Dat_Phong, Ma_Nhan_Vien, Ngay_Lap | PK · FK: Ma_Phieu_Dat_Phong, Ma_Nhan_Vien |
| **Chi_Tiet_Phieu_Su_Dung_Dich_Vu** | Ma_Phieu_SDDV, Ma_Dich_Vu, Ngay_Su_Dung, So_Luong, Don_Gia | PK ghép: (Ma_Phieu_SDDV, Ma_Dich_Vu, Ngay_Su_Dung) · FK: Ma_Dich_Vu |

### Nhóm đền bù
| Bảng | Thuộc tính | Khóa / Ràng buộc |
|---|---|---|
| **Phieu_Den_Bu** | Ma_Phieu_Den_Bu, Ma_Phieu_Dat_Phong, Ma_Nhan_Vien, Ngay_Lap, Tong_Tien_Den_Bu | PK · FK: Ma_Phieu_Dat_Phong, Ma_Nhan_Vien |
| **Chi_Tiet_Phieu_Den_Bu** *(tùy)* | Ma_Phieu_Den_Bu, Ma_Tien_Nghi, So_Luong, Don_Gia_Den_Bu | PK ghép: (Ma_Phieu_Den_Bu, Ma_Tien_Nghi) |

### Nhóm hóa đơn
| Bảng | Thuộc tính | Khóa / Ràng buộc |
|---|---|---|
| **Hoa_Don** | Ma_Hoa_Don, Ma_Phieu_Dat_Phong, Ma_Nhan_Vien, Ngay_Lap_Hoa_Don, Tong_Tien, Hinh_Thuc_Thanh_Toan, Trang_Thai_Thanh_Toan | PK · FK: Ma_Phieu_Dat_Phong, Ma_Nhan_Vien |

---

## 3.5. GHI CHÚ THIẾT KẾ (các quyết định quan trọng)

1. **Trục chính là `Phieu_Dat_Phong` (lượt đặt):** mọi nghiệp vụ trong một lần ở (dịch vụ, đền bù, hóa đơn) đều liên kết về lượt đặt → tổng hợp hóa đơn theo từng lần ở, không lẫn giữa các lần.
2. **Lưu "snapshot" đơn giá:** `Gia_Phong_Luc_Dat` (ở Phieu_Dat_Phong) và `Don_Gia` (ở chi tiết dịch vụ) chép giá tại thời điểm giao dịch → sau này đổi bảng giá không làm sai hóa đơn cũ.
3. **Ngày trả thực tế = ngày lập hóa đơn:** không lưu cột `Ngay_Tra_Thuc_Te` trùng lặp; dùng `Hoa_Don.Ngay_Lap_Hoa_Don` làm mốc trả phòng thực tế (trả phòng và lập hóa đơn cùng thời điểm). → Số đêm = `Ngay_Lap_Hoa_Don` − `Ngay_Nhan_Phong`.
4. **Khóa chính ghép** ở các bảng chi tiết (phân biệt theo dịch vụ / tiện nghi / ngày).
5. **Ràng buộc UNIQUE** trên `CCCD` (nhân viên, khách hàng) để tránh trùng định danh.
6. **Trạng thái phòng** lưu ở cột `Phong.Trang_Thai` (trống / đã đặt / đang ở / đang dọn / bảo trì) — đơn giản, phù hợp phạm vi đồ án.

### Các quan hệ chính
- `Khu_Vuc` (1)—(N) `Phong`.
- `Khach_Hang` (1)—(N) `Phieu_Dat_Phong`.
- `Phieu_Dat_Phong` (N)—(M) `Phong` → qua `Chi_Tiet_Phieu_Dat_Phong` (1 phiếu đặt nhiều phòng).
- `Phieu_Dat_Phong` (1)—(N) `Phieu_Su_Dung_Dich_Vu`, `Phieu_Den_Bu`; (1)—(1) `Hoa_Don`.
- `Phieu_Su_Dung_Dich_Vu` (N)—(M) `Dich_Vu` → qua `Chi_Tiet_Phieu_Su_Dung_Dich_Vu`.
- `Phong` (N)—(M) `Tien_Nghi` → qua `Phieu_Lap_Dat` + `Chi_Tiet_Phieu_Lap_Dat`.
