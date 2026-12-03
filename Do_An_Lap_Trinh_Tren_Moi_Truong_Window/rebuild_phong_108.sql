-- =====================================================================
-- TAO LAI DU LIEU PHONG: 9 tang x 12 phong = 108 phong
-- Chay: sqlcmd -S .\SQLEXPRESS -d Quan_Ly_Khach_San -E -f 65001 -i rebuild_phong_108.sql
-- An toan: KHONG xoa booking cu (dung MERGE), chi doi phong V01 cu sang P901.
-- =====================================================================
SET NOCOUNT ON;

-- 0) Dat lai ten khu vuc cho hop ly (3 toa theo tang)
UPDATE Khu_Vuc SET Ten_Khu_Vuc = N'Tòa A' WHERE Ma_Khu_Vuc = N'KV01';
UPDATE Khu_Vuc SET Ten_Khu_Vuc = N'Tòa B' WHERE Ma_Khu_Vuc = N'KV02';
UPDATE Khu_Vuc SET Ten_Khu_Vuc = N'Tòa C' WHERE Ma_Khu_Vuc = N'KV03';

-- 1) Sinh 108 phong vao bang tam bang 2 vong lap (tang 1->9, phong 1->12)
DECLARE @rooms TABLE (
    Ma_Phong      nvarchar(10),
    So_Nguoi      int,
    Don_Gia       float,
    Loai          nvarchar(50),
    Trang_Thai    nvarchar(50),
    Ma_Khu_Vuc    nvarchar(10)
);

DECLARE @tang INT = 1, @phong INT;
WHILE @tang <= 9
BEGIN
    SET @phong = 1;
    WHILE @phong <= 12
    BEGIN
        INSERT INTO @rooms VALUES (
            N'P' + CAST(@tang AS nvarchar(1)) + RIGHT('0' + CAST(@phong AS nvarchar(2)), 2),
            CASE WHEN @tang <= 3 THEN 2
                 WHEN @tang <= 6 THEN 3
                 WHEN @tang =  7 THEN 4
                 WHEN @tang =  8 THEN 4
                 ELSE 6 END,
            CASE WHEN @tang <= 3 THEN 500000
                 WHEN @tang <= 6 THEN 800000
                 WHEN @tang =  7 THEN 1200000
                 WHEN @tang =  8 THEN 2000000
                 ELSE 5000000 END,
            CASE WHEN @tang <= 3 THEN N'Phòng Tiêu Chuẩn'
                 WHEN @tang <= 6 THEN N'Phòng Cao Cấp'
                 WHEN @tang =  7 THEN N'Phòng Gia Đình'
                 WHEN @tang =  8 THEN N'Phòng Hạng Sang'
                 ELSE N'Phòng Tổng Thống' END,
            N'Trống',
            CASE WHEN @tang <= 3 THEN N'KV01'
                 WHEN @tang <= 6 THEN N'KV02'
                 ELSE N'KV03' END
        );
        SET @phong += 1;
    END
    SET @tang += 1;
END

-- 2) Dong bo vao bang Phong that (them phong moi + cap nhat phong da co, CHUA xoa)
MERGE Phong AS t
USING @rooms AS s ON t.Ma_Phong = s.Ma_Phong
WHEN MATCHED THEN
    UPDATE SET t.So_Nguoi_Toi_Da   = s.So_Nguoi,
               t.Don_Gia_Theo_Ngay = s.Don_Gia,
               t.Loai_Phong        = s.Loai,
               t.Ma_Khu_Vuc        = s.Ma_Khu_Vuc
WHEN NOT MATCHED BY TARGET THEN
    INSERT (Ma_Phong, So_Nguoi_Toi_Da, Don_Gia_Theo_Ngay, Loai_Phong, Trang_Thai, Ma_Khu_Vuc)
    VALUES (s.Ma_Phong, s.So_Nguoi, s.Don_Gia, s.Loai, s.Trang_Thai, s.Ma_Khu_Vuc);

-- 3) Gio P901 da ton tai -> doi booking cu tro toi V01/V02 sang P901
UPDATE Chi_Tiet_Dat_Phong SET Ma_Phong = N'P901' WHERE Ma_Phong IN (N'V01', N'V02');
UPDATE Phieu_Lap_Dat       SET Ma_Phong = N'P901' WHERE Ma_Phong IN (N'V01', N'V02');

-- 3b) Xoa phong cu khong con trong so 108 phong (V01, V02) - gio da khong con booking tro toi
DELETE FROM Phong WHERE Ma_Phong IN (N'V01', N'V02');

-- 4) Phong nao co trong booking thi danh dau "Da dat" cho that
UPDATE Phong SET Trang_Thai = N'Trống';
UPDATE Phong SET Trang_Thai = N'Đã đặt'
WHERE Ma_Phong IN (SELECT DISTINCT Ma_Phong FROM Chi_Tiet_Dat_Phong);

-- 5) Bao cao
SELECT Loai_Phong, COUNT(*) AS So_Luong, MIN(Don_Gia_Theo_Ngay) AS Gia
FROM Phong GROUP BY Loai_Phong ORDER BY Gia;
SELECT COUNT(*) AS Tong_So_Phong FROM Phong;
PRINT N'=== DONE: 108 phong ===';
