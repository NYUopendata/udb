-- Candidate first-stage foundation. Applied transactionally only by the guarded .NET migrator.
CREATE TABLE verification.SchemaMigration (
    Version int NOT NULL CONSTRAINT PK_SchemaMigration PRIMARY KEY,
    ScriptHash char(64) NOT NULL,
    SchemaHash char(64) NOT NULL,
    AppliedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_SchemaMigration_Time DEFAULT SYSUTCDATETIME()
);
CREATE TABLE verification.SchoolVerification (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    RequirementRevision bigint NOT NULL CONSTRAINT DF_School_Revision DEFAULT 1,
    Version rowversion NOT NULL,
    CONSTRAINT PK_SchoolVerification PRIMARY KEY(PeriodId,SchoolId),
    CONSTRAINT CK_School_Revision CHECK(RequirementRevision > 0),
    CONSTRAINT CK_School_PeriodId CHECK(PeriodId NOT LIKE '%[^a-z0-9-]%' AND PeriodId LIKE '[a-z0-9]%' AND PeriodId LIKE '%[a-z0-9]'),
    CONSTRAINT CK_School_SchoolId CHECK(SchoolId NOT LIKE '%[^a-z0-9-]%' AND SchoolId LIKE '[a-z0-9]%' AND SchoolId LIKE '%[a-z0-9]')
);
CREATE TABLE verification.ReportCheck (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    CheckId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ReportId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    DataRevision nvarchar(max) NOT NULL,
    ResponseRevision bigint NOT NULL CONSTRAINT DF_Check_ResponseRevision DEFAULT 0,
    CurrentResponseRevision bigint NULL,
    State varchar(16) COLLATE Latin1_General_100_BIN2 NOT NULL CONSTRAINT DF_Check_State DEFAULT 'PENDING',
    Version rowversion NOT NULL,
    CONSTRAINT PK_ReportCheck PRIMARY KEY(PeriodId,SchoolId,CheckId),
    CONSTRAINT UQ_Check_Report UNIQUE(PeriodId,SchoolId,ReportId),
    CONSTRAINT FK_Check_School FOREIGN KEY(PeriodId,SchoolId) REFERENCES verification.SchoolVerification(PeriodId,SchoolId),
    CONSTRAINT CK_Check_Id CHECK(CheckId NOT LIKE '%[^a-z0-9-]%' AND CheckId LIKE '[a-z0-9]%' AND CheckId LIKE '%[a-z0-9]'),
    CONSTRAINT CK_Check_Report CHECK(ReportId NOT LIKE '%[^a-z0-9-]%' AND ReportId LIKE '[a-z0-9]%' AND ReportId LIKE '%[a-z0-9]'),
    CONSTRAINT CK_Check_DataRevision CHECK(LEN(DataRevision)>0),
    CONSTRAINT CK_Check_ResponseRevision CHECK(ResponseRevision>=0),
    CONSTRAINT CK_Check_State CHECK(
        (State='PENDING' AND CurrentResponseRevision IS NULL) OR
        (State='COMPLETED' AND CurrentResponseRevision IS NOT NULL AND CurrentResponseRevision=ResponseRevision AND ResponseRevision>0))
);
CREATE TABLE verification.CheckResponseHistory (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    CheckId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ResponseRevision bigint NOT NULL,
    DataRevision nvarchar(max) NOT NULL,
    Comment nvarchar(max) NOT NULL,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    LegacyUserKey nvarchar(max) NOT NULL,
    RecordedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_History_Time DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_CheckResponseHistory PRIMARY KEY(PeriodId,SchoolId,CheckId,ResponseRevision),
    CONSTRAINT FK_History_Check FOREIGN KEY(PeriodId,SchoolId,CheckId) REFERENCES verification.ReportCheck(PeriodId,SchoolId,CheckId),
    CONSTRAINT CK_History_Revision CHECK(ResponseRevision>0 AND LEN(DataRevision)>0),
    CONSTRAINT CK_History_Actor CHECK(LEN(ActorIssuer)>0 AND LEN(LegacyUserKey)>0 AND ActorSubject<>'00000000-0000-0000-0000-000000000000')
);
ALTER TABLE verification.ReportCheck ADD CONSTRAINT FK_Check_CurrentResponse
    FOREIGN KEY(PeriodId,SchoolId,CheckId,CurrentResponseRevision)
    REFERENCES verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision);
CREATE TABLE verification.AuditEvent (
    AuditId uniqueidentifier NOT NULL CONSTRAINT PK_AuditEvent PRIMARY KEY,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    LegacyUserKey nvarchar(max) NOT NULL,
    Operation varchar(64) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ResourceName varchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    BeforeVersion binary(8) NULL,
    AfterVersion binary(8) NOT NULL,
    Reason nvarchar(max) NULL,
    RequestId uniqueidentifier NOT NULL,
    OccurredAtUtc datetime2(7) NOT NULL CONSTRAINT DF_Audit_Time DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_Audit_Identity CHECK(LEN(ActorIssuer)>0 AND LEN(LegacyUserKey)>0 AND ActorSubject<>'00000000-0000-0000-0000-000000000000'),
    CONSTRAINT CK_Audit_Operation CHECK(LEN(Operation)>0 AND LEN(ResourceName)>0 AND RequestId<>'00000000-0000-0000-0000-000000000000')
);
CREATE TABLE verification.IdempotencyRecord (
    KeyHash binary(32) NOT NULL CONSTRAINT PK_IdempotencyRecord PRIMARY KEY,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    Operation varchar(64) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ResourceName varchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    RequestId uniqueidentifier NOT NULL,
    PayloadHash binary(32) NOT NULL,
    ResponseJson nvarchar(max) NOT NULL,
    CreatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_Idempotency_Time DEFAULT SYSUTCDATETIME(),
    ExpiresAtUtc datetime2(7) NOT NULL,
    CONSTRAINT CK_Idempotency_Identity CHECK(LEN(ActorIssuer)>0 AND ActorSubject<>'00000000-0000-0000-0000-000000000000'),
    CONSTRAINT CK_Idempotency_Operation CHECK(LEN(Operation)>0 AND LEN(ResourceName)>0 AND RequestId<>'00000000-0000-0000-0000-000000000000'),
    CONSTRAINT CK_Idempotency_Json CHECK(ISJSON(ResponseJson)=1),
    CONSTRAINT CK_Idempotency_Expiry CHECK(ExpiresAtUtc>CreatedAtUtc)
);
