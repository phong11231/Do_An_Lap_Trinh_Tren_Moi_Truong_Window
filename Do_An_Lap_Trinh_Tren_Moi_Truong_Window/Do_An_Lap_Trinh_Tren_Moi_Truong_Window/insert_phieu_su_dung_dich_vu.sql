/* =====================================================================
   THÊM DỮ LIỆU PHIẾU SỬ DỤNG DỊCH VỤ (để test form Quản Lý Phiếu DV)
   - Gắn vào các Phiếu Đặt Phòng có sẵn (PDP03..PDP48)
   - Có vài phiếu dùng CHUNG 1 phiếu đặt phòng (PSD18→PDP09, PSD19→PDP01)
     để test "1 phiếu đặt phòng có nhiều phiếu DV".
   - Chạy lại được nhiều lần (xóa PSD03..PSD20 cũ trước rồi insert lại),
     KHÔNG đụng PSD01/PSD02 có sẵn.
   ===================================================================== */
USE Quan_Ly_Khach_San;
GO

/* ---- Dọn data cũ (chỉ PSD03..PSD20), giữ PSD01/PSD02 ---- */
DELETE FROM Chi_Tiet_Phieu_Su_Dung_Dich_Vu
WHERE Ma_Phieu_Su_Dung_Dich_Vu LIKE 'PSD%'
  AND Ma_Phieu_Su_Dung_Dich_Vu NOT IN ('PSD01','PSD02');

DELETE FROM Phieu_Su_Dung_Dich_Vu
WHERE Ma_Phieu_Su_Dung_Dich_Vu LIKE 'PSD%'
  AND Ma_Phieu_Su_Dung_Dich_Vu NOT IN ('PSD01','PSD02');
GO

/* ---- Phiếu sử dụng dịch vụ (phiếu cha) ---- */
INSERT INTO Phieu_Su_Dung_Dich_Vu (Ma_Phieu_Su_Dung_Dich_Vu, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong) VALUES
('PSD03','NV02','PDP03'),
('PSD04','NV03','PDP04'),
('PSD05','NV01','PDP09'),
('PSD06','NV02','PDP10'),
('PSD07','NV03','PDP11'),
('PSD08','NV04','PDP12'),
('PSD09','NV01','PDP13'),
('PSD10','NV02','PDP14'),
('PSD11','NV03','PDP19'),
('PSD12','NV04','PDP20'),
('PSD13','NV01','PDP21'),
('PSD14','NV02','PDP22'),
('PSD15','NV03','PDP25'),
('PSD16','NV04','PDP28'),
('PSD17','NV01','PDP31'),
('PSD18','NV03','PDP09'),   -- cùng PDP09 với PSD05
('PSD19','NV02','PDP01'),   -- cùng PDP01 với PSD01
('PSD20','NV04','PDP40');
GO

/* ---- Chi tiết dịch vụ (phiếu con). Giá: DV01=20k DV02=50k DV03=200k DV04=300k ---- */
INSERT INTO Chi_Tiet_Phieu_Su_Dung_Dich_Vu
   (Ma_Phieu_Su_Dung_Dich_Vu, Ma_Dich_Vu, Ngay_Su_Dung_Dich_Vu, So_Luong, Don_Gia_Rieng) VALUES
-- PSD03 (2 DV)
('PSD03','DV01','2026-11-05',2,20000),
('PSD03','DV02','2026-11-05',1,50000),
-- PSD04 (1)
('PSD04','DV04','2026-11-06',1,300000),
-- PSD05 (3)
('PSD05','DV01','2026-11-10',1,20000),
('PSD05','DV02','2026-11-10',2,50000),
('PSD05','DV03','2026-11-10',1,200000),
-- PSD06 (1)
('PSD06','DV02','2026-11-12',1,50000),
-- PSD07 (2)
('PSD07','DV01','2026-11-14',3,20000),
('PSD07','DV04','2026-11-14',1,300000),
-- PSD08 (2)
('PSD08','DV02','2026-11-15',2,50000),
('PSD08','DV03','2026-11-16',1,200000),
-- PSD09 (1)
('PSD09','DV01','2026-11-18',1,20000),
-- PSD10 (4)
('PSD10','DV01','2026-11-20',2,20000),
('PSD10','DV02','2026-11-20',1,50000),
('PSD10','DV03','2026-11-20',1,200000),
('PSD10','DV04','2026-11-20',1,300000),
-- PSD11 (1)
('PSD11','DV03','2026-11-22',1,200000),
-- PSD12 (2)
('PSD12','DV01','2026-11-24',2,20000),
('PSD12','DV02','2026-11-24',1,50000),
-- PSD13 (1)
('PSD13','DV04','2026-11-25',1,300000),
-- PSD14 (3)
('PSD14','DV01','2026-11-27',1,20000),
('PSD14','DV02','2026-11-27',1,50000),
('PSD14','DV03','2026-11-27',1,200000),
-- PSD15 (1)
('PSD15','DV02','2026-11-28',2,50000),
-- PSD16 (2)
('PSD16','DV01','2026-12-01',1,20000),
('PSD16','DV04','2026-12-01',1,300000),
-- PSD17 (4)
('PSD17','DV01','2026-12-03',1,20000),
('PSD17','DV02','2026-12-03',2,50000),
('PSD17','DV03','2026-12-03',1,200000),
('PSD17','DV04','2026-12-03',1,300000),
-- PSD18 (1)
('PSD18','DV01','2026-12-05',1,20000),
-- PSD19 (2)
('PSD19','DV02','2026-12-06',1,50000),
('PSD19','DV03','2026-12-06',1,200000),
-- PSD20 (1)
('PSD20','DV04','2026-12-08',1,300000);
GO

PRINT 'Xong! Da them 18 phieu DV (PSD03..PSD20) + chi tiet.';
