/* Thêm NHIỀU đơn vị tiện nghi (TN51..TN200) cho đầy kho test/demo.
   Dùng IF NOT EXISTS -> KHÔNG đụng mấy cái đã có (kể cả cái đã lắp, có FK).
   Chạy lại nhiều lần vô tư. Tất cả cái mới = "Chưa lắp đặt".
   Chạy: sqlcmd -S ".\SQLEXPRESS" -d "Quan_Ly_Khach_San" -E -b -f 65001 -i file.sql */
USE Quan_Ly_Khach_San;
GO

DECLARE @i INT = 51;
WHILE @i <= 200
BEGIN
    DECLARE @ma varchar(10) =
        'TN' + CASE WHEN @i < 100 THEN RIGHT('0' + CAST(@i AS varchar(3)), 2)
                    ELSE CAST(@i AS varchar(3)) END;

    IF NOT EXISTS (SELECT 1 FROM Tien_Nghi WHERE Ma_Tien_Nghi = @ma)
        INSERT INTO Tien_Nghi (Ma_Tien_Nghi, Ten_Tien_Nghi, Tinh_Trang_Lap_Dat)
        VALUES (
            @ma,
            CASE (@i % 5)
                WHEN 0 THEN N'Tivi'
                WHEN 1 THEN N'Máy lạnh'
                WHEN 2 THEN N'Tủ lạnh'
                WHEN 3 THEN N'Máy nước nóng'
                ELSE N'Minibar'
            END,
            N'Chưa lắp đặt'
        );
    SET @i += 1;
END
GO

PRINT 'Xong!';
SELECT CAST(COUNT(*) AS varchar) + ' don vi tong cong' FROM Tien_Nghi;
SELECT Ten_Tien_Nghi, Tinh_Trang_Lap_Dat, CAST(COUNT(*) AS varchar) AS So_Luong
FROM Tien_Nghi
GROUP BY Ten_Tien_Nghi, Tinh_Trang_Lap_Dat
ORDER BY Ten_Tien_Nghi, Tinh_Trang_Lap_Dat;
