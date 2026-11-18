-- Add explicit policies without inventing a period or changing existing school completion data.
CREATE TABLE verification.VerificationStage (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    Stage varchar(6) COLLATE Latin1_General_100_BIN2 NOT NULL,
    OpenTimeUtc datetime2(7) NOT NULL,
    CloseTimeUtc datetime2(7) NOT NULL,
    Version rowversion NOT NULL,
    CONSTRAINT PK_VerificationStage PRIMARY KEY(PeriodId,Stage),
    CONSTRAINT CK_Stage_Period CHECK(PeriodId NOT LIKE '%[^a-z0-9-]%' AND PeriodId LIKE '[a-z0-9]%' AND PeriodId LIKE '%[a-z0-9]'),
    CONSTRAINT CK_Stage_Name CHECK(Stage IN ('first','second')),
    CONSTRAINT CK_Stage_Window CHECK(OpenTimeUtc<CloseTimeUtc)
);
CREATE TABLE verification.ReportConfig (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ConfigId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ReportId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    Stage varchar(6) COLLATE Latin1_General_100_BIN2 NOT NULL,
    State varchar(6) COLLATE Latin1_General_100_BIN2 NOT NULL CONSTRAINT DF_Config_State DEFAULT 'OPEN',
    ClosedAtUtc datetime2(7) NULL,
    Version rowversion NOT NULL,
    CONSTRAINT PK_ReportConfig PRIMARY KEY(PeriodId,ConfigId),
    CONSTRAINT UQ_Config_Report UNIQUE(PeriodId,Stage,ReportId),
    CONSTRAINT FK_Config_Stage FOREIGN KEY(PeriodId,Stage) REFERENCES verification.VerificationStage(PeriodId,Stage),
    CONSTRAINT CK_Config_Id CHECK(ConfigId NOT LIKE '%[^a-z0-9-]%' AND ConfigId LIKE '[a-z0-9]%' AND ConfigId LIKE '%[a-z0-9]'),
    CONSTRAINT CK_Config_Report CHECK(ReportId NOT LIKE '%[^a-z0-9-]%' AND ReportId LIKE '[a-z0-9]%' AND ReportId LIKE '%[a-z0-9]'),
    CONSTRAINT CK_Config_State CHECK((State='OPEN' AND ClosedAtUtc IS NULL) OR (State='CLOSED' AND ClosedAtUtc IS NOT NULL))
);
