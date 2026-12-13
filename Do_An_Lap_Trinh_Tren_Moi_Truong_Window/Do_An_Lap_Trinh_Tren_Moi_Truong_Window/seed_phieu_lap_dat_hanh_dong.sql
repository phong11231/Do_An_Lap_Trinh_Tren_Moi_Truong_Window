-- ============================================================
--  SEED: nhiều phiếu LẮP + phiếu GỠ (Hanh_Dong)
--  Chạy:  sqlcmd -S ".\SQLEXPRESS" -d "Quan_Ly_Khach_San" -E -b -f 65001 -i seed_phieu_lap_dat_hanh_dong.sql
--  - Tạo 40 phiếu Lắp: gán tiện nghi "Chưa lắp đặt" vào phòng chưa có tiện nghi.
--  - Tạo 10 phiếu Gỡ : gỡ 1/4 số phòng đó -> lịch sử Lắp->Gỡ, tiện nghi về "Chưa lắp đặt".
--  - Giữ đúng ràng buộc: tình trạng tiện nghi khớp sự kiện gần nhất.
--  LƯU Ý: chạy LẠI sẽ sinh thêm phiếu mới (mã nối tiếp), không trùng - đừng chạy 2 lần nếu không muốn dư.
-- ============================================================
SET NOCOUNT ON;

DROP TABLE IF EXISTS #TN;
DROP TABLE IF EXISTS #RM;
DROP TABLE IF EXISTS #MAP;
DROP TABLE IF EXISTS #GOROOM;

DECLARE @today     DATE = CAST(GETDATE() AS DATE);
DECLARE @groupSize INT  = 2;    -- số tiện nghi mỗi phòng
DECLARE @numRooms  INT  = 40;   -- số phòng lắp (= số phiếu Lắp)
DECLARE @base      INT  = (SELECT ISNULL(MAX(CAST(SUBSTRING(Ma_Phieu_Lap_Dat,4,10) AS INT)),0)
                           FROM Phieu_Lap_Dat);   -- mã phiếu lớn nhất hiện có

-- ===== Tiện nghi đang trống, đánh số thứ tự =====
SELECT TOP (@groupSize * @numRooms)
       Ma_Tien_Nghi,
       ROW_NUMBER() OVER (ORDER BY Ma_Tien_Nghi) AS rn
INTO #TN
FROM Tien_Nghi
WHERE Tinh_Trang_Lap_Dat = N'Chưa lắp đặt';

-- ===== Phòng chưa có tiện nghi đang lắp, đánh số thứ tự =====
SELECT TOP (@numRooms)
       p.Ma_Phong,
       ROW_NUMBER() OVER (ORDER BY p.Ma_Phong) AS rn
INTO #RM
FROM Phong p
WHERE NOT EXISTS (
    SELECT 1 FROM Phieu_Lap_Dat pl
    WHERE pl.Ma_Phong = p.Ma_Phong AND pl.Hanh_Dong = N'Lắp'
);

-- ===== Gán tiện nghi -> phòng (nhóm @groupSize), sinh mã phiếu + ngày =====
-- tiện nghi rn thuộc phòng thứ ((rn-1)/groupSize)+1
SELECT
    t.Ma_Tien_Nghi,
    r.Ma_Phong,
    r.rn AS room_idx,
    'PLD' + CAST(@base + r.rn AS VARCHAR(10))              AS Ma_Phieu,
    DATEADD(DAY, -(60 - r.rn), @today)                     AS Ngay   -- lắp cách đây 20..59 ngày
INTO #MAP
FROM #TN t
JOIN #RM r ON ((t.rn - 1) / @groupSize) + 1 = r.rn;

