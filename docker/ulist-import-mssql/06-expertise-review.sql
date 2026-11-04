-- AI expertise review storage v1. Expand only; no historical DML or destructive rollback.
-- Execute on the explicitly selected database, using a dedicated connection. CLI run never invokes this file.
IF @@TRANCOUNT <> 0 THROW 51080, 'AiSchemaRequiresNoAmbientTransaction', 1;
IF CONVERT(int,SERVERPROPERTY('ProductMajorVersion')) < 13 OR (SELECT compatibility_level FROM sys.databases WHERE name=DB_NAME()) < 130 THROW 51081, 'AiSchemaRequiresSql2016Compatibility130', 1;
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @lock int; EXEC @lock=sys.sp_getapplock @Resource=N'UlistExpertiseReviewSchemaV1', @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000;
    IF @lock < 0 THROW 51082, 'AiSchemaInstallationLockUnavailable', 1;
    IF OBJECT_ID(N'dbo.QC_TEACHER_EXPERTISE',N'U') IS NULL THROW 51083, 'AiSchemaMissingLegacyTable:QC_TEACHER_EXPERTISE', 1;
    IF OBJECT_ID(N'dbo.QC_TEACHER_EXPERTISE_LOG',N'U') IS NULL THROW 51083, 'AiSchemaMissingLegacyTable:QC_TEACHER_EXPERTISE_LOG', 1;
    IF OBJECT_ID(N'dbo.QCT_EXPERTISE_ERROR',N'U') IS NULL THROW 51083, 'AiSchemaMissingLegacyTable:QCT_EXPERTISE_ERROR', 1;
    IF OBJECT_ID(N'dbo.QCT_EXPERTISE_ERROR_LOG',N'U') IS NULL THROW 51083, 'AiSchemaMissingLegacyTable:QCT_EXPERTISE_ERROR_LOG', 1;
    IF OBJECT_ID(N'dbo.ULIST_IMPORT_BATCH',N'U') IS NULL THROW 51083, 'AiSchemaMissingLegacyTable:ULIST_IMPORT_BATCH', 1;
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.ULIST_IMPORT_BATCH') AND name='BATCH_ID' AND TYPE_NAME(system_type_id)='nvarchar' AND max_length=256 AND is_nullable=0 AND collation_name='Latin1_General_100_BIN2') THROW 51084, 'AiSchemaBatchKeyMismatch', 1;
    IF OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN') IS NOT NULL AND OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN',N'U') IS NULL THROW 51085, 'AiSchemaConflictingObject:QC_EXPERTISE_AI_RUN', 1;
    IF OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN',N'U') IS NULL
        EXEC sys.sp_executesql N'CREATE TABLE dbo.QC_EXPERTISE_AI_RUN (
        [RUN_ID] uniqueidentifier NOT NULL,
        [RUN_KEY] char(64) COLLATE Latin1_General_100_BIN2 NOT NULL,
        [SCOPE_JSON] nvarchar(max) NOT NULL,
        [INPUT_HASH] char(64) COLLATE Latin1_General_100_BIN2 NOT NULL,
        [RULES_HASH] char(64) COLLATE Latin1_General_100_BIN2 NOT NULL,
        [RULES_SNAPSHOT] nvarchar(max) NOT NULL,
        [SETTINGS_JSON] nvarchar(max) NOT NULL,
        [STATUS] varchar(24) NOT NULL,
        [STARTED_AT] datetimeoffset NULL,
        [FINISHED_AT] datetimeoffset NULL,
        [CREATED_BY] nvarchar(12) NOT NULL,
        [SCHEMA_VERSION] int NOT NULL
    )';
    -- FAULT INJECTION POINT
    IF OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') IS NOT NULL AND OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT',N'U') IS NULL THROW 51085, 'AiSchemaConflictingObject:QC_EXPERTISE_AI_RESULT', 1;
    IF OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT',N'U') IS NULL
        EXEC sys.sp_executesql N'CREATE TABLE dbo.QC_EXPERTISE_AI_RESULT (
        [RESULT_ID] bigint IDENTITY(1,1) NOT NULL,
        [RUN_ID] uniqueidentifier NOT NULL,
        [QC_RPT_SEQ] int NOT NULL,
        [INPUT_HASH] char(64) COLLATE Latin1_General_100_BIN2 NOT NULL,
        [PREVIOUS_TEXT] nvarchar(max) NOT NULL,
        [CURRENT_TEXT] nvarchar(max) NOT NULL,
        [DECISION_STATUS] varchar(24) NOT NULL,
        [REMARK_STATUS] varchar(24) NOT NULL,
        [LOCAL_CHECK_JSON] nvarchar(max) NOT NULL,
        [MODEL_RESULT_JSON] nvarchar(max) NULL,
        [FINAL_CODES_JSON] nvarchar(max) NOT NULL,
        [OPTION_REMARKS_JSON] nvarchar(max) NOT NULL,
        [NEEDS_REVIEW] bit NOT NULL,
        [UPDATED_AT] datetimeoffset NOT NULL,
        [ROW_VERSION] rowversion NOT NULL
    )';
    IF OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT') IS NOT NULL AND OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT',N'U') IS NULL THROW 51085, 'AiSchemaConflictingObject:QC_EXPERTISE_AI_ATTEMPT', 1;
    IF OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT',N'U') IS NULL
        EXEC sys.sp_executesql N'CREATE TABLE dbo.QC_EXPERTISE_AI_ATTEMPT (
        [ATTEMPT_ID] bigint IDENTITY(1,1) NOT NULL,
        [RESULT_ID] bigint NOT NULL,
        [STAGE] varchar(16) NOT NULL,
        [OPTION_CODE] nvarchar(12) NOT NULL,
        [ATTEMPT_NO] int NOT NULL,
        [REQUEST_HASH] char(64) COLLATE Latin1_General_100_BIN2 NOT NULL,
        [PROVIDER_REQUEST_ID] nvarchar(200) NULL,
        [STATUS] varchar(24) NOT NULL,
        [HTTP_STATUS] int NULL,
        [ERROR_CODE] nvarchar(100) NULL,
        [STARTED_AT] datetimeoffset NOT NULL,
        [FINISHED_AT] datetimeoffset NULL,
        [ELAPSED_MS] bigint NULL,
        [USAGE_JSON] nvarchar(max) NULL,
        [ESTIMATED_COST] decimal(20,8) NULL,
        [CURRENCY] char(3) NULL,
        [PRICE_VERSION] nvarchar(100) NULL,
        [REQUEST_ARTIFACT_PATH] nvarchar(1024) NULL,
        [RESPONSE_ARTIFACT_PATH] nvarchar(1024) NULL,
        [REQUEST_ARTIFACT_SHA256] char(64) COLLATE Latin1_General_100_BIN2 NULL,
        [RESPONSE_ARTIFACT_SHA256] char(64) COLLATE Latin1_General_100_BIN2 NULL
    )';
    IF COL_LENGTH(N'dbo.QC_TEACHER_EXPERTISE',N'IMPORT_BATCH_ID') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_TEACHER_EXPERTISE ADD [IMPORT_BATCH_ID] nvarchar(128) COLLATE Latin1_General_100_BIN2 NULL';
    IF COL_LENGTH(N'dbo.QC_TEACHER_EXPERTISE',N'SOURCE_ROW_ID') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_TEACHER_EXPERTISE ADD [SOURCE_ROW_ID] varchar(64) NULL';
    IF COL_LENGTH(N'dbo.QC_TEACHER_EXPERTISE',N'BASELINE_PERIOD_KEY') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_TEACHER_EXPERTISE ADD [BASELINE_PERIOD_KEY] nvarchar(12) NULL';
    IF COL_LENGTH(N'dbo.QC_TEACHER_EXPERTISE',N'BASELINE_TEACHER_KEY') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_TEACHER_EXPERTISE ADD [BASELINE_TEACHER_KEY] nvarchar(12) NULL';
    IF COL_LENGTH(N'dbo.QC_TEACHER_EXPERTISE',N'BASELINE_DATA_SOURCE') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_TEACHER_EXPERTISE ADD [BASELINE_DATA_SOURCE] nvarchar(30) NULL';
    IF COL_LENGTH(N'dbo.QC_TEACHER_EXPERTISE_LOG',N'IMPORT_BATCH_ID') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_TEACHER_EXPERTISE_LOG ADD [IMPORT_BATCH_ID] nvarchar(128) COLLATE Latin1_General_100_BIN2 NULL';
    IF COL_LENGTH(N'dbo.QC_TEACHER_EXPERTISE_LOG',N'SOURCE_ROW_ID') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_TEACHER_EXPERTISE_LOG ADD [SOURCE_ROW_ID] varchar(64) NULL';
    IF COL_LENGTH(N'dbo.QC_TEACHER_EXPERTISE_LOG',N'BASELINE_PERIOD_KEY') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_TEACHER_EXPERTISE_LOG ADD [BASELINE_PERIOD_KEY] nvarchar(12) NULL';
    IF COL_LENGTH(N'dbo.QC_TEACHER_EXPERTISE_LOG',N'BASELINE_TEACHER_KEY') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_TEACHER_EXPERTISE_LOG ADD [BASELINE_TEACHER_KEY] nvarchar(12) NULL';
    IF COL_LENGTH(N'dbo.QC_TEACHER_EXPERTISE_LOG',N'BASELINE_DATA_SOURCE') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_TEACHER_EXPERTISE_LOG ADD [BASELINE_DATA_SOURCE] nvarchar(30) NULL';
    IF COL_LENGTH(N'dbo.QCT_EXPERTISE_ERROR',N'QC_RPT_SEQ') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QCT_EXPERTISE_ERROR ADD [QC_RPT_SEQ] int NULL';
    IF COL_LENGTH(N'dbo.QCT_EXPERTISE_ERROR',N'AI_RESULT_ID') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QCT_EXPERTISE_ERROR ADD [AI_RESULT_ID] bigint NULL';
    IF COL_LENGTH(N'dbo.QCT_EXPERTISE_ERROR_LOG',N'QC_RPT_SEQ') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QCT_EXPERTISE_ERROR_LOG ADD [QC_RPT_SEQ] int NULL';
    IF COL_LENGTH(N'dbo.QCT_EXPERTISE_ERROR_LOG',N'AI_RESULT_ID') IS NULL
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QCT_EXPERTISE_ERROR_LOG ADD [AI_RESULT_ID] bigint NULL';
    DECLARE @columns TABLE(t sysname,n sysname,ty sysname,len smallint,nul bit,ident bit,prec tinyint NULL,scale tinyint NULL,coll sysname NULL);
    INSERT @columns VALUES
        (N'QC_EXPERTISE_AI_RUN',N'RUN_ID',N'uniqueidentifier',16,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RUN',N'RUN_KEY',N'char',64,0,0,NULL,NULL,N'Latin1_General_100_BIN2'),
        (N'QC_EXPERTISE_AI_RUN',N'SCOPE_JSON',N'nvarchar',-1,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RUN',N'INPUT_HASH',N'char',64,0,0,NULL,NULL,N'Latin1_General_100_BIN2'),
        (N'QC_EXPERTISE_AI_RUN',N'RULES_HASH',N'char',64,0,0,NULL,NULL,N'Latin1_General_100_BIN2'),
        (N'QC_EXPERTISE_AI_RUN',N'RULES_SNAPSHOT',N'nvarchar',-1,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RUN',N'SETTINGS_JSON',N'nvarchar',-1,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RUN',N'STATUS',N'varchar',24,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RUN',N'STARTED_AT',N'datetimeoffset',10,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RUN',N'FINISHED_AT',N'datetimeoffset',10,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RUN',N'CREATED_BY',N'nvarchar',24,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RUN',N'SCHEMA_VERSION',N'int',4,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'RESULT_ID',N'bigint',8,0,1,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'RUN_ID',N'uniqueidentifier',16,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'QC_RPT_SEQ',N'int',4,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'INPUT_HASH',N'char',64,0,0,NULL,NULL,N'Latin1_General_100_BIN2'),
        (N'QC_EXPERTISE_AI_RESULT',N'PREVIOUS_TEXT',N'nvarchar',-1,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'CURRENT_TEXT',N'nvarchar',-1,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'DECISION_STATUS',N'varchar',24,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'REMARK_STATUS',N'varchar',24,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'LOCAL_CHECK_JSON',N'nvarchar',-1,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'MODEL_RESULT_JSON',N'nvarchar',-1,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'FINAL_CODES_JSON',N'nvarchar',-1,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'OPTION_REMARKS_JSON',N'nvarchar',-1,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'NEEDS_REVIEW',N'bit',1,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'UPDATED_AT',N'datetimeoffset',10,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_RESULT',N'ROW_VERSION',N'timestamp',8,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'ATTEMPT_ID',N'bigint',8,0,1,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'RESULT_ID',N'bigint',8,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'STAGE',N'varchar',16,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'OPTION_CODE',N'nvarchar',24,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'ATTEMPT_NO',N'int',4,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'REQUEST_HASH',N'char',64,0,0,NULL,NULL,N'Latin1_General_100_BIN2'),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'PROVIDER_REQUEST_ID',N'nvarchar',400,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'STATUS',N'varchar',24,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'HTTP_STATUS',N'int',4,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'ERROR_CODE',N'nvarchar',200,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'STARTED_AT',N'datetimeoffset',10,0,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'FINISHED_AT',N'datetimeoffset',10,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'ELAPSED_MS',N'bigint',8,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'USAGE_JSON',N'nvarchar',-1,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'ESTIMATED_COST',N'decimal',13,1,0,20,8,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'CURRENCY',N'char',3,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'PRICE_VERSION',N'nvarchar',200,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'REQUEST_ARTIFACT_PATH',N'nvarchar',2048,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'RESPONSE_ARTIFACT_PATH',N'nvarchar',2048,1,0,NULL,NULL,NULL),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'REQUEST_ARTIFACT_SHA256',N'char',64,1,0,NULL,NULL,N'Latin1_General_100_BIN2'),
        (N'QC_EXPERTISE_AI_ATTEMPT',N'RESPONSE_ARTIFACT_SHA256',N'char',64,1,0,NULL,NULL,N'Latin1_General_100_BIN2'),
        (N'QC_TEACHER_EXPERTISE',N'IMPORT_BATCH_ID',N'nvarchar',256,1,0,NULL,NULL,N'Latin1_General_100_BIN2'),
        (N'QC_TEACHER_EXPERTISE',N'SOURCE_ROW_ID',N'varchar',64,1,0,NULL,NULL,NULL),
        (N'QC_TEACHER_EXPERTISE',N'BASELINE_PERIOD_KEY',N'nvarchar',24,1,0,NULL,NULL,NULL),
        (N'QC_TEACHER_EXPERTISE',N'BASELINE_TEACHER_KEY',N'nvarchar',24,1,0,NULL,NULL,NULL),
        (N'QC_TEACHER_EXPERTISE',N'BASELINE_DATA_SOURCE',N'nvarchar',60,1,0,NULL,NULL,NULL),
        (N'QC_TEACHER_EXPERTISE_LOG',N'IMPORT_BATCH_ID',N'nvarchar',256,1,0,NULL,NULL,N'Latin1_General_100_BIN2'),
        (N'QC_TEACHER_EXPERTISE_LOG',N'SOURCE_ROW_ID',N'varchar',64,1,0,NULL,NULL,NULL),
        (N'QC_TEACHER_EXPERTISE_LOG',N'BASELINE_PERIOD_KEY',N'nvarchar',24,1,0,NULL,NULL,NULL),
        (N'QC_TEACHER_EXPERTISE_LOG',N'BASELINE_TEACHER_KEY',N'nvarchar',24,1,0,NULL,NULL,NULL),
        (N'QC_TEACHER_EXPERTISE_LOG',N'BASELINE_DATA_SOURCE',N'nvarchar',60,1,0,NULL,NULL,NULL),
        (N'QCT_EXPERTISE_ERROR',N'QC_RPT_SEQ',N'int',4,1,0,NULL,NULL,NULL),
        (N'QCT_EXPERTISE_ERROR',N'AI_RESULT_ID',N'bigint',8,1,0,NULL,NULL,NULL),
        (N'QCT_EXPERTISE_ERROR_LOG',N'QC_RPT_SEQ',N'int',4,1,0,NULL,NULL,NULL),
        (N'QCT_EXPERTISE_ERROR_LOG',N'AI_RESULT_ID',N'bigint',8,1,0,NULL,NULL,NULL);
    DECLARE @bad nvarchar(2048);
    SELECT TOP (1) @bad=N'AiSchemaColumnMismatch:'+e.t+N'.'+e.n FROM @columns e LEFT JOIN sys.columns c ON c.object_id=OBJECT_ID(N'dbo.'+e.t) AND c.name=e.n WHERE c.column_id IS NULL OR TYPE_NAME(c.system_type_id)<>e.ty OR c.max_length<>e.len OR c.is_nullable<>e.nul OR c.is_identity<>e.ident OR (e.prec IS NOT NULL AND (c.precision<>e.prec OR c.scale<>e.scale)) OR (e.coll IS NOT NULL AND ISNULL(c.collation_name,'')<>e.coll);
    IF @bad IS NOT NULL THROW 51086, @bad, 1;
    IF (SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN')) <> 12 THROW 51086, 'AiSchemaUnexpectedColumn:QC_EXPERTISE_AI_RUN', 1;
    IF (SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT')) <> 15 THROW 51086, 'AiSchemaUnexpectedColumn:QC_EXPERTISE_AI_RESULT', 1;
    IF (SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT')) <> 21 THROW 51086, 'AiSchemaUnexpectedColumn:QC_EXPERTISE_AI_ATTEMPT', 1;
    IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN') AND name=N'PK_QC_EXPERTISE_AI_RUN')
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_RUN ADD CONSTRAINT PK_QC_EXPERTISE_AI_RUN PRIMARY KEY ([RUN_ID])';
    IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND name=N'PK_QC_EXPERTISE_AI_RESULT')
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_RESULT ADD CONSTRAINT PK_QC_EXPERTISE_AI_RESULT PRIMARY KEY ([RESULT_ID])';
    IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT') AND name=N'PK_QC_EXPERTISE_AI_ATTEMPT')
        EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_ATTEMPT ADD CONSTRAINT PK_QC_EXPERTISE_AI_ATTEMPT PRIMARY KEY ([ATTEMPT_ID])';
    IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN') AND name=N'UX_AI_RUN_KEY')
        EXEC sys.sp_executesql N'CREATE UNIQUE INDEX UX_AI_RUN_KEY ON dbo.QC_EXPERTISE_AI_RUN ([RUN_KEY])';
    IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND name=N'UX_AI_RESULT_RUN_CASE')
        EXEC sys.sp_executesql N'CREATE UNIQUE INDEX UX_AI_RESULT_RUN_CASE ON dbo.QC_EXPERTISE_AI_RESULT ([RUN_ID],[QC_RPT_SEQ])';
    IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND name=N'UX_AI_RESULT_CASE')
        EXEC sys.sp_executesql N'CREATE UNIQUE INDEX UX_AI_RESULT_CASE ON dbo.QC_EXPERTISE_AI_RESULT ([RESULT_ID],[QC_RPT_SEQ])';
    IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT') AND name=N'UX_AI_ATTEMPT_JOB')
        EXEC sys.sp_executesql N'CREATE UNIQUE INDEX UX_AI_ATTEMPT_JOB ON dbo.QC_EXPERTISE_AI_ATTEMPT ([RESULT_ID],[STAGE],[OPTION_CODE],[ATTEMPT_NO])';
    IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.QC_TEACHER_EXPERTISE') AND name=N'IX_QC_AI_SCOPE')
        EXEC sys.sp_executesql N'CREATE INDEX IX_QC_AI_SCOPE ON dbo.QC_TEACHER_EXPERTISE ([IMPORT_BATCH_ID],[CHECK_STATUS],[ACTIVE])';
    IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.QCT_EXPERTISE_ERROR') AND name=N'IX_QCT_AI_CASE')
        EXEC sys.sp_executesql N'CREATE INDEX IX_QCT_AI_CASE ON dbo.QCT_EXPERTISE_ERROR ([QC_RPT_SEQ],[ACTIVE])';
    IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND name=N'IX_AI_RESULT_PENDING')
        EXEC sys.sp_executesql N'CREATE INDEX IX_AI_RESULT_PENDING ON dbo.QC_EXPERTISE_AI_RESULT ([RUN_ID],[DECISION_STATUS],[REMARK_STATUS])';
    IF NOT EXISTS(SELECT 1 FROM sys.indexes i WHERE i.object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN') AND i.name=N'PK_QC_EXPERTISE_AI_RUN' AND i.is_unique=1 AND i.is_primary_key=1 AND i.is_disabled=0 AND i.ignore_dup_key=0 AND i.has_filter=0 AND i.is_hypothetical=0 AND STUFF((SELECT ','+c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0 ORDER BY ic.key_ordinal FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'RUN_ID') THROW 51087, 'AiSchemaIndexMismatch:PK_QC_EXPERTISE_AI_RUN', 1;
    IF NOT EXISTS(SELECT 1 FROM sys.indexes i WHERE i.object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND i.name=N'PK_QC_EXPERTISE_AI_RESULT' AND i.is_unique=1 AND i.is_primary_key=1 AND i.is_disabled=0 AND i.ignore_dup_key=0 AND i.has_filter=0 AND i.is_hypothetical=0 AND STUFF((SELECT ','+c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0 ORDER BY ic.key_ordinal FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'RESULT_ID') THROW 51087, 'AiSchemaIndexMismatch:PK_QC_EXPERTISE_AI_RESULT', 1;
    IF NOT EXISTS(SELECT 1 FROM sys.indexes i WHERE i.object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT') AND i.name=N'PK_QC_EXPERTISE_AI_ATTEMPT' AND i.is_unique=1 AND i.is_primary_key=1 AND i.is_disabled=0 AND i.ignore_dup_key=0 AND i.has_filter=0 AND i.is_hypothetical=0 AND STUFF((SELECT ','+c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0 ORDER BY ic.key_ordinal FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'ATTEMPT_ID') THROW 51087, 'AiSchemaIndexMismatch:PK_QC_EXPERTISE_AI_ATTEMPT', 1;
    IF NOT EXISTS(SELECT 1 FROM sys.indexes i WHERE i.object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN') AND i.name=N'UX_AI_RUN_KEY' AND i.is_unique=1 AND i.is_primary_key=0 AND i.is_disabled=0 AND i.ignore_dup_key=0 AND i.has_filter=0 AND i.is_hypothetical=0 AND STUFF((SELECT ','+c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0 ORDER BY ic.key_ordinal FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'RUN_KEY') THROW 51087, 'AiSchemaIndexMismatch:UX_AI_RUN_KEY', 1;
    IF NOT EXISTS(SELECT 1 FROM sys.indexes i WHERE i.object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND i.name=N'UX_AI_RESULT_RUN_CASE' AND i.is_unique=1 AND i.is_primary_key=0 AND i.is_disabled=0 AND i.ignore_dup_key=0 AND i.has_filter=0 AND i.is_hypothetical=0 AND STUFF((SELECT ','+c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0 ORDER BY ic.key_ordinal FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'RUN_ID,QC_RPT_SEQ') THROW 51087, 'AiSchemaIndexMismatch:UX_AI_RESULT_RUN_CASE', 1;
    IF NOT EXISTS(SELECT 1 FROM sys.indexes i WHERE i.object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND i.name=N'UX_AI_RESULT_CASE' AND i.is_unique=1 AND i.is_primary_key=0 AND i.is_disabled=0 AND i.ignore_dup_key=0 AND i.has_filter=0 AND i.is_hypothetical=0 AND STUFF((SELECT ','+c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0 ORDER BY ic.key_ordinal FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'RESULT_ID,QC_RPT_SEQ') THROW 51087, 'AiSchemaIndexMismatch:UX_AI_RESULT_CASE', 1;
    IF NOT EXISTS(SELECT 1 FROM sys.indexes i WHERE i.object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT') AND i.name=N'UX_AI_ATTEMPT_JOB' AND i.is_unique=1 AND i.is_primary_key=0 AND i.is_disabled=0 AND i.ignore_dup_key=0 AND i.has_filter=0 AND i.is_hypothetical=0 AND STUFF((SELECT ','+c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0 ORDER BY ic.key_ordinal FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'RESULT_ID,STAGE,OPTION_CODE,ATTEMPT_NO') THROW 51087, 'AiSchemaIndexMismatch:UX_AI_ATTEMPT_JOB', 1;
    IF NOT EXISTS(SELECT 1 FROM sys.indexes i WHERE i.object_id=OBJECT_ID(N'dbo.QC_TEACHER_EXPERTISE') AND i.name=N'IX_QC_AI_SCOPE' AND i.is_unique=0 AND i.is_primary_key=0 AND i.is_disabled=0 AND i.ignore_dup_key=0 AND i.has_filter=0 AND i.is_hypothetical=0 AND STUFF((SELECT ','+c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0 ORDER BY ic.key_ordinal FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'IMPORT_BATCH_ID,CHECK_STATUS,ACTIVE') THROW 51087, 'AiSchemaIndexMismatch:IX_QC_AI_SCOPE', 1;
    IF NOT EXISTS(SELECT 1 FROM sys.indexes i WHERE i.object_id=OBJECT_ID(N'dbo.QCT_EXPERTISE_ERROR') AND i.name=N'IX_QCT_AI_CASE' AND i.is_unique=0 AND i.is_primary_key=0 AND i.is_disabled=0 AND i.ignore_dup_key=0 AND i.has_filter=0 AND i.is_hypothetical=0 AND STUFF((SELECT ','+c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0 ORDER BY ic.key_ordinal FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'QC_RPT_SEQ,ACTIVE') THROW 51087, 'AiSchemaIndexMismatch:IX_QCT_AI_CASE', 1;
    IF NOT EXISTS(SELECT 1 FROM sys.indexes i WHERE i.object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND i.name=N'IX_AI_RESULT_PENDING' AND i.is_unique=0 AND i.is_primary_key=0 AND i.is_disabled=0 AND i.ignore_dup_key=0 AND i.has_filter=0 AND i.is_hypothetical=0 AND STUFF((SELECT ','+c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0 ORDER BY ic.key_ordinal FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'RUN_ID,DECISION_STATUS,REMARK_STATUS') THROW 51087, 'AiSchemaIndexMismatch:IX_AI_RESULT_PENDING', 1;
    IF OBJECT_ID(N'dbo.FK_QC_AI_BATCH',N'F') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_TEACHER_EXPERTISE WITH CHECK ADD CONSTRAINT FK_QC_AI_BATCH FOREIGN KEY (IMPORT_BATCH_ID) REFERENCES dbo.ULIST_IMPORT_BATCH (BATCH_ID) ON DELETE NO ACTION ON UPDATE NO ACTION';
    IF NOT EXISTS(SELECT 1 FROM sys.foreign_keys f WHERE f.object_id=OBJECT_ID(N'dbo.FK_QC_AI_BATCH',N'F') AND f.parent_object_id=OBJECT_ID(N'dbo.QC_TEACHER_EXPERTISE') AND f.referenced_object_id=OBJECT_ID(N'dbo.ULIST_IMPORT_BATCH') AND f.is_disabled=0 AND f.is_not_trusted=0 AND f.delete_referential_action=0 AND f.update_referential_action=0 AND STUFF((SELECT ';'+pc.name+'='+rc.name FROM sys.foreign_key_columns fc JOIN sys.columns pc ON pc.object_id=fc.parent_object_id AND pc.column_id=fc.parent_column_id JOIN sys.columns rc ON rc.object_id=fc.referenced_object_id AND rc.column_id=fc.referenced_column_id WHERE fc.constraint_object_id=f.object_id ORDER BY fc.constraint_column_id FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'IMPORT_BATCH_ID=BATCH_ID') THROW 51088, 'AiSchemaForeignKeyMismatch:FK_QC_AI_BATCH', 1;
    IF OBJECT_ID(N'dbo.FK_AI_RESULT_RUN',N'F') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_RESULT WITH CHECK ADD CONSTRAINT FK_AI_RESULT_RUN FOREIGN KEY (RUN_ID) REFERENCES dbo.QC_EXPERTISE_AI_RUN (RUN_ID) ON DELETE NO ACTION ON UPDATE NO ACTION';
    IF NOT EXISTS(SELECT 1 FROM sys.foreign_keys f WHERE f.object_id=OBJECT_ID(N'dbo.FK_AI_RESULT_RUN',N'F') AND f.parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND f.referenced_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN') AND f.is_disabled=0 AND f.is_not_trusted=0 AND f.delete_referential_action=0 AND f.update_referential_action=0 AND STUFF((SELECT ';'+pc.name+'='+rc.name FROM sys.foreign_key_columns fc JOIN sys.columns pc ON pc.object_id=fc.parent_object_id AND pc.column_id=fc.parent_column_id JOIN sys.columns rc ON rc.object_id=fc.referenced_object_id AND rc.column_id=fc.referenced_column_id WHERE fc.constraint_object_id=f.object_id ORDER BY fc.constraint_column_id FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'RUN_ID=RUN_ID') THROW 51088, 'AiSchemaForeignKeyMismatch:FK_AI_RESULT_RUN', 1;
    IF OBJECT_ID(N'dbo.FK_AI_RESULT_QC',N'F') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_RESULT WITH CHECK ADD CONSTRAINT FK_AI_RESULT_QC FOREIGN KEY (QC_RPT_SEQ) REFERENCES dbo.QC_TEACHER_EXPERTISE (RPT_SEQ) ON DELETE NO ACTION ON UPDATE NO ACTION';
    IF NOT EXISTS(SELECT 1 FROM sys.foreign_keys f WHERE f.object_id=OBJECT_ID(N'dbo.FK_AI_RESULT_QC',N'F') AND f.parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND f.referenced_object_id=OBJECT_ID(N'dbo.QC_TEACHER_EXPERTISE') AND f.is_disabled=0 AND f.is_not_trusted=0 AND f.delete_referential_action=0 AND f.update_referential_action=0 AND STUFF((SELECT ';'+pc.name+'='+rc.name FROM sys.foreign_key_columns fc JOIN sys.columns pc ON pc.object_id=fc.parent_object_id AND pc.column_id=fc.parent_column_id JOIN sys.columns rc ON rc.object_id=fc.referenced_object_id AND rc.column_id=fc.referenced_column_id WHERE fc.constraint_object_id=f.object_id ORDER BY fc.constraint_column_id FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'QC_RPT_SEQ=RPT_SEQ') THROW 51088, 'AiSchemaForeignKeyMismatch:FK_AI_RESULT_QC', 1;
    IF OBJECT_ID(N'dbo.FK_AI_ATTEMPT_RESULT',N'F') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_ATTEMPT WITH CHECK ADD CONSTRAINT FK_AI_ATTEMPT_RESULT FOREIGN KEY (RESULT_ID) REFERENCES dbo.QC_EXPERTISE_AI_RESULT (RESULT_ID) ON DELETE NO ACTION ON UPDATE NO ACTION';
    IF NOT EXISTS(SELECT 1 FROM sys.foreign_keys f WHERE f.object_id=OBJECT_ID(N'dbo.FK_AI_ATTEMPT_RESULT',N'F') AND f.parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT') AND f.referenced_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND f.is_disabled=0 AND f.is_not_trusted=0 AND f.delete_referential_action=0 AND f.update_referential_action=0 AND STUFF((SELECT ';'+pc.name+'='+rc.name FROM sys.foreign_key_columns fc JOIN sys.columns pc ON pc.object_id=fc.parent_object_id AND pc.column_id=fc.parent_column_id JOIN sys.columns rc ON rc.object_id=fc.referenced_object_id AND rc.column_id=fc.referenced_column_id WHERE fc.constraint_object_id=f.object_id ORDER BY fc.constraint_column_id FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'RESULT_ID=RESULT_ID') THROW 51088, 'AiSchemaForeignKeyMismatch:FK_AI_ATTEMPT_RESULT', 1;
    IF OBJECT_ID(N'dbo.FK_QCT_AI_QC',N'F') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QCT_EXPERTISE_ERROR WITH CHECK ADD CONSTRAINT FK_QCT_AI_QC FOREIGN KEY (QC_RPT_SEQ) REFERENCES dbo.QC_TEACHER_EXPERTISE (RPT_SEQ) ON DELETE NO ACTION ON UPDATE NO ACTION';
    IF NOT EXISTS(SELECT 1 FROM sys.foreign_keys f WHERE f.object_id=OBJECT_ID(N'dbo.FK_QCT_AI_QC',N'F') AND f.parent_object_id=OBJECT_ID(N'dbo.QCT_EXPERTISE_ERROR') AND f.referenced_object_id=OBJECT_ID(N'dbo.QC_TEACHER_EXPERTISE') AND f.is_disabled=0 AND f.is_not_trusted=0 AND f.delete_referential_action=0 AND f.update_referential_action=0 AND STUFF((SELECT ';'+pc.name+'='+rc.name FROM sys.foreign_key_columns fc JOIN sys.columns pc ON pc.object_id=fc.parent_object_id AND pc.column_id=fc.parent_column_id JOIN sys.columns rc ON rc.object_id=fc.referenced_object_id AND rc.column_id=fc.referenced_column_id WHERE fc.constraint_object_id=f.object_id ORDER BY fc.constraint_column_id FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'QC_RPT_SEQ=RPT_SEQ') THROW 51088, 'AiSchemaForeignKeyMismatch:FK_QCT_AI_QC', 1;
    IF OBJECT_ID(N'dbo.FK_QCT_AI_CASE',N'F') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QCT_EXPERTISE_ERROR WITH CHECK ADD CONSTRAINT FK_QCT_AI_CASE FOREIGN KEY (AI_RESULT_ID,QC_RPT_SEQ) REFERENCES dbo.QC_EXPERTISE_AI_RESULT (RESULT_ID,QC_RPT_SEQ) ON DELETE NO ACTION ON UPDATE NO ACTION';
    IF NOT EXISTS(SELECT 1 FROM sys.foreign_keys f WHERE f.object_id=OBJECT_ID(N'dbo.FK_QCT_AI_CASE',N'F') AND f.parent_object_id=OBJECT_ID(N'dbo.QCT_EXPERTISE_ERROR') AND f.referenced_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND f.is_disabled=0 AND f.is_not_trusted=0 AND f.delete_referential_action=0 AND f.update_referential_action=0 AND STUFF((SELECT ';'+pc.name+'='+rc.name FROM sys.foreign_key_columns fc JOIN sys.columns pc ON pc.object_id=fc.parent_object_id AND pc.column_id=fc.parent_column_id JOIN sys.columns rc ON rc.object_id=fc.referenced_object_id AND rc.column_id=fc.referenced_column_id WHERE fc.constraint_object_id=f.object_id ORDER BY fc.constraint_column_id FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'')=N'AI_RESULT_ID=RESULT_ID;QC_RPT_SEQ=QC_RPT_SEQ') THROW 51088, 'AiSchemaForeignKeyMismatch:FK_QCT_AI_CASE', 1;
    IF OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RUN_SCOPE_JSON',N'C') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_RUN WITH CHECK ADD CONSTRAINT CK_QC_EXPERTISE_AI_RUN_SCOPE_JSON CHECK (ISJSON([SCOPE_JSON])=1)';
    IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE object_id=OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RUN_SCOPE_JSON',N'C') AND parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN') AND is_disabled=0 AND is_not_trusted=0 AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(definition),N'(',N''),N')',N''),N'[',N''),N']',N''),N' ',N''),N'	',N''),N'',N''),N'
',N'')=N'isjsonscope_json=1') THROW 51090, 'AiSchemaCheckMismatch:CK_QC_EXPERTISE_AI_RUN_SCOPE_JSON', 1;
    IF OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RUN_RULES_SNAPSHOT',N'C') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_RUN WITH CHECK ADD CONSTRAINT CK_QC_EXPERTISE_AI_RUN_RULES_SNAPSHOT CHECK (ISJSON([RULES_SNAPSHOT])=1)';
    IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE object_id=OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RUN_RULES_SNAPSHOT',N'C') AND parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN') AND is_disabled=0 AND is_not_trusted=0 AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(definition),N'(',N''),N')',N''),N'[',N''),N']',N''),N' ',N''),N'	',N''),N'',N''),N'
',N'')=N'isjsonrules_snapshot=1') THROW 51090, 'AiSchemaCheckMismatch:CK_QC_EXPERTISE_AI_RUN_RULES_SNAPSHOT', 1;
    IF OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RUN_SETTINGS_JSON',N'C') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_RUN WITH CHECK ADD CONSTRAINT CK_QC_EXPERTISE_AI_RUN_SETTINGS_JSON CHECK (ISJSON([SETTINGS_JSON])=1)';
    IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE object_id=OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RUN_SETTINGS_JSON',N'C') AND parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RUN') AND is_disabled=0 AND is_not_trusted=0 AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(definition),N'(',N''),N')',N''),N'[',N''),N']',N''),N' ',N''),N'	',N''),N'',N''),N'
',N'')=N'isjsonsettings_json=1') THROW 51090, 'AiSchemaCheckMismatch:CK_QC_EXPERTISE_AI_RUN_SETTINGS_JSON', 1;
    IF OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RESULT_LOCAL_CHECK_JSON',N'C') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_RESULT WITH CHECK ADD CONSTRAINT CK_QC_EXPERTISE_AI_RESULT_LOCAL_CHECK_JSON CHECK (ISJSON([LOCAL_CHECK_JSON])=1)';
    IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE object_id=OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RESULT_LOCAL_CHECK_JSON',N'C') AND parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND is_disabled=0 AND is_not_trusted=0 AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(definition),N'(',N''),N')',N''),N'[',N''),N']',N''),N' ',N''),N'	',N''),N'',N''),N'
',N'')=N'isjsonlocal_check_json=1') THROW 51090, 'AiSchemaCheckMismatch:CK_QC_EXPERTISE_AI_RESULT_LOCAL_CHECK_JSON', 1;
    IF OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RESULT_MODEL_RESULT_JSON',N'C') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_RESULT WITH CHECK ADD CONSTRAINT CK_QC_EXPERTISE_AI_RESULT_MODEL_RESULT_JSON CHECK (ISJSON([MODEL_RESULT_JSON])=1)';
    IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE object_id=OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RESULT_MODEL_RESULT_JSON',N'C') AND parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND is_disabled=0 AND is_not_trusted=0 AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(definition),N'(',N''),N')',N''),N'[',N''),N']',N''),N' ',N''),N'	',N''),N'',N''),N'
',N'')=N'isjsonmodel_result_json=1') THROW 51090, 'AiSchemaCheckMismatch:CK_QC_EXPERTISE_AI_RESULT_MODEL_RESULT_JSON', 1;
    IF OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RESULT_FINAL_CODES_JSON',N'C') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_RESULT WITH CHECK ADD CONSTRAINT CK_QC_EXPERTISE_AI_RESULT_FINAL_CODES_JSON CHECK (ISJSON([FINAL_CODES_JSON])=1)';
    IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE object_id=OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RESULT_FINAL_CODES_JSON',N'C') AND parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND is_disabled=0 AND is_not_trusted=0 AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(definition),N'(',N''),N')',N''),N'[',N''),N']',N''),N' ',N''),N'	',N''),N'',N''),N'
',N'')=N'isjsonfinal_codes_json=1') THROW 51090, 'AiSchemaCheckMismatch:CK_QC_EXPERTISE_AI_RESULT_FINAL_CODES_JSON', 1;
    IF OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RESULT_OPTION_REMARKS_JSON',N'C') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_RESULT WITH CHECK ADD CONSTRAINT CK_QC_EXPERTISE_AI_RESULT_OPTION_REMARKS_JSON CHECK (ISJSON([OPTION_REMARKS_JSON])=1)';
    IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE object_id=OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_RESULT_OPTION_REMARKS_JSON',N'C') AND parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_RESULT') AND is_disabled=0 AND is_not_trusted=0 AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(definition),N'(',N''),N')',N''),N'[',N''),N']',N''),N' ',N''),N'	',N''),N'',N''),N'
