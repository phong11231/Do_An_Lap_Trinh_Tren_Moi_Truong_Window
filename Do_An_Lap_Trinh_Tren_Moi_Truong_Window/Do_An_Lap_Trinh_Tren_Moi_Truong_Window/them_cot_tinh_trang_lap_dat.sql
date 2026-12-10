/* Thêm cột Tinh_Trang_Lap_Dat vào bảng Tien_Nghi + đổ data mặc định.
   Chạy:  sqlcmd -S ".\SQLEXPRESS" -d "Quan_Ly_Khach_San" -E -b -f 65001 -i file.sql  */
USE Quan_Ly_Khach_San;
GO

-- thêm cột nếu chưa có (chạy lại được)
IF COL_LENGTH('Tien_Nghi','Tinh_Trang_Lap_Dat') IS NULL
    ALTER TABLE Tien_Nghi ADD Tinh_Trang_Lap_Dat NVARCHAR(50) NULL;
GO

-- đổ giá trị mặc định cho các dòng đang trống
UPDATE Tien_Nghi SET Tinh_Trang_Lap_Dat = N'Đã lắp đặt' WHERE Tinh_Trang_Lap_Dat IS NULL;
GO

SELECT Ma_Tien_Nghi + ' | ' + Ten_Tien_Nghi + ' | ' + ISNULL(Tinh_Trang_Lap_Dat,'(null)') FROM Tien_Nghi;
