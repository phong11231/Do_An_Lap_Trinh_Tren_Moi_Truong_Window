-- ================================================================
-- DOI MA PHONG sang format [Toa][Tang][Phong]  vd A102 = Toa A, tang 1, phong 02
--  + MO RONG thanh 3 toa x 9 tang x 12 phong = 324 phong, 27 khu vuc
-- GIU nguyen booking cu (Chi_Tiet_Dat_Phong, Phieu_Lap_Dat) -> doi ma dong bo.
-- Idempotent: chay lai khong hong.
-- Mapping toa theo tang:  tang 1-3 -> A ,  4-6 -> B ,  7-9 -> C
-- Loai/gia/nguoi theo tang: 1-3 Tieu Chuan/2/500k | 4-6 Cao Cap/3/800k
--                           7 Gia Dinh/4/1.2tr | 8 Hang Sang/4/2tr | 9 Tong Thong/6/5tr
-- ================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;        -- co loi la rollback het
BEGIN TRAN;

-- ========== PHAN 1: DOI MA CU P[tang][phong] -> [Toa][tang][phong] ==========
-- Tat kiem tra khoa ngoai tam thoi de doi ma dong bo
ALTER TABLE Chi_Tiet_Dat_Phong NOCHECK CONSTRAINT FK_Chi_Tiet_Dat_Phong_Phong;
ALTER TABLE Phieu_Lap_Dat       NOCHECK CONSTRAINT FK_Phieu_Lap_Dat_Phong;

-- Phong (bang cha)
UPDATE Phong SET Ma_Phong =
    CASE WHEN SUBSTRING(Ma_Phong,2,1) IN ('1','2','3') THEN 'A'
         WHEN SUBSTRING(Ma_Phong,2,1) IN ('4','5','6') THEN 'B'
         ELSE 'C' END
    + SUBSTRING(Ma_Phong, 2, LEN(Ma_Phong) - 1)
WHERE Ma_Phong LIKE 'P[1-9]%';

-- Chi_Tiet_Dat_Phong (booking thue phong)
UPDATE Chi_Tiet_Dat_Phong SET Ma_Phong =
    CASE WHEN SUBSTRING(Ma_Phong,2,1) IN ('1','2','3') THEN 'A'
         WHEN SUBSTRING(Ma_Phong,2,1) IN ('4','5','6') THEN 'B'
         ELSE 'C' END
    + SUBSTRING(Ma_Phong, 2, LEN(Ma_Phong) - 1)
WHERE Ma_Phong LIKE 'P[1-9]%';

-- Phieu_Lap_Dat (lap dat tien nghi vao phong)
UPDATE Phieu_Lap_Dat SET Ma_Phong =
    CASE WHEN SUBSTRING(Ma_Phong,2,1) IN ('1','2','3') THEN 'A'
         WHEN SUBSTRING(Ma_Phong,2,1) IN ('4','5','6') THEN 'B'
         ELSE 'C' END
    + SUBSTRING(Ma_Phong, 2, LEN(Ma_Phong) - 1)
WHERE Ma_Phong LIKE 'P[1-9]%';

-- Bat lai khoa ngoai + kiem tra tinh toan ven (loi la rollback)
ALTER TABLE Chi_Tiet_Dat_Phong WITH CHECK CHECK CONSTRAINT FK_Chi_Tiet_Dat_Phong_Phong;
ALTER TABLE Phieu_Lap_Dat       WITH CHECK CHECK CONSTRAINT FK_Phieu_Lap_Dat_Phong;

-- ========== PHAN 2: DUNG BANG 27 KHU VUC (3 toa x 9 tang) ==========
IF OBJECT_ID('tempdb..#Zone') IS NOT NULL DROP TABLE #Zone;
SELECT toa, tang, loai, gia, nguoi, abbr,
       toa + '-' + abbr + '-' + CAST(tang AS varchar(2)) AS ma_kv
INTO #Zone
FROM (
    SELECT t.toa, g.tang,
        CASE WHEN g.tang<=3 THEN N'Phòng Tiêu Chuẩn'
             WHEN g.tang<=6 THEN N'Phòng Cao Cấp'
             WHEN g.tang=7  THEN N'Phòng Gia Đình'
             WHEN g.tang=8  THEN N'Phòng Hạng Sang'
             ELSE N'Phòng Tổng Thống' END AS loai,
        CASE WHEN g.tang<=3 THEN 500000
             WHEN g.tang<=6 THEN 800000
             WHEN g.tang=7  THEN 1200000
             WHEN g.tang=8  THEN 2000000
             ELSE 5000000 END AS gia,
        CASE WHEN g.tang<=3 THEN 2
             WHEN g.tang<=6 THEN 3
             WHEN g.tang<=8 THEN 4
             ELSE 6 END AS nguoi,
        CASE WHEN g.tang<=3 THEN 'PTC'
             WHEN g.tang<=6 THEN 'PCC'
             WHEN g.tang=7  THEN 'PGD'
             WHEN g.tang=8  THEN 'PHS'
             ELSE 'PTT' END AS abbr
    FROM (VALUES ('A'),('B'),('C')) t(toa)
    CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9)) g(tang)
) q;

-- Them khu vuc moi (chi them neu chua co)
INSERT INTO Khu_Vuc (Ma_Khu_Vuc, Ten_Khu_Vuc)
SELECT z.ma_kv,
       N'Tòa ' + z.toa + N' - ' + REPLACE(z.loai, N'Phòng ', N'') + N' - Tầng ' + CAST(z.tang AS varchar(2))
FROM #Zone z
WHERE NOT EXISTS (SELECT 1 FROM Khu_Vuc k WHERE k.Ma_Khu_Vuc = z.ma_kv);

-- ========== PHAN 3: SINH DU 12 PHONG moi cho moi (toa,tang) ==========
INSERT INTO Phong (Ma_Phong, So_Nguoi_Toi_Da, Don_Gia_Theo_Ngay, Loai_Phong, Trang_Thai, Ma_Khu_Vuc)
SELECT z.toa + CAST(z.tang AS varchar(2)) + RIGHT('0' + CAST(p.so AS varchar(2)), 2),
       z.nguoi, z.gia, z.loai, N'Trống', z.ma_kv
FROM #Zone z
CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12)) p(so)
WHERE NOT EXISTS (
    SELECT 1 FROM Phong ph
    WHERE ph.Ma_Phong = z.toa + CAST(z.tang AS varchar(2)) + RIGHT('0' + CAST(p.so AS varchar(2)), 2)
);

DROP TABLE #Zone;
COMMIT;
