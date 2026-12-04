-- =====================================================================
-- THEM NHIEU DU LIEU: 30 khach moi (KH11..KH40) + 40 phieu dat (PDP09..PDP48)
-- Moi phieu dat 1 phong dang TRONG, tien coc = 50% don gia, danh dau "Da dat".
-- Chay: sqlcmd -S .\SQLEXPRESS -d Quan_Ly_Khach_San -E -f 65001 -i them_du_lieu_phieu_dat.sql
-- An toan chay lai: xoa truoc cac ma trong pham vi se them.
-- =====================================================================
SET NOCOUNT ON;

-- 0) Don dep neu da chay script nay truoc do (chi dung cac ma nam trong pham vi)
DELETE FROM Chi_Tiet_Dat_Phong
WHERE Ma_Phieu_Dat_Phong IN (SELECT Ma_Phieu_Dat_Phong FROM Phieu_Dat_Phong
                             WHERE Ma_Phieu_Dat_Phong LIKE 'PDP%'
                               AND TRY_CAST(SUBSTRING(Ma_Phieu_Dat_Phong,4,10) AS INT) BETWEEN 9 AND 48);
DELETE FROM Phieu_Dat_Phong
WHERE Ma_Phieu_Dat_Phong LIKE 'PDP%'
  AND TRY_CAST(SUBSTRING(Ma_Phieu_Dat_Phong,4,10) AS INT) BETWEEN 9 AND 48;
DELETE FROM Khach_Hang
WHERE Ma_Khach_Hang LIKE 'KH%'
  AND TRY_CAST(SUBSTRING(Ma_Khach_Hang,3,10) AS INT) BETWEEN 11 AND 40;

-- 1) Pool ho va ten de ghep ten khach ngau nhien
DECLARE @ho TABLE (id INT, v NVARCHAR(20));
INSERT INTO @ho VALUES
 (0,N'Nguyễn'),(1,N'Trần'),(2,N'Lê'),(3,N'Phạm'),(4,N'Hoàng'),
 (5,N'Huỳnh'),(6,N'Phan'),(7,N'Vũ'),(8,N'Võ'),(9,N'Đặng');
DECLARE @dem TABLE (id INT, v NVARCHAR(20));
INSERT INTO @dem VALUES
 (0,N'Văn'),(1,N'Thị'),(2,N'Hoàng'),(3,N'Minh'),(4,N'Thanh'),
 (5,N'Quốc'),(6,N'Gia'),(7,N'Ngọc'),(8,N'Đức'),(9,N'Thu');
DECLARE @ten TABLE (id INT, v NVARCHAR(20));
INSERT INTO @ten VALUES
 (0,N'An'),(1,N'Bình'),(2,N'Cường'),(3,N'Dung'),(4,N'Hà'),
 (5,N'Khoa'),(6,N'Lan'),(7,N'Nam'),(8,N'Phúc'),(9,N'Yến');

-- 2) Tao 30 khach moi KH11..KH40
DECLARE @k INT = 11;
WHILE @k <= 40
BEGIN
    DECLARE @ma_kh NVARCHAR(10) = 'KH' + RIGHT('0' + CAST(@k AS VARCHAR(3)), 2);
    DECLARE @ten_kh NVARCHAR(60) =
        (SELECT v FROM @ho  WHERE id = @k % 10) + N' ' +
        (SELECT v FROM @dem WHERE id = (@k * 3) % 10) + N' ' +
        (SELECT v FROM @ten WHERE id = (@k * 7) % 10);
    INSERT INTO Khach_Hang (Ma_Khach_Hang, Ten_Khach_Hang, CCCD, Quoc_Tich, So_Dien_Thoai_Khach_Hang, Gioi_Tinh_Khach_Hang)
    VALUES (
        @ma_kh,
        @ten_kh,
        '07920104' + RIGHT('0000' + CAST(@k AS VARCHAR(5)), 4),
        N'Việt Nam',
        '09012345' + RIGHT('00' + CAST(@k AS VARCHAR(3)), 2),
        CASE WHEN @k % 2 = 0 THEN N'Nam' ELSE N'Nữ' END
    );
    SET @k += 1;
END

-- 3) Danh so cac phong dang TRONG de boc lan luot
DECLARE @free TABLE (rn INT, Ma_Phong NVARCHAR(10), Gia FLOAT);
INSERT INTO @free (rn, Ma_Phong, Gia)
SELECT ROW_NUMBER() OVER (ORDER BY Ma_Phong), Ma_Phong, Don_Gia_Theo_Ngay
FROM Phong WHERE Trang_Thai = N'Trống';

-- 4) Tao 40 phieu dat PDP09..PDP48, moi phieu 1 phong trong
DECLARE @i INT = 1;        -- bo dem phieu (1..40)
DECLARE @so_phieu INT;     -- so thu tu ma phieu (9..48)
WHILE @i <= 40
BEGIN
    SET @so_phieu = @i + 8;  -- bat dau tu 9
    DECLARE @ma_pdp NVARCHAR(10) = 'PDP' + RIGHT('0' + CAST(@so_phieu AS VARCHAR(3)), 2);
    DECLARE @ma_kh2 NVARCHAR(10) = 'KH' + RIGHT('0' + CAST(((@i - 1) % 40) + 1 AS VARCHAR(3)), 2);
    DECLARE @ma_nv  NVARCHAR(10) = 'NV0' + CAST(((@i - 1) % 4) + 1 AS VARCHAR(1));
    DECLARE @phong  NVARCHAR(10) = (SELECT Ma_Phong FROM @free WHERE rn = @i);
    DECLARE @gia    FLOAT        = (SELECT Gia      FROM @free WHERE rn = @i);
    DECLARE @nhan   DATE         = DATEADD(DAY, (@i * 2) % 90, '2026-10-15');
    DECLARE @tra    DATE         = DATEADD(DAY, 1 + (@i % 5), @nhan);
    DECLARE @lap    NVARCHAR(10) = CONVERT(NVARCHAR(10), DATEADD(DAY, -2, @nhan), 23);

    INSERT INTO Phieu_Dat_Phong (Ma_Phieu_Dat_Phong, Ngay_Lap_Phieu_Dat_Phong, Ngay_Nhan_Phong, Ngay_Tra_Du_Kien, Tien_Coc, Ma_Nhan_Vien, Ma_Khach_Hang)
    VALUES (@ma_pdp, @lap, @nhan, @tra, @gia * 0.5, @ma_nv, @ma_kh2);

    INSERT INTO Chi_Tiet_Dat_Phong (Ma_Phieu_Dat_Phong, Ma_Phong, Gia_Phong)
    VALUES (@ma_pdp, @phong, @gia);

    UPDATE Phong SET Trang_Thai = N'Đã đặt' WHERE Ma_Phong = @phong;

    SET @i += 1;
END

-- 5) Bao cao
SELECT 'Tong khach'  AS Muc, COUNT(*) AS SL FROM Khach_Hang
UNION ALL SELECT 'Tong phieu dat', COUNT(*) FROM Phieu_Dat_Phong
UNION ALL SELECT 'Tong chi tiet',  COUNT(*) FROM Chi_Tiet_Dat_Phong
UNION ALL SELECT 'Phong da dat',   COUNT(*) FROM Phong WHERE Trang_Thai = N'Đã đặt'
UNION ALL SELECT 'Phong trong',    COUNT(*) FROM Phong WHERE Trang_Thai = N'Trống';
PRINT N'=== DONE ===';
