-- Seed hoa don HD03 - HD10 (de test Quan Ly Hoa Don)
-- Phieu dat phong deu CHUA co HD, khoa ngoai NV co that
-- PDP09, PDP10 co phieu den bu -> cot "tien den bu" se hien so
SET NOCOUNT ON;

IF NOT EXISTS (SELECT 1 FROM Hoa_Don WHERE Ma_Hoa_Don = 'HD03')
    INSERT INTO Hoa_Don (Ma_Hoa_Don, Ngay_Lap_Hoa_Don, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong, Tong_Tien)
    VALUES ('HD03', '2026-11-28', 'NV02', 'PDP03', 2400000);

IF NOT EXISTS (SELECT 1 FROM Hoa_Don WHERE Ma_Hoa_Don = 'HD04')
    INSERT INTO Hoa_Don (Ma_Hoa_Don, Ngay_Lap_Hoa_Don, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong, Tong_Tien)
    VALUES ('HD04', '2026-12-05', 'NV03', 'PDP04', 3600000);

IF NOT EXISTS (SELECT 1 FROM Hoa_Don WHERE Ma_Hoa_Don = 'HD05')
    INSERT INTO Hoa_Don (Ma_Hoa_Don, Ngay_Lap_Hoa_Don, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong, Tong_Tien)
    VALUES ('HD05', '2026-10-19', 'NV01', 'PDP09', 5000000);

IF NOT EXISTS (SELECT 1 FROM Hoa_Don WHERE Ma_Hoa_Don = 'HD06')
    INSERT INTO Hoa_Don (Ma_Hoa_Don, Ngay_Lap_Hoa_Don, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong, Tong_Tien)
    VALUES ('HD06', '2026-10-22', 'NV02', 'PDP10', 2800000);

IF NOT EXISTS (SELECT 1 FROM Hoa_Don WHERE Ma_Hoa_Don = 'HD07')
    INSERT INTO Hoa_Don (Ma_Hoa_Don, Ngay_Lap_Hoa_Don, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong, Tong_Tien)
    VALUES ('HD07', '2026-10-25', 'NV03', 'PDP11', 1800000);

IF NOT EXISTS (SELECT 1 FROM Hoa_Don WHERE Ma_Hoa_Don = 'HD08')
    INSERT INTO Hoa_Don (Ma_Hoa_Don, Ngay_Lap_Hoa_Don, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong, Tong_Tien)
    VALUES ('HD08', '2026-10-28', 'NV04', 'PDP12', 2200000);

IF NOT EXISTS (SELECT 1 FROM Hoa_Don WHERE Ma_Hoa_Don = 'HD09')
    INSERT INTO Hoa_Don (Ma_Hoa_Don, Ngay_Lap_Hoa_Don, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong, Tong_Tien)
    VALUES ('HD09', '2026-10-26', 'NV01', 'PDP13', 900000);

IF NOT EXISTS (SELECT 1 FROM Hoa_Don WHERE Ma_Hoa_Don = 'HD10')
    INSERT INTO Hoa_Don (Ma_Hoa_Don, Ngay_Lap_Hoa_Don, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong, Tong_Tien)
    VALUES ('HD10', '2026-11-08', 'NV02', 'PDP19', 1600000);
