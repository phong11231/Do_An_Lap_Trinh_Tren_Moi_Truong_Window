USE QLBANHANG;
SET NOCOUNT ON;

-- Xoa du lieu cu (con truoc, cha sau) de chay lai khong bi trung
DELETE FROM CTHD;
DELETE FROM HOADON;
DELETE FROM VATTU;
DELETE FROM KHACHHANG;

-- ===== VATTU =====
INSERT INTO VATTU (MAVT, TENVT, DVT, GIAMUA, SLTON) VALUES
('VT01', N'Xi măng', N'Bao', 50000, 5000),
('VT02', N'Cát', N'Khối', 45000, 50000),
('VT03', N'Gạch', N'Viên', 120, 800000),
('VT04', N'Gạch', N'Viên', 110, 800000),
('VT05', N'Đá lớn', N'Khối', 25000, 100000),
('VT06', N'Đá nhỏ', N'Khối', 33000, 100000),
('VT07', N'Lam gió', N'Cái', 15000, 50000);

-- ===== KHACHHANG =====
INSERT INTO KHACHHANG (MAKH, TENKH, DIACHI, DT, EMAIL) VALUES
('KH01', N'Nguyễn Thị Bé',   N'Tân Bình',   '0913457895', 'bnt@yahoo.com'),
('KH02', N'Lê Hoàng Nam',    N'Bình Chánh', '0939878987', 'namlehoang@gmail.com'),
('KH03', N'Trần Thị Chiêu',  N'Tân Bình',   '0738457895', NULL),
('KH04', N'Mai Thị Quế Anh', N'Bình Chánh', NULL,         NULL),
('KH05', N'Lê Văn Sáng',     N'Quận 10',    NULL,         'sanglv@hcm.vnn.vn'),
('KH06', N'Trần Hoàng',      N'Tân Bình',   '0903457897', NULL);

-- ===== HOADON =====  (ngay dinh dang YYYY-MM-DD cho chuan)
INSERT INTO HOADON (MAHD, NGAY, MAKH, TONGTG) VALUES
('HD001', '2010-05-12', 'KH01', NULL),
('HD002', '2010-05-25', 'KH02', NULL),
('HD003', '2010-05-25', 'KH01', NULL),
('HD004', '2010-05-25', 'KH04', NULL),
('HD005', '2010-05-26', 'KH04', NULL),
('HD006', '2010-06-02', 'KH03', NULL),
('HD007', '2010-06-22', 'KH04', NULL),
('HD008', '2010-06-25', 'KH03', NULL),
('HD009', '2010-08-15', 'KH04', NULL),
('HD010', '2010-09-30', 'KH01', NULL);

-- ===== CTHD =====
INSERT INTO CTHD (MAHD, MAVT, SL, KHUYENMAI, GIABAN) VALUES
('HD001', 'VT01', 5,     NULL, 52000),
('HD001', 'VT05', 10,    NULL, 30000),
('HD002', 'VT03', 10000, NULL, 150),
('HD003', 'VT02', 20,    NULL, 55000),
('HD004', 'VT03', 50000, NULL, 150),
('HD004', 'VT04', 20000, NULL, 120),
('HD005', 'VT05', 10,    NULL, 30000),
('HD005', 'VT06', 15,    NULL, 35000),
('HD005', 'VT07', 20,    NULL, 17000),
('HD006', 'VT04', 10000, NULL, 120),
('HD007', 'VT04', 20000, NULL, 125),
('HD008', 'VT01', 100,   NULL, 55000),
('HD008', 'VT02', 20,    NULL, 47000),
('HD009', 'VT02', 25,    NULL, 48000),
('HD010', 'VT01', 25,    NULL, 57000);

PRINT 'DA INSERT XONG';
