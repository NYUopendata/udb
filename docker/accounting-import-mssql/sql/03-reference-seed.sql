USE [$(DB_NAME)];
GO

SET NOCOUNT ON;
GO

MERGE dbo.SSYS_COMBOBOX_LIST AS target
USING
(
    VALUES
        ('CB0000000001', 1, 'build_type', '公立', '公立', 10),
        ('CB0000000002', 1, 'build_type', '私立', '私立', 20),
        ('CB0000000003', 1, 'university_type', '一般大學', '一般大學', 10),
        ('CB0000000004', 1, 'university_type', '技專校院', '技專校院', 20),
        ('CB0000000005', 1, 'university_type', '宗教研修學院', '宗教研修學院', 30)
) AS source (COMBOBOX_KEY, COMBOBOX_SERIAL_KEY, DATA_TYPE, DATA_ID, DATA_NAME, SORTING_CODE)
ON target.COMBOBOX_KEY = source.COMBOBOX_KEY
WHEN MATCHED THEN
    UPDATE SET
        COMBOBOX_SERIAL_KEY = source.COMBOBOX_SERIAL_KEY,
        DATA_TYPE = source.DATA_TYPE,
        DATA_ID = source.DATA_ID,
        DATA_NAME = source.DATA_NAME,
        SORTING_CODE = source.SORTING_CODE,
        ACTIVE = 'Y',
        TRX_DATE = CONVERT(varchar(19), sysdatetime(), 120),
        TRX_USER_KEY = 'Robot',
        TRX_USER_SERIAL_KEY = 1
WHEN NOT MATCHED THEN
    INSERT
    (
        COMBOBOX_KEY,
        COMBOBOX_SERIAL_KEY,
        DATA_TYPE,
        DATA_ID,
        DATA_NAME,
        SORTING_CODE,
        ACTIVE,
        TRX_DATE,
        TRX_USER_KEY,
        TRX_USER_SERIAL_KEY
    )
    VALUES
    (
        source.COMBOBOX_KEY,
        source.COMBOBOX_SERIAL_KEY,
        source.DATA_TYPE,
        source.DATA_ID,
        source.DATA_NAME,
        source.SORTING_CODE,
        'Y',
        CONVERT(varchar(19), sysdatetime(), 120),
        'Robot',
        1
    )
WHEN NOT MATCHED BY SOURCE
    AND target.DATA_TYPE IN ('build_type', 'university_type') THEN
    UPDATE SET
        ACTIVE = 'N',
        TRX_DATE = CONVERT(varchar(19), sysdatetime(), 120),
        TRX_USER_KEY = 'Robot',
        TRX_USER_SERIAL_KEY = 1;
GO