-- ===== Chèn phiếu LẮP (1 phiếu / phòng) =====
INSERT INTO Phieu_Lap_Dat (Ma_Phieu_Lap_Dat, Ngay_Lap_Dat, Ma_Nhan_Vien, Ma_Phong, Hanh_Dong)
SELECT DISTINCT
    Ma_Phieu,
    Ngay,
    'NV0' + CAST(((room_idx - 1) % 4) + 1 AS VARCHAR(1)),   -- xoay vòng NV01..NV04
    Ma_Phong,
    N'Lắp'
FROM #MAP;

-- ===== Chèn chi tiết LẮP (mặc định Tốt) =====
INSERT INTO Chi_Tiet_Phieu_Lap_Dat (Ma_Phieu_Lap_Dat, Ma_Tien_Nghi, Tinh_Trang)
SELECT Ma_Phieu, Ma_Tien_Nghi, N'Tốt'
FROM #MAP;

-- ===== Cập nhật tiện nghi -> Đã lắp đặt =====
UPDATE Tien_Nghi SET Tinh_Trang_Lap_Dat = N'Đã lắp đặt'
WHERE Ma_Tien_Nghi IN (SELECT Ma_Tien_Nghi FROM #MAP);

-- ============================================================
--  PHẦN GỠ: gỡ 1/4 số phòng (room_idx chia hết 4)
-- ============================================================
DECLARE @base2 INT = @base + @numRooms;   -- mã phiếu Gỡ nối tiếp sau phiếu Lắp

-- 1 dòng / phòng: DISTINCT phòng TRƯỚC, rồi mới đánh số (tránh #MAP có 2 dòng/phòng làm nhân đôi)
SELECT room_idx, Ma_Phong, Ngay_Lap,
       ROW_NUMBER() OVER (ORDER BY room_idx) AS grn
INTO #GOROOM
FROM (
    SELECT DISTINCT room_idx, Ma_Phong, Ngay AS Ngay_Lap
    FROM #MAP
    WHERE room_idx % 4 = 0
) x;

-- Phiếu GỠ (ngày = ngày lắp + 5, vẫn trong quá khứ)
INSERT INTO Phieu_Lap_Dat (Ma_Phieu_Lap_Dat, Ngay_Lap_Dat, Ma_Nhan_Vien, Ma_Phong, Hanh_Dong)
SELECT
    'PLD' + CAST(@base2 + grn AS VARCHAR(10)),
    DATEADD(DAY, 5, Ngay_Lap),
    'NV0' + CAST(((room_idx - 1) % 4) + 1 AS VARCHAR(1)),
    Ma_Phong,
    N'Gỡ'
FROM #GOROOM;

-- Chi tiết GỠ: cùng tiện nghi với phiếu Lắp của phòng đó, chép tình trạng (ở đây là Tốt)
INSERT INTO Chi_Tiet_Phieu_Lap_Dat (Ma_Phieu_Lap_Dat, Ma_Tien_Nghi, Tinh_Trang)
SELECT 'PLD' + CAST(@base2 + g.grn AS VARCHAR(10)), m.Ma_Tien_Nghi, N'Tốt'
FROM #GOROOM g
JOIN #MAP m ON m.room_idx = g.room_idx;

-- Tiện nghi của các phòng gỡ -> về Chưa lắp đặt
UPDATE Tien_Nghi SET Tinh_Trang_Lap_Dat = N'Chưa lắp đặt'
WHERE Ma_Tien_Nghi IN (
    SELECT m.Ma_Tien_Nghi
    FROM #GOROOM g JOIN #MAP m ON m.room_idx = g.room_idx
);

-- ===== Tổng kết =====
SELECT Hanh_Dong, COUNT(*) AS So_Phieu FROM Phieu_Lap_Dat GROUP BY Hanh_Dong;
SELECT Tinh_Trang_Lap_Dat, COUNT(*) AS So_Tien_Nghi FROM Tien_Nghi GROUP BY Tinh_Trang_Lap_Dat;

DROP TABLE IF EXISTS #TN;
DROP TABLE IF EXISTS #RM;
DROP TABLE IF EXISTS #MAP;
DROP TABLE IF EXISTS #GOROOM;