',N'')=N'isjsonoption_remarks_json=1') THROW 51090, 'AiSchemaCheckMismatch:CK_QC_EXPERTISE_AI_RESULT_OPTION_REMARKS_JSON', 1;
    IF OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_ATTEMPT_USAGE_JSON',N'C') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_ATTEMPT WITH CHECK ADD CONSTRAINT CK_QC_EXPERTISE_AI_ATTEMPT_USAGE_JSON CHECK (ISJSON([USAGE_JSON])=1)';
    IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE object_id=OBJECT_ID(N'dbo.CK_QC_EXPERTISE_AI_ATTEMPT_USAGE_JSON',N'C') AND parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT') AND is_disabled=0 AND is_not_trusted=0 AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(definition),N'(',N''),N')',N''),N'[',N''),N']',N''),N' ',N''),N'	',N''),N'',N''),N'
',N'')=N'isjsonusage_json=1') THROW 51090, 'AiSchemaCheckMismatch:CK_QC_EXPERTISE_AI_ATTEMPT_USAGE_JSON', 1;
    IF OBJECT_ID(N'dbo.CK_QCT_AI_CASE_REQUIRED',N'C') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QCT_EXPERTISE_ERROR WITH CHECK ADD CONSTRAINT CK_QCT_AI_CASE_REQUIRED CHECK ([AI_RESULT_ID] IS NULL OR [QC_RPT_SEQ] IS NOT NULL)';
    IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE object_id=OBJECT_ID(N'dbo.CK_QCT_AI_CASE_REQUIRED',N'C') AND parent_object_id=OBJECT_ID(N'dbo.QCT_EXPERTISE_ERROR') AND is_disabled=0 AND is_not_trusted=0 AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(definition),N'(',N''),N')',N''),N'[',N''),N']',N''),N' ',N''),N'	',N''),N'',N''),N'
