-- LOCAL SANDBOX ONLY. Apply through legacy-enhanced.py extend; never run on the current database.
-- Existing dbo tables remain the record source. This schema binds canonical API names to exact legacy rows.
CREATE SCHEMA verification_ext;
GO
CREATE TABLE verification_ext.SchemaMigration (
    Version int NOT NULL CONSTRAINT PK_VE_SchemaMigration PRIMARY KEY,
    ScriptHash char(64) NOT NULL,
    SchemaHash char(64) NOT NULL,
    AppliedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_VE_SchemaMigration_Time DEFAULT SYSUTCDATETIME()
);
GO
-- The legacy PK alone is sufficient for identity, but the composite keys make scope immutable while bound.
CREATE UNIQUE INDEX UX_VE_LegacyPeriodScope ON dbo.SYS_B_PERIOD(RPT_SEQ, PERIOD_KEY);
CREATE UNIQUE INDEX UX_VE_LegacyFormScope ON dbo.QA_OPENDATA_STAT_AUDIT_FORM(RPT_SEQ, PERIOD_KEY, SECTION);
GO
CREATE TABLE verification_ext.PeriodBinding (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    LegacyPeriodSeq int NOT NULL,
    LegacyPeriodKey varchar(12) NOT NULL,
    CreatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_VE_PeriodBinding_Time DEFAULT SYSUTCDATETIME(),
    Version rowversion NOT NULL,
    CONSTRAINT PK_VE_PeriodBinding PRIMARY KEY(PeriodId),
    CONSTRAINT UQ_VE_PeriodBinding_LegacySeq UNIQUE(LegacyPeriodSeq),
    CONSTRAINT FK_VE_PeriodBinding_Legacy FOREIGN KEY(LegacyPeriodSeq,LegacyPeriodKey)
        REFERENCES dbo.SYS_B_PERIOD(RPT_SEQ,PERIOD_KEY),
    CONSTRAINT CK_VE_PeriodBinding_Name CHECK(PeriodId NOT LIKE '%[^a-z0-9-]%'
        AND PeriodId LIKE '[a-z0-9]%' AND PeriodId LIKE '%[a-z0-9]')
);
GO
CREATE TABLE verification_ext.ReportBinding (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ConfigId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ReportId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    Stage varchar(6) COLLATE Latin1_General_100_BIN2 NOT NULL,
    LegacyFormSeq int NOT NULL,
    LegacyPeriodKey nvarchar(12) NOT NULL,
    LegacySection nvarchar(12) NOT NULL,
    CreatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_VE_ReportBinding_Time DEFAULT SYSUTCDATETIME(),
    Version rowversion NOT NULL,
    CONSTRAINT PK_VE_ReportBinding PRIMARY KEY(PeriodId,ConfigId),
    CONSTRAINT UQ_VE_ReportBinding_LogicalReport UNIQUE(PeriodId,Stage,ReportId),
    CONSTRAINT UQ_VE_ReportBinding_LegacySeq UNIQUE(LegacyFormSeq),
    CONSTRAINT FK_VE_ReportBinding_Period FOREIGN KEY(PeriodId)
        REFERENCES verification_ext.PeriodBinding(PeriodId),
    CONSTRAINT FK_VE_ReportBinding_Legacy FOREIGN KEY(LegacyFormSeq,LegacyPeriodKey,LegacySection)
        REFERENCES dbo.QA_OPENDATA_STAT_AUDIT_FORM(RPT_SEQ,PERIOD_KEY,SECTION),
    CONSTRAINT CK_VE_ReportBinding_Stage CHECK(Stage IN ('first','second')),
    CONSTRAINT CK_VE_ReportBinding_Config CHECK(ConfigId NOT LIKE '%[^a-z0-9-]%'
        AND ConfigId LIKE '[a-z0-9]%' AND ConfigId LIKE '%[a-z0-9]'),
    CONSTRAINT CK_VE_ReportBinding_Report CHECK(ReportId NOT LIKE '%[^a-z0-9-]%'
        AND ReportId LIKE '[a-z0-9]%' AND ReportId LIKE '%[a-z0-9]')
);
GO
-- Reject a link to a form from another period or stage. The trigger touches only the new table.
CREATE TRIGGER verification_ext.TR_VE_ReportBinding_Scope
ON verification_ext.ReportBinding AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN verification_ext.PeriodBinding p ON p.PeriodId=i.PeriodId
        WHERE CONVERT(nvarchar(12),p.LegacyPeriodKey) COLLATE Latin1_General_100_BIN2
                <> i.LegacyPeriodKey COLLATE Latin1_General_100_BIN2
           OR i.LegacySection COLLATE Latin1_General_100_BIN2
                <> (CASE i.Stage WHEN 'first' THEN N'First' ELSE N'Second' END) COLLATE Latin1_General_100_BIN2
    ) THROW 51061,'Legacy form does not belong to the bound period and stage',1;
END;
