USE [$(DB_NAME)];
GO

SET NOCOUNT ON;
GO

IF OBJECT_ID(N'tempdb..#accounting_not_null_violations') IS NOT NULL
BEGIN
    DROP TABLE #accounting_not_null_violations;
END;

CREATE TABLE #accounting_not_null_violations
(
    TABLE_NAME sysname NOT NULL,
    COLUMN_NAME sysname NOT NULL
);

DECLARE @tableName sysname;
DECLARE @columnName sysname;
DECLARE @typeName sysname;
DECLARE @sql nvarchar(max);

DECLARE accounting_not_null_cursor CURSOR LOCAL FAST_FORWARD FOR
SELECT
    t.name AS table_name,
    c.name AS column_name,
    ty.name AS type_name
FROM sys.tables AS t
INNER JOIN sys.columns AS c
    ON c.object_id = t.object_id
INNER JOIN sys.types AS ty
    ON ty.user_type_id = c.user_type_id
WHERE t.schema_id = SCHEMA_ID(N'dbo')
  AND t.name LIKE N'ACCOUNTING[_]%'
  AND c.is_nullable = 0
ORDER BY t.name, c.column_id;

OPEN accounting_not_null_cursor;
FETCH NEXT FROM accounting_not_null_cursor INTO @tableName, @columnName, @typeName;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @sql = N'
IF EXISTS
(
    SELECT 1
    FROM ' + QUOTENAME(N'dbo') + N'.' + QUOTENAME(@tableName) + N'
    WHERE ' + QUOTENAME(@columnName) + N' IS NULL';

    IF @typeName IN (N'char', N'varchar', N'nchar', N'nvarchar')
    BEGIN
        SET @sql += N'
       OR LTRIM(RTRIM(CONVERT(nvarchar(max), ' + QUOTENAME(@columnName) + N'))) = N''''';
    END;

    SET @sql += N'
)
BEGIN
    INSERT INTO #accounting_not_null_violations (TABLE_NAME, COLUMN_NAME)
    VALUES (@CheckedTableName, @CheckedColumnName);
END;';

    EXEC sys.sp_executesql
        @sql,
        N'@CheckedTableName sysname, @CheckedColumnName sysname',
        @CheckedTableName = @tableName,
        @CheckedColumnName = @columnName;

    FETCH NEXT FROM accounting_not_null_cursor INTO @tableName, @columnName, @typeName;
END;

CLOSE accounting_not_null_cursor;
DEALLOCATE accounting_not_null_cursor;

IF EXISTS (SELECT 1 FROM #accounting_not_null_violations)
BEGIN
    SELECT TABLE_NAME, COLUMN_NAME
    FROM #accounting_not_null_violations
    ORDER BY TABLE_NAME, COLUMN_NAME;

    DECLARE @message nvarchar(max);
    SELECT @message = STRING_AGG(CONVERT(nvarchar(max), TABLE_NAME + N'.' + COLUMN_NAME), N', ')
    FROM #accounting_not_null_violations;

    THROW 51200, @message, 1;
END;

SELECT N'accounting-imported-not-null' AS check_set, 0 AS violation_count;
GO