',N'')=N'ai_result_idisnullorqc_rpt_seqisnotnull') THROW 51090, 'AiSchemaCheckMismatch:CK_QCT_AI_CASE_REQUIRED', 1;
    IF OBJECT_ID(N'dbo.CK_AI_ATTEMPT_POSITIVE',N'C') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_ATTEMPT WITH CHECK ADD CONSTRAINT CK_AI_ATTEMPT_POSITIVE CHECK ([ATTEMPT_NO]>0)';
    IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE object_id=OBJECT_ID(N'dbo.CK_AI_ATTEMPT_POSITIVE',N'C') AND parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT') AND is_disabled=0 AND is_not_trusted=0 AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(definition),N'(',N''),N')',N''),N'[',N''),N']',N''),N' ',N''),N'	',N''),N'',N''),N'
',N'')=N'attempt_no>0') THROW 51090, 'AiSchemaCheckMismatch:CK_AI_ATTEMPT_POSITIVE', 1;
    IF OBJECT_ID(N'dbo.CK_AI_COST_NONNEGATIVE',N'C') IS NULL EXEC sys.sp_executesql N'ALTER TABLE dbo.QC_EXPERTISE_AI_ATTEMPT WITH CHECK ADD CONSTRAINT CK_AI_COST_NONNEGATIVE CHECK ([ESTIMATED_COST]>=0)';
    IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE object_id=OBJECT_ID(N'dbo.CK_AI_COST_NONNEGATIVE',N'C') AND parent_object_id=OBJECT_ID(N'dbo.QC_EXPERTISE_AI_ATTEMPT') AND is_disabled=0 AND is_not_trusted=0 AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(definition),N'(',N''),N')',N''),N'[',N''),N']',N''),N' ',N''),N'	',N''),N'',N''),N'
',N'')=N'estimated_cost>=0') THROW 51090, 'AiSchemaCheckMismatch:CK_AI_COST_NONNEGATIVE', 1;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
