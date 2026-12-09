USE Quan_Ly_Khach_San;
SET NOCOUNT ON;

-- Doi ten cac cot bi dinh "(PK)", "(FK)", "(PK, FK)" va dau "[" ve ten sach.
-- sp_rename giu nguyen du lieu + rang buoc khoa ngoai.
DECLARE @sql NVARCHAR(MAX) = N'';

SELECT @sql = @sql +
  N'EXEC sp_rename N''' + REPLACE(QUOTENAME(t.name) + N'.' + QUOTENAME(c.name), '''', '''''') + N''', N'''
  + REPLACE(LTRIM(REPLACE(LEFT(c.name, CHARINDEX(N' (', c.name) - 1), N'[', N'')), '''', '''''')
  + N''', ''COLUMN'';' + NCHAR(13) + NCHAR(10)
FROM sys.tables t
JOIN sys.columns c ON c.object_id = t.object_id
WHERE c.name LIKE N'% (%';

PRINT @sql;
EXEC sys.sp_executesql @sql;
PRINT '>> DA DOI TEN COT XONG';
