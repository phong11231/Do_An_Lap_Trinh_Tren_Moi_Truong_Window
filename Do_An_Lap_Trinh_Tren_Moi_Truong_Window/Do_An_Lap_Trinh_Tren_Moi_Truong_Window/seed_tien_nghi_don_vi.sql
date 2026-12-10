/* Seed NHIỀU đơn vị tiện nghi (Model B - mỗi cái 1 mã) vào Tien_Nghi.
   TN01-05 giữ nguyên (đang được phiếu cũ tham chiếu). Thêm TN06..TN50.
   Đa số "Chưa lắp đặt" (trong kho) để form Tạo Lắp Đặt có cái mà chọn.
   Chạy: sqlcmd -S ".\SQLEXPRESS" -d "Quan_Ly_Khach_San" -E -b -f 65001 -i file.sql */
USE Quan_Ly_Khach_San;
GO

-- dọn các đơn vị thêm (TN06+), giữ TN01-05
DELETE FROM Tien_Nghi
WHERE Ma_Tien_Nghi LIKE 'TN%'
  AND Ma_Tien_Nghi NOT IN ('TN01','TN02','TN03','TN04','TN05');
GO

-- sinh TN06..TN50: tên xoay vòng 5 loại, ~1/4 đã lắp còn lại chưa lắp
DECLARE @i INT = 6;
WHILE @i <= 50
BEGIN
    INSERT INTO Tien_Nghi (Ma_Tien_Nghi, Ten_Tien_Nghi, Tinh_Trang_Lap_Dat)
    VALUES (
        'TN' + RIGHT('0' + CAST(@i AS varchar(2)), 2),
        CASE (@i % 5)
            WHEN 0 THEN N'Tivi'
            WHEN 1 THEN N'Máy lạnh'
            WHEN 2 THEN N'Tủ lạnh'
            WHEN 3 THEN N'Máy nước nóng'
            ELSE N'Minibar'
        END,
        CASE WHEN @i % 4 = 0 THEN N'Đã lắp đặt' ELSE N'Chưa lắp đặt' END
    );
    SET @i += 1;
END
GO

PRINT 'Xong! Tien_Nghi hien co:';
SELECT CAST(COUNT(*) AS varchar) + ' don vi tong cong' FROM Tien_Nghi;
SELECT '[' + Tinh_Trang_Lap_Dat + ']  x' + CAST(COUNT(*) AS varchar)
FROM Tien_Nghi GROUP BY Tinh_Trang_Lap_Dat;
