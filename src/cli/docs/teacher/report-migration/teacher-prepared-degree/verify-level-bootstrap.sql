-- 教1-5 正式參照快照的 LEVEL 初始化關卡；在交易內執行。
IF (SELECT COUNT_BIG(*) FROM dbo.SSYS_COMBOBOX_LIST
    WHERE DATA_TYPE = 'LEVEL' AND DATA_ID = 'B1'
      AND DATA_NAME = N'副學士' AND ACTIVE = 'Y') <> 1
    THROW 51006, 'LEVEL B1 seed mismatch', 1;

IF (SELECT COUNT_BIG(*) FROM dbo.SSYS_COMBOBOX_LIST
    WHERE DATA_TYPE = 'LEVEL') <> 9
    THROW 51007, 'LEVEL seed row count mismatch', 1;

IF EXISTS (SELECT 1 FROM dbo.SSYS_COMBOBOX_LIST
           WHERE DATA_TYPE = 'LEVEL' AND DATA_NAME = N'專科')
    THROW 51008, 'Unreviewed LEVEL specialty label', 1;
