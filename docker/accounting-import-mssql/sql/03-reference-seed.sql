USE [$(DB_NAME)];
GO

SET NOCOUNT ON;
GO

MERGE dbo.SSYS_COMBOBOX_LIST AS target
USING
(
    VALUES
        (N'build_type', N'公立', N'公立', 10),
        (N'build_type', N'私立', N'私立', 20),
        (N'university_type', N'一般大學', N'一般大學', 10),
        (N'university_type', N'技專校院', N'技專校院', 20),
        (N'university_type', N'宗教研修學院', N'宗教研修學院', 30)
) AS source (DATA_TYPE, DATA_ID, DATA_NAME, SORT_ORDER)
ON target.DATA_TYPE = source.DATA_TYPE
AND target.DATA_ID = source.DATA_ID
WHEN MATCHED THEN
    UPDATE SET
        DATA_NAME = source.DATA_NAME,
        SORT_ORDER = source.SORT_ORDER,
        ACTIVE = 'Y',
        TRX_DATE = sysdatetime(),
        TRX_USER_KEY = N'Robot',
        TRX_USER_SERIAL_KEY = 1
WHEN NOT MATCHED THEN
    INSERT (DATA_TYPE, DATA_ID, DATA_NAME, ACTIVE, SORT_ORDER, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY)
    VALUES (source.DATA_TYPE, source.DATA_ID, source.DATA_NAME, 'Y', source.SORT_ORDER, sysdatetime(), N'Robot', 1)
WHEN NOT MATCHED BY SOURCE
    AND target.DATA_TYPE IN (N'build_type', N'university_type') THEN
    UPDATE SET
        ACTIVE = 'N',
        TRX_DATE = sysdatetime(),
        TRX_USER_KEY = N'Robot',
        TRX_USER_SERIAL_KEY = 1;
GO
