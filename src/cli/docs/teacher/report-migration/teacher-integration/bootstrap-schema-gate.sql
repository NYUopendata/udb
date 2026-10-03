USE [$(DB_NAME)];
GO
SET NOCOUNT ON;
DECLARE @Expected TABLE(ordinal int, name sysname, type sysname, byte_length int, nullable bit);
INSERT INTO @Expected VALUES
(1,N'RPT_SEQ',N'int',4,0),
(2,N'STAT_TEACHER_KEY',N'varchar',12,0),
(3,N'STAT_TEACHER_SERIAL_KEY',N'int',4,0),
(4,N'RPT_MST_KEY',N'varchar',12,0),
(5,N'DATA_SOURCE',N'varchar',12,0),
(6,N'UNIVERSITY_KEY',N'varchar',12,0),
(7,N'DEPARTMENT_ID',N'varchar',12,0),
(8,N'DEPARTMENT_NAME',N'varchar',150,0),
(9,N'NATION_ID',N'varchar',5,0),
(10,N'OFFICIAL_POST',N'varchar',5,0),
(11,N'AGE',N'int',4,0),
(12,N'REGULAR',N'varchar',12,0),
(13,N'EDUCATION',N'varchar',5,0),
(14,N'TEACHER_KIND',N'varchar',30,0),
(15,N'CONTRACT_RANK',N'nvarchar',60,0),
(16,N'GENDER',N'varchar',10,0),
(17,N'COUNT',N'int',4,0),
(18,N'HAVE_DATA',N'varchar',1,0),
(19,N'ACTIVE',N'varchar',1,0),
(20,N'TRX_DATE',N'varchar',19,0),
(21,N'TRX_USER_KEY',N'varchar',12,0),
(22,N'TRX_USER_SERIAL_KEY',N'int',4,0);
IF EXISTS (
 SELECT ordinal,name,type,byte_length,nullable FROM @Expected
 EXCEPT
 SELECT c.column_id,c.name,TYPE_NAME(c.system_type_id),c.max_length,c.is_nullable
 FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.STAT_TEACHER_INTEGATION_STATISTICS')
) OR EXISTS (
 SELECT c.column_id,c.name,TYPE_NAME(c.system_type_id),c.max_length,c.is_nullable
 FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.STAT_TEACHER_INTEGATION_STATISTICS')
 EXCEPT
 SELECT ordinal,name,type,byte_length,nullable FROM @Expected
) THROW 51220, 'Teacher 22-column schema mismatch', 1;
IF NOT EXISTS (
 SELECT 1 FROM sys.identity_columns
 WHERE object_id=OBJECT_ID('dbo.STAT_TEACHER_INTEGATION_STATISTICS')
 AND name='RPT_SEQ' AND CONVERT(bigint,seed_value)=7001 AND CONVERT(bigint,increment_value)=7
) THROW 51221, 'Teacher identity seed/increment mismatch', 1;
IF CONVERT(varchar(128),DATABASEPROPERTYEX(DB_NAME(),'Collation')) <> 'Chinese_Taiwan_Stroke_CI_AS'
 THROW 51222, 'Teacher database collation mismatch', 1;
IF EXISTS (
 SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.STAT_TEACHER_INTEGATION_STATISTICS')
 AND TYPE_NAME(system_type_id) IN ('varchar','nvarchar')
 AND (collation_name IS NULL OR collation_name <> 'Chinese_Taiwan_Stroke_CI_AS')
) THROW 51223, 'Teacher text column collation mismatch', 1;
IF (SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY) <> 147
 OR (SELECT COUNT(DISTINCT UNIVERSITY_ID) FROM dbo.SYS_B_UNIVERSITY) <> 147
 THROW 51224, 'Teacher 147 unique source schools missing', 1;
IF EXISTS (
 SELECT 1 FROM dbo.SYS_B_UNIVERSITY s
 WHERE 1 <> (
  SELECT COUNT(*) FROM (
   SELECT DISTINCT u.UNIVERSITY_KEY,u.UNIVERSITY_NAME FROM dbo.SYS_B_UNIVERSITY u
   WHERE RIGHT('00'+CAST(u.UNIVERSITY_ID AS VARCHAR),4)=s.UNIVERSITY_ID
   AND u.ACTIVE='Y' AND (u.IS_OLD IS NULL OR u.IS_OLD<>'Y')
   AND EXISTS (
    SELECT 1 FROM dbo.OPENDATA_B_SBRD_UNIVERSITY_MTL m
    WHERE m.STAT_UNIVERSITY_ID=u.UNIVERSITY_ID
    AND UPPER(LTRIM(RTRIM(m.UNIVERSITY_STATE)))='CURRENT'
   )
  ) matched
 )
) THROW 51225, 'Teacher shared Current lookup must uniquely match every source school', 1;
IF NOT EXISTS (
 SELECT 1 FROM sys.columns
 WHERE object_id=OBJECT_ID('dbo.SYS_B_PERIOD') AND name='YEAR' AND TYPE_NAME(system_type_id)='int'
) OR NOT EXISTS (
 SELECT 1 FROM sys.columns
 WHERE object_id=OBJECT_ID('dbo.SYS_B_PERIOD') AND name='SEMESTER' AND TYPE_NAME(system_type_id)='int'
) THROW 51226, 'Teacher Period must retain native INT columns for Dapper materialization test', 1;
GO
