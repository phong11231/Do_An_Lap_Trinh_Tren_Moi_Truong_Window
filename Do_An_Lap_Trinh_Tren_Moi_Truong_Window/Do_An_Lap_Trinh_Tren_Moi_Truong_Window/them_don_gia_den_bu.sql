/* 1) Thêm cột Don_Gia_Den_Bu vào Tien_Nghi (giá đền nếu hư - định sẵn)
   2) Xóa cột So_Luong_Den_Bu ở Chi_Tiet_Phieu_Den_Bu (per-unit luôn = 1)
   3) Seed giá theo loại tiện nghi
   Chạy: sqlcmd -S ".\SQLEXPRESS" -d "Quan_Ly_Khach_San" -E -b -f 65001 -i file.sql */
USE Quan_Ly_Khach_San;
GO

-- 1) THÊM cột đơn giá đền bù vào Tien_Nghi (nếu chưa có)
IF COL_LENGTH('Tien_Nghi', 'Don_Gia_Den_Bu') IS NULL
    ALTER TABLE Tien_Nghi ADD Don_Gia_Den_Bu FLOAT NULL;
GO

-- 2) XÓA cột So_Luong_Den_Bu ở Chi_Tiet_Phieu_Den_Bu (nếu còn)
--    Xóa default constraint trước (nếu có) rồi mới drop column
IF COL_LENGTH('Chi_Tiet_Phieu_Den_Bu', 'So_Luong_Den_Bu') IS NOT NULL
BEGIN
    DECLARE @c NVARCHAR(200);
    SELECT @c = dc.name
    FROM sys.default_constraints dc
    JOIN sys.columns col ON col.default_object_id = dc.object_id
    WHERE dc.parent_object_id = OBJECT_ID('Chi_Tiet_Phieu_Den_Bu')
      AND col.name = 'So_Luong_Den_Bu';
    IF @c IS NOT NULL
        EXEC('ALTER TABLE Chi_Tiet_Phieu_Den_Bu DROP CONSTRAINT ' + @c);

    ALTER TABLE Chi_Tiet_Phieu_Den_Bu DROP COLUMN So_Luong_Den_Bu;
END
GO

-- 3) SEED giá đền bù theo loại (giá mẫu - sửa sau nếu cần)
UPDATE Tien_Nghi SET Don_Gia_Den_Bu = 2000000 WHERE Ten_Tien_Nghi = N'Tủ lạnh';
UPDATE Tien_Nghi SET Don_Gia_Den_Bu = 3000000 WHERE Ten_Tien_Nghi = N'Máy lạnh';
UPDATE Tien_Nghi SET Don_Gia_Den_Bu = 1500000 WHERE Ten_Tien_Nghi = N'Tivi';
UPDATE Tien_Nghi SET Don_Gia_Den_Bu = 1000000 WHERE Ten_Tien_Nghi = N'Máy nước nóng';
UPDATE Tien_Nghi SET Don_Gia_Den_Bu = 1200000 WHERE Ten_Tien_Nghi = N'Minibar';
-- loại nào chưa set thì cho giá mặc định 500k để không bị NULL
UPDATE Tien_Nghi SET Don_Gia_Den_Bu = 500000 WHERE Don_Gia_Den_Bu IS NULL;
GO

PRINT 'Xong!';
SELECT Ten_Tien_Nghi, Don_Gia_Den_Bu, CAST(COUNT(*) AS varchar) AS So_Don_Vi
FROM Tien_Nghi
GROUP BY Ten_Tien_Nghi, Don_Gia_Den_Bu
ORDER BY Ten_Tien_Nghi;
