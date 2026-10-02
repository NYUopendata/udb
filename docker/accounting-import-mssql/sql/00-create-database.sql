SET NOCOUNT ON;

IF DB_ID(N'$(DB_NAME)') IS NULL
BEGIN
    DECLARE @createDatabaseSql nvarchar(max) = N'CREATE DATABASE ' + QUOTENAME(N'$(DB_NAME)') + N' COLLATE Chinese_Taiwan_Stroke_CI_AS;';
    EXEC sys.sp_executesql @createDatabaseSql;
END;
GO

DECLARE @setRecoverySql nvarchar(max) = N'ALTER DATABASE ' + QUOTENAME(N'$(DB_NAME)') + N' SET RECOVERY SIMPLE;';
EXEC sys.sp_executesql @setRecoverySql;
GO
