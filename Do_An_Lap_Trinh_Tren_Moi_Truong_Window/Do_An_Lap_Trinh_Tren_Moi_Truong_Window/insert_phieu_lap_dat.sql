/* =====================================================================
   THÊM DỮ LIỆU PHIẾU LẮP ĐẶT (để test form Lắp Đặt / Quản lý lắp đặt)
   - Mỗi phiếu lắp 1 phòng (Ma_Phong trên header) + nhiều tiện nghi.
   - Tình trạng chỉ "Tốt" / "Hỏng".
   - Chạy lại được: xóa PLD04..PLD15 cũ rồi insert, KHÔNG đụng PLD01-03.
   ===================================================================== */
USE Quan_Ly_Khach_San;
GO

/* ---- Dọn data cũ (chỉ PLD04..PLD15), giữ PLD01/02/03 ---- */
DELETE FROM Chi_Tiet_Phieu_Lap_Dat
WHERE Ma_Phieu_Lap_Dat LIKE 'PLD%'
  AND Ma_Phieu_Lap_Dat NOT IN ('PLD01','PLD02','PLD03');

DELETE FROM Phieu_Lap_Dat
WHERE Ma_Phieu_Lap_Dat LIKE 'PLD%'
  AND Ma_Phieu_Lap_Dat NOT IN ('PLD01','PLD02','PLD03');
GO

/* ---- Phiếu lắp đặt (phiếu cha): 1 phòng + 1 nhân viên ---- */
INSERT INTO Phieu_Lap_Dat (Ma_Phieu_Lap_Dat, Ngay_Lap_Dat, Ma_Nhan_Vien, Ma_Phong) VALUES
('PLD04','2026-11-05','NV02','P102'),
('PLD05','2026-11-06','NV03','P103'),
('PLD06','2026-11-08','NV01','P205'),
('PLD07','2026-11-10','NV02','P210'),
('PLD08','2026-11-12','NV04','P301'),
('PLD09','2026-11-15','NV01','P305'),
('PLD10','2026-11-18','NV02','P402'),
('PLD11','2026-11-20','NV03','P410'),
('PLD12','2026-11-22','NV04','P505'),
('PLD13','2026-11-25','NV01','P512'),
('PLD14','2026-11-28','NV02','P607'),
('PLD15','2026-12-01','NV04','P902');
GO

/* ---- Chi tiết tiện nghi (phiếu con): Ma_Tien_Nghi + Tinh_Trang ---- */
INSERT INTO Chi_Tiet_Phieu_Lap_Dat (Ma_Phieu_Lap_Dat, Ma_Tien_Nghi, Tinh_Trang) VALUES
-- PLD04
('PLD04','TN01',N'Tốt'),
('PLD04','TN02',N'Tốt'),
('PLD04','TN03',N'Hỏng'),
-- PLD05
('PLD05','TN02',N'Tốt'),
('PLD05','TN04',N'Tốt'),
-- PLD06
('PLD06','TN01',N'Tốt'),
('PLD06','TN02',N'Hỏng'),
('PLD06','TN05',N'Tốt'),
-- PLD07
('PLD07','TN03',N'Tốt'),
-- PLD08 (full 5 tiện nghi)
('PLD08','TN01',N'Tốt'),
('PLD08','TN02',N'Tốt'),
('PLD08','TN03',N'Tốt'),
('PLD08','TN04',N'Hỏng'),
('PLD08','TN05',N'Tốt'),
-- PLD09
('PLD09','TN02',N'Hỏng'),
('PLD09','TN04',N'Tốt'),
-- PLD10
('PLD10','TN01',N'Tốt'),
('PLD10','TN05',N'Hỏng'),
-- PLD11
('PLD11','TN01',N'Tốt'),
('PLD11','TN02',N'Tốt'),
('PLD11','TN03',N'Tốt'),
-- PLD12
('PLD12','TN04',N'Tốt'),
('PLD12','TN05',N'Tốt'),
-- PLD13
('PLD13','TN01',N'Hỏng'),
-- PLD14
('PLD14','TN02',N'Tốt'),
('PLD14','TN03',N'Tốt'),
('PLD14','TN04',N'Tốt'),
-- PLD15
('PLD15','TN01',N'Tốt'),
('PLD15','TN02',N'Tốt'),
('PLD15','TN03',N'Hỏng'),
('PLD15','TN05',N'Tốt');
GO

PRINT 'Xong! Da them 12 phieu lap dat (PLD04..PLD15) + chi tiet tien nghi.';
