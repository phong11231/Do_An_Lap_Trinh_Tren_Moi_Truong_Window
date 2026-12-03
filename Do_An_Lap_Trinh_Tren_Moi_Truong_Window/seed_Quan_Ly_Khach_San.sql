-- =====================================================================
-- DU LIEU MAU cho DB Quan_Ly_Khach_San
-- Chay: sqlcmd -S .\SQLEXPRESS -d Quan_Ly_Khach_San -E -f 65001 -i seed_Quan_Ly_Khach_San.sql
-- =====================================================================
SET NOCOUNT ON;

-- 1) XOA het du lieu cu (con -> cha) de chay lai khong bi trung khoa
DELETE FROM Hoa_Don;
DELETE FROM Chi_Tiet_Phieu_Den_Bu;
DELETE FROM Phieu_Den_Bu;
DELETE FROM Chi_Tiet_Phieu_Su_Dung_Dich_Vu;
DELETE FROM Phieu_Su_Dung_Dich_Vu;
DELETE FROM Chi_Tiet_Phieu_Lap_Dat;
DELETE FROM Phieu_Lap_Dat;
DELETE FROM Chi_Tiet_Dat_Phong;
DELETE FROM Phieu_Dat_Phong;
DELETE FROM Phong;
DELETE FROM Nhan_Vien;
DELETE FROM Khach_Hang;
DELETE FROM Dich_Vu;
DELETE FROM Tien_Nghi;
DELETE FROM Khu_Vuc;

-- 2) BANG CHA (khong co khoa ngoai)

-- Khu_Vuc
INSERT INTO Khu_Vuc (Ma_Khu_Vuc, Ten_Khu_Vuc) VALUES
 (N'KV01', N'Tòa A'),
 (N'KV02', N'Tòa B'),
 (N'KV03', N'Khu Villa');

-- Tien_Nghi
INSERT INTO Tien_Nghi (Ma_Tien_Nghi, Ten_Tien_Nghi) VALUES
 (N'TN01', N'Tivi'),
 (N'TN02', N'Máy lạnh'),
 (N'TN03', N'Tủ lạnh'),
 (N'TN04', N'Máy nước nóng'),
 (N'TN05', N'Minibar');

-- Dich_Vu (co cot ten la [Dich_Vu] - phai dat trong ngoac vuong)
INSERT INTO Dich_Vu (Ma_Dich_Vu, Ten_Dich_Vu, Don_Vi_Tinh, Don_Gia_Rieng, [Dich_Vu]) VALUES
 (N'DV01', N'Giặt ủi',           N'Kg',   20000,  N'Tiện ích'),
 (N'DV02', N'Ăn sáng',           N'Suất', 50000,  N'Ẩm thực'),
 (N'DV03', N'Đưa đón sân bay',   N'Lượt', 200000, N'Di chuyển'),
 (N'DV04', N'Spa',               N'Lượt', 300000, N'Thư giãn');

-- Khach_Hang (co SDT + Gioi_Tinh moi)
INSERT INTO Khach_Hang (Ma_Khach_Hang, Ten_Khach_Hang, CCCD, Quoc_Tich, So_Dien_Thoai_Khach_Hang, Gioi_Tinh_Khach_Hang) VALUES
 (N'KH01', N'Nguyễn Văn An',   N'079201001111', N'Việt Nam', N'0901111111', N'Nam'),
 (N'KH02', N'Trần Thị Bình',   N'079201002222', N'Việt Nam', N'0902222222', N'Nữ'),
 (N'KH03', N'Lê Hoàng Cường',  N'079201003333', N'Việt Nam', N'0903333333', N'Nam'),
 (N'KH04', N'Phạm Thị Dung',   N'079201004444', N'Việt Nam', N'0904444444', N'Nữ'),
 (N'KH05', N'John Smith',      N'P1234567',     N'Mỹ',       N'0905555555', N'Nam'),
 (N'KH06', N'Kim Ji Won',      N'K7654321',     N'Hàn Quốc', N'0906666666', N'Nữ');

-- Nhan_Vien (co SDT + Gioi_Tinh moi)
INSERT INTO Nhan_Vien (Ma_Nhan_Vien, Ten_Nhan_Vien, CCCD, Chuc_Vu, So_Dien_Thoai_Nhan_Vien, Gioi_Tinh_Nhan_Vien) VALUES
 (N'NV01', N'Võ Thành Long',  N'079199011111', N'Quản lý',  N'0911111111', N'Nam'),
 (N'NV02', N'Đặng Thu Hà',    N'079199022222', N'Lễ tân',   N'0912222222', N'Nữ'),
 (N'NV03', N'Bùi Minh Khoa',  N'079199033333', N'Lễ tân',   N'0913333333', N'Nam'),
 (N'NV04', N'Ngô Thị Lan',    N'079199044444', N'Phục vụ',  N'0914444444', N'Nữ');

-- 3) BANG CON cap 1

-- Phong (FK -> Khu_Vuc)
INSERT INTO Phong (Ma_Phong, So_Nguoi_Toi_Da, Don_Gia_Theo_Ngay, Loai_Phong, Trang_Thai, Ma_Khu_Vuc) VALUES
 (N'P101', 2, 500000,  N'Standard', N'Trống', N'KV01'),
 (N'P102', 2, 500000,  N'Standard', N'Trống', N'KV01'),
 (N'P201', 3, 800000,  N'Deluxe',   N'Trống', N'KV01'),
 (N'P202', 3, 800000,  N'Deluxe',   N'Trống', N'KV02'),
 (N'P301', 4, 1200000, N'Suite',    N'Trống', N'KV02'),
 (N'P302', 4, 1200000, N'Suite',    N'Trống', N'KV02'),
 (N'V01',  6, 2500000, N'Villa',    N'Trống', N'KV03'),
 (N'V02',  6, 2500000, N'Villa',    N'Trống', N'KV03');

