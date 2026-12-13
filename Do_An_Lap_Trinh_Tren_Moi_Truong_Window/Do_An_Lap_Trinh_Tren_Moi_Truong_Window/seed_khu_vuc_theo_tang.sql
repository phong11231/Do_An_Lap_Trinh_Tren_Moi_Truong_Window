-- ================================================================
-- Tai cau truc KHU VUC: tu "theo toa" (3) -> "toa + loai + tang" (9)
-- Vi du: Toa A, Phong Tieu Chuan, Tang 2 => A-PTC-2
-- Idempotent: chay lai nhieu lan khong hong.
-- ================================================================
SET NOCOUNT ON;

-- 1) Them 9 khu vuc moi (chi them neu chua co)
INSERT INTO Khu_Vuc (Ma_Khu_Vuc, Ten_Khu_Vuc)
SELECT v.ma, v.ten FROM (VALUES
    (N'A-PTC-1', N'Tòa A - Tiêu Chuẩn - Tầng 1'),
    (N'A-PTC-2', N'Tòa A - Tiêu Chuẩn - Tầng 2'),
    (N'A-PTC-3', N'Tòa A - Tiêu Chuẩn - Tầng 3'),
    (N'B-PCC-4', N'Tòa B - Cao Cấp - Tầng 4'),
    (N'B-PCC-5', N'Tòa B - Cao Cấp - Tầng 5'),
    (N'B-PCC-6', N'Tòa B - Cao Cấp - Tầng 6'),
    (N'C-PGD-7', N'Tòa C - Gia Đình - Tầng 7'),
    (N'C-PHS-8', N'Tòa C - Hạng Sang - Tầng 8'),
    (N'C-PTT-9', N'Tòa C - Tổng Thống - Tầng 9')
) v(ma, ten)
WHERE NOT EXISTS (SELECT 1 FROM Khu_Vuc k WHERE k.Ma_Khu_Vuc = v.ma);

-- 2) Cap nhat Phong tro sang khu vuc moi theo TANG (ky tu thu 2 cua ma phong)
UPDATE Phong SET Ma_Khu_Vuc =
    CASE LEFT(Ma_Phong, 2)
        WHEN 'P1' THEN N'A-PTC-1'
        WHEN 'P2' THEN N'A-PTC-2'
        WHEN 'P3' THEN N'A-PTC-3'
        WHEN 'P4' THEN N'B-PCC-4'
        WHEN 'P5' THEN N'B-PCC-5'
        WHEN 'P6' THEN N'B-PCC-6'
        WHEN 'P7' THEN N'C-PGD-7'
        WHEN 'P8' THEN N'C-PHS-8'
        WHEN 'P9' THEN N'C-PTT-9'
        ELSE Ma_Khu_Vuc
    END
WHERE LEFT(Ma_Phong, 2) IN ('P1','P2','P3','P4','P5','P6','P7','P8','P9');

-- 3) Xoa 3 khu vuc cu (gio khong con phong nao tro toi)
DELETE FROM Khu_Vuc WHERE Ma_Khu_Vuc IN (N'KV01', N'KV02', N'KV03');
