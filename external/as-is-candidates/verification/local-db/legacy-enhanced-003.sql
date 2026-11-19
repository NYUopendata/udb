-- LOCAL SANDBOX ONLY. Legacy RESULT rows remain the response records; extension tables
-- bind a school/check and identify the one current result without guessing old null schools.
CREATE UNIQUE INDEX UX_VE_LegacySchoolScope
ON dbo.SBRD_UNIVERSITY_MTL(RPT_SEQ,UNIVERSITY_KEY);
CREATE UNIQUE INDEX UX_VE_LegacyResultScope
ON dbo.QA_OPENDATA_STAT_AUDIT_RESULT(RPT_SEQ,QA_OPENDATA_STAT_KEY,UNIVERSITY_KEY,ACTIVE);
GO
ALTER TABLE verification_ext.ReportBinding ADD LegacyFormKey nvarchar(50) NULL;
GO
DISABLE TRIGGER verification_ext.TR_VE_ReportBinding_Immutable ON verification_ext.ReportBinding;
UPDATE b SET LegacyFormKey=f.QA_OPENDATA_STAT_KEY
FROM verification_ext.ReportBinding b
JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.RPT_SEQ=b.LegacyFormSeq;
ENABLE TRIGGER verification_ext.TR_VE_ReportBinding_Immutable ON verification_ext.ReportBinding;
GO
ALTER TABLE verification_ext.ReportBinding ALTER COLUMN LegacyFormKey nvarchar(50) NOT NULL;
ALTER TABLE verification_ext.ReportBinding
ADD CONSTRAINT UQ_VE_ReportBinding_FormKey UNIQUE(PeriodId,ConfigId,LegacyFormKey);
GO
ALTER TRIGGER verification_ext.TR_VE_ReportBinding_Scope
ON verification_ext.ReportBinding AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN verification_ext.PeriodBinding p ON p.PeriodId=i.PeriodId
        JOIN dbo.QA_OPENDATA_STAT_AUDIT_FORM f ON f.RPT_SEQ=i.LegacyFormSeq
        WHERE CONVERT(nvarchar(12),p.LegacyPeriodKey) COLLATE Latin1_General_100_BIN2
                <> i.LegacyPeriodKey COLLATE Latin1_General_100_BIN2
           OR i.LegacySection COLLATE Latin1_General_100_BIN2
                <> (CASE i.Stage WHEN 'first' THEN N'First' ELSE N'Second' END) COLLATE Latin1_General_100_BIN2
           OR i.LegacyFormKey COLLATE Latin1_General_100_BIN2
                <> CONVERT(nvarchar(50),f.QA_OPENDATA_STAT_KEY) COLLATE Latin1_General_100_BIN2
    ) THROW 51061,'Legacy form does not match the bound period, stage and form key',1;