-- Phieu_Dat_Phong (FK -> Nhan_Vien, Khach_Hang). Ngay_Lap_Phieu_Dat_Phong la nvarchar.
INSERT INTO Phieu_Dat_Phong (Ma_Phieu_Dat_Phong, Ngay_Lap_Phieu_Dat_Phong, Ngay_Nhan_Phong, Ngay_Tra_Du_Kien, Tien_Coc, Ma_Nhan_Vien, Ma_Khach_Hang) VALUES
 (N'PDP01', N'2026-11-01', '2026-11-05', '2026-11-07', 250000,  N'NV02', N'KH01'),
 (N'PDP02', N'2026-11-10', '2026-11-12', '2026-11-15', 650000,  N'NV03', N'KH02'),
 (N'PDP03', N'2026-11-20', '2026-11-25', '2026-11-28', 600000,  N'NV02', N'KH05'),
 (N'PDP04', N'2026-12-01', '2026-12-03', '2026-12-05', 1250000, N'NV03', N'KH03');

-- Chi_Tiet_Dat_Phong (FK -> Phieu_Dat_Phong, Phong). Gia_Phong = don gia/ngay luc dat (snapshot).
INSERT INTO Chi_Tiet_Dat_Phong (Ma_Phieu_Dat_Phong, Ma_Phong, Gia_Phong) VALUES
 (N'PDP01', N'P101', 500000),
 (N'PDP02', N'P201', 800000),
 (N'PDP02', N'P102', 500000),
 (N'PDP03', N'P301', 1200000),
 (N'PDP04', N'V01',  2500000);

-- Phieu_Lap_Dat (FK -> Nhan_Vien, Phong)
INSERT INTO Phieu_Lap_Dat (Ma_Phieu_Lap_Dat, Ngay_Lap_Dat, Ma_Nhan_Vien, Ma_Phong) VALUES
 (N'PLD01', '2026-10-01', N'NV01', N'P101'),
 (N'PLD02', '2026-10-01', N'NV01', N'P201'),
 (N'PLD03', '2026-10-02', N'NV04', N'V01');

-- Chi_Tiet_Phieu_Lap_Dat (FK -> Phieu_Lap_Dat, Tien_Nghi)
INSERT INTO Chi_Tiet_Phieu_Lap_Dat (Ma_Phieu_Lap_Dat, Ma_Tien_Nghi, Tinh_Trang) VALUES
 (N'PLD01', N'TN01', N'Tốt'),
 (N'PLD01', N'TN02', N'Tốt'),
 (N'PLD02', N'TN02', N'Tốt'),
 (N'PLD02', N'TN03', N'Tốt'),
 (N'PLD03', N'TN02', N'Tốt'),
 (N'PLD03', N'TN05', N'Tốt');

-- Phieu_Su_Dung_Dich_Vu (FK -> Nhan_Vien, Phieu_Dat_Phong)
INSERT INTO Phieu_Su_Dung_Dich_Vu (Ma_Phieu_Su_Dung_Dich_Vu, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong) VALUES
 (N'PSD01', N'NV04', N'PDP01'),
 (N'PSD02', N'NV04', N'PDP02');

-- Chi_Tiet_Phieu_Su_Dung_Dich_Vu (FK -> Phieu_Su_Dung_Dich_Vu, Dich_Vu)
INSERT INTO Chi_Tiet_Phieu_Su_Dung_Dich_Vu (Ma_Phieu_Su_Dung_Dich_Vu, Ma_Dich_Vu, Ngay_Su_Dung_Dich_Vu, So_Luong, Don_Gia_Rieng) VALUES
 (N'PSD01', N'DV02', '2026-11-05', 2, 50000),
 (N'PSD01', N'DV01', '2026-11-06', 3, 20000),
 (N'PSD02', N'DV04', '2026-11-13', 1, 300000);

-- Phieu_Den_Bu (FK -> Nhan_Vien, Phieu_Dat_Phong). Cot ngay co ten "Ngay_Lap_ Phieu" (CO khoang trang).
INSERT INTO Phieu_Den_Bu (Ma_Phieu_Den_Bu, [Ngay_Lap_ Phieu], Tong_Tien_Den_Bu, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong) VALUES
 (N'PDB01', '2026-11-07', 200000, N'NV02', N'PDP01');

-- Chi_Tiet_Phieu_Den_Bu (FK -> Phieu_Den_Bu, Tien_Nghi)
INSERT INTO Chi_Tiet_Phieu_Den_Bu (Ma_Phieu_Den_Bu, Ma_Tien_Nghi, So_Luong_Den_Bu, Don_Gia_Den_Bu) VALUES
 (N'PDB01', N'TN05', 1, 200000);

-- Hoa_Don (FK -> Nhan_Vien, Phieu_Dat_Phong)
INSERT INTO Hoa_Don (Ma_Hoa_Don, Ngay_Lap_Hoa_Don, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong, Tong_Tien) VALUES
 (N'HD01', '2026-11-07', N'NV02', N'PDP01', 1200000),
 (N'HD02', '2026-11-15', N'NV03', N'PDP02', 2600000);

PRINT N'=== SEED DONE ===';
