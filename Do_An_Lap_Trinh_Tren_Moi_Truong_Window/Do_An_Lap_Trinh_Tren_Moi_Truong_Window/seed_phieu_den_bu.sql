-- Seed du lieu phieu den bu (PDB02 - PDB06) + chi tiet
-- Khoa ngoai co that: NV01-04, PDP02/03/04/09/10, TN01-08
-- Cot ngay trong DB ten la [Ngay_Lap_ Phieu] (co dau cach)
SET NOCOUNT ON;

-- ===== PDB02: NV01 - PDP02 - Tivi + May lanh = 4.500.000 =====
IF NOT EXISTS (SELECT 1 FROM Phieu_Den_Bu WHERE Ma_Phieu_Den_Bu = 'PDB02')
BEGIN
    INSERT INTO Phieu_Den_Bu (Ma_Phieu_Den_Bu, [Ngay_Lap_ Phieu], Tong_Tien_Den_Bu, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong)
    VALUES ('PDB02', '2026-11-05', 4500000, 'NV01', 'PDP02');
    INSERT INTO Chi_Tiet_Phieu_Den_Bu (Ma_Phieu_Den_Bu, Ma_Tien_Nghi, Don_Gia_Den_Bu) VALUES
        ('PDB02', 'TN01', 1500000),
        ('PDB02', 'TN06', 3000000);
END

-- ===== PDB03: NV02 - PDP03 - Tu lanh = 2.000.000 =====
IF NOT EXISTS (SELECT 1 FROM Phieu_Den_Bu WHERE Ma_Phieu_Den_Bu = 'PDB03')
BEGIN
    INSERT INTO Phieu_Den_Bu (Ma_Phieu_Den_Bu, [Ngay_Lap_ Phieu], Tong_Tien_Den_Bu, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong)
    VALUES ('PDB03', '2026-11-12', 2000000, 'NV02', 'PDP03');
    INSERT INTO Chi_Tiet_Phieu_Den_Bu (Ma_Phieu_Den_Bu, Ma_Tien_Nghi, Don_Gia_Den_Bu) VALUES
        ('PDB03', 'TN07', 2000000);
END

-- ===== PDB04: NV01 - PDP04 - Tu lanh + May nuoc nong + Minibar = 4.200.000 =====
IF NOT EXISTS (SELECT 1 FROM Phieu_Den_Bu WHERE Ma_Phieu_Den_Bu = 'PDB04')
BEGIN
    INSERT INTO Phieu_Den_Bu (Ma_Phieu_Den_Bu, [Ngay_Lap_ Phieu], Tong_Tien_Den_Bu, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong)
    VALUES ('PDB04', '2026-11-20', 4200000, 'NV01', 'PDP04');
    INSERT INTO Chi_Tiet_Phieu_Den_Bu (Ma_Phieu_Den_Bu, Ma_Tien_Nghi, Don_Gia_Den_Bu) VALUES
        ('PDB04', 'TN03', 2000000),
        ('PDB04', 'TN04', 1000000),
        ('PDB04', 'TN05', 1200000);
END

-- ===== PDB05: NV03 - PDP09 - May lanh + May nuoc nong = 4.000.000 =====
IF NOT EXISTS (SELECT 1 FROM Phieu_Den_Bu WHERE Ma_Phieu_Den_Bu = 'PDB05')
BEGIN
    INSERT INTO Phieu_Den_Bu (Ma_Phieu_Den_Bu, [Ngay_Lap_ Phieu], Tong_Tien_Den_Bu, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong)
    VALUES ('PDB05', '2026-12-01', 4000000, 'NV03', 'PDP09');
    INSERT INTO Chi_Tiet_Phieu_Den_Bu (Ma_Phieu_Den_Bu, Ma_Tien_Nghi, Don_Gia_Den_Bu) VALUES
        ('PDB05', 'TN02', 3000000),
        ('PDB05', 'TN08', 1000000);
END

-- ===== PDB06: NV04 - PDP10 - Tivi = 1.500.000 =====
IF NOT EXISTS (SELECT 1 FROM Phieu_Den_Bu WHERE Ma_Phieu_Den_Bu = 'PDB06')
BEGIN
    INSERT INTO Phieu_Den_Bu (Ma_Phieu_Den_Bu, [Ngay_Lap_ Phieu], Tong_Tien_Den_Bu, Ma_Nhan_Vien, Ma_Phieu_Dat_Phong)
    VALUES ('PDB06', '2026-12-08', 1500000, 'NV04', 'PDP10');
    INSERT INTO Chi_Tiet_Phieu_Den_Bu (Ma_Phieu_Den_Bu, Ma_Tien_Nghi, Don_Gia_Den_Bu) VALUES
        ('PDB06', 'TN01', 1500000);
END