END;
GO
CREATE TABLE verification_ext.SchoolBinding (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    LegacySchoolSeq int NOT NULL,
    LegacySchoolKey varchar(12) NOT NULL,
    CreatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_VE_SchoolBinding_Time DEFAULT SYSUTCDATETIME(),
    Version rowversion NOT NULL,
    CONSTRAINT PK_VE_SchoolBinding PRIMARY KEY(PeriodId,SchoolId),
    CONSTRAINT UQ_VE_SchoolBinding_SchoolKey UNIQUE(PeriodId,SchoolId,LegacySchoolKey),
    CONSTRAINT UQ_VE_SchoolBinding_LegacySeq UNIQUE(PeriodId,LegacySchoolSeq),
    CONSTRAINT UQ_VE_SchoolBinding_LegacyKey UNIQUE(PeriodId,LegacySchoolKey),
    CONSTRAINT FK_VE_SchoolBinding_Period FOREIGN KEY(PeriodId)
        REFERENCES verification_ext.PeriodBinding(PeriodId),
    CONSTRAINT FK_VE_SchoolBinding_Legacy FOREIGN KEY(LegacySchoolSeq,LegacySchoolKey)
        REFERENCES dbo.SBRD_UNIVERSITY_MTL(RPT_SEQ,UNIVERSITY_KEY),
    CONSTRAINT CK_VE_SchoolBinding_Name CHECK(SchoolId NOT LIKE '%[^a-z0-9-]%'
        AND SchoolId LIKE '[a-z0-9]%' AND SchoolId LIKE '%[a-z0-9]')
);
GO
CREATE TRIGGER verification_ext.TR_VE_SchoolBinding_Immutable
ON verification_ext.SchoolBinding AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    THROW 51064,'School binding is immutable',1;
END;
GO
CREATE TABLE verification_ext.CheckCurrent (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    CheckId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ConfigId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    DataRevision nvarchar(max) NOT NULL,
    ResponseRevision bigint NOT NULL CONSTRAINT DF_VE_CheckCurrent_Revision DEFAULT 0,
    CurrentHistoryRevision bigint NULL,
    CurrentResultSeq int NULL,
    LegacyResultFormKey nvarchar(50) NULL,
    LegacyResultSchoolKey varchar(12) NULL,
    LegacyResultActive nvarchar(1) NULL,
    State varchar(16) COLLATE Latin1_General_100_BIN2 NOT NULL
        CONSTRAINT DF_VE_CheckCurrent_State DEFAULT 'PENDING',
    Version rowversion NOT NULL,
    CONSTRAINT PK_VE_CheckCurrent PRIMARY KEY(PeriodId,SchoolId,CheckId),
    CONSTRAINT UQ_VE_CheckCurrent_Config UNIQUE(PeriodId,SchoolId,ConfigId),
    CONSTRAINT FK_VE_CheckCurrent_School FOREIGN KEY(PeriodId,SchoolId)
        REFERENCES verification_ext.SchoolBinding(PeriodId,SchoolId),
    CONSTRAINT FK_VE_CheckCurrent_Report FOREIGN KEY(PeriodId,ConfigId)
        REFERENCES verification_ext.ReportBinding(PeriodId,ConfigId),
    CONSTRAINT FK_VE_CheckCurrent_FormScope FOREIGN KEY(PeriodId,ConfigId,LegacyResultFormKey)
        REFERENCES verification_ext.ReportBinding(PeriodId,ConfigId,LegacyFormKey),
    CONSTRAINT FK_VE_CheckCurrent_SchoolScope FOREIGN KEY(PeriodId,SchoolId,LegacyResultSchoolKey)
        REFERENCES verification_ext.SchoolBinding(PeriodId,SchoolId,LegacySchoolKey),
    CONSTRAINT FK_VE_CheckCurrent_LegacyResult FOREIGN KEY(
        CurrentResultSeq,LegacyResultFormKey,LegacyResultSchoolKey,LegacyResultActive)
        REFERENCES dbo.QA_OPENDATA_STAT_AUDIT_RESULT(
            RPT_SEQ,QA_OPENDATA_STAT_KEY,UNIVERSITY_KEY,ACTIVE),
    CONSTRAINT CK_VE_CheckCurrent_CheckId CHECK(CheckId NOT LIKE '%[^a-z0-9-]%'
        AND CheckId LIKE '[a-z0-9]%' AND CheckId LIKE '%[a-z0-9]'),
    CONSTRAINT CK_VE_CheckCurrent_DataRevision CHECK(LEN(DataRevision)>0),
    CONSTRAINT CK_VE_CheckCurrent_State CHECK(
        (State='PENDING' AND ResponseRevision>=0 AND CurrentHistoryRevision IS NULL
            AND CurrentResultSeq IS NULL AND LegacyResultFormKey IS NULL
            AND LegacyResultSchoolKey IS NULL AND LegacyResultActive IS NULL)
        OR (State='COMPLETED' AND ResponseRevision>0 AND CurrentHistoryRevision=ResponseRevision
            AND CurrentResultSeq IS NOT NULL AND LegacyResultFormKey IS NOT NULL
            AND LegacyResultSchoolKey IS NOT NULL AND LegacyResultActive=N'Y'))
);
GO
CREATE TABLE verification_ext.ResponseHistory (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    CheckId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ResponseRevision bigint NOT NULL,
    EventKind varchar(10) COLLATE Latin1_General_100_BIN2 NOT NULL,
    LegacyResultSeq int NULL,
    DataRevision nvarchar(max) NOT NULL,
    FullComment nvarchar(max) NOT NULL,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    LegacyUserKey nvarchar(12) NOT NULL,
    RecordedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_VE_ResponseHistory_Time DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_VE_ResponseHistory PRIMARY KEY(PeriodId,SchoolId,CheckId,ResponseRevision),
    CONSTRAINT UQ_VE_ResponseHistory_CurrentPointer UNIQUE(
        PeriodId,SchoolId,CheckId,ResponseRevision,LegacyResultSeq),
    CONSTRAINT FK_VE_ResponseHistory_Check FOREIGN KEY(PeriodId,SchoolId,CheckId)
        REFERENCES verification_ext.CheckCurrent(PeriodId,SchoolId,CheckId),
    CONSTRAINT FK_VE_ResponseHistory_Legacy FOREIGN KEY(LegacyResultSeq)
        REFERENCES dbo.QA_OPENDATA_STAT_AUDIT_RESULT(RPT_SEQ),
    CONSTRAINT CK_VE_ResponseHistory_Kind CHECK(
        (EventKind='RESPONDED' AND LegacyResultSeq IS NOT NULL)
        OR (EventKind='WITHDRAWN' AND LegacyResultSeq IS NULL)),
    CONSTRAINT CK_VE_ResponseHistory_Revision CHECK(ResponseRevision>0 AND LEN(DataRevision)>0),
    CONSTRAINT CK_VE_ResponseHistory_Actor CHECK(LEN(ActorIssuer)>0 AND LEN(LegacyUserKey)>0
        AND ActorSubject<>'00000000-0000-0000-0000-000000000000')
);
CREATE UNIQUE INDEX UX_VE_ResponseHistory_LegacyResult
ON verification_ext.ResponseHistory(LegacyResultSeq) WHERE LegacyResultSeq IS NOT NULL;
GO
ALTER TABLE verification_ext.CheckCurrent ADD CONSTRAINT FK_VE_CheckCurrent_CurrentHistory
FOREIGN KEY(PeriodId,SchoolId,CheckId,CurrentHistoryRevision,CurrentResultSeq)
REFERENCES verification_ext.ResponseHistory(
    PeriodId,SchoolId,CheckId,ResponseRevision,LegacyResultSeq);
GO
CREATE TRIGGER verification_ext.TR_VE_ResponseHistory_Immutable
ON verification_ext.ResponseHistory AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    THROW 51065,'Response history is immutable',1;
END;
