-- LOCAL SANDBOX ONLY. Keep legacy rows authoritative; add transactional policy and journals.
CREATE TABLE verification_ext.StageWindow (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    Stage varchar(6) COLLATE Latin1_General_100_BIN2 NOT NULL,
    OpenTimeUtc datetime2(7) NOT NULL,
    CloseTimeUtc datetime2(7) NOT NULL,
    ClosedAtUtc datetime2(7) NULL,
    Version rowversion NOT NULL,
    CONSTRAINT PK_VE_StageWindow PRIMARY KEY(PeriodId,Stage),
    CONSTRAINT FK_VE_StageWindow_Period FOREIGN KEY(PeriodId)
        REFERENCES verification_ext.PeriodBinding(PeriodId),
    CONSTRAINT CK_VE_StageWindow_Stage CHECK(Stage IN ('first','second')),
    CONSTRAINT CK_VE_StageWindow_Times CHECK(OpenTimeUtc<CloseTimeUtc)
);
GO
CREATE TABLE verification_ext.SchoolState (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    RequirementRevision bigint NOT NULL CONSTRAINT DF_VE_SchoolState_Requirement DEFAULT 1,
    Version rowversion NOT NULL,
    CONSTRAINT PK_VE_SchoolState PRIMARY KEY(PeriodId,SchoolId),
    CONSTRAINT FK_VE_SchoolState_School FOREIGN KEY(PeriodId,SchoolId)
        REFERENCES verification_ext.SchoolBinding(PeriodId,SchoolId),
    CONSTRAINT CK_VE_SchoolState_Requirement CHECK(RequirementRevision>0)
);
GO
CREATE TABLE verification_ext.AuditEvent (
    AuditId uniqueidentifier NOT NULL CONSTRAINT PK_VE_AuditEvent PRIMARY KEY,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    LegacyUserKey nvarchar(12) NOT NULL,
    Operation varchar(64) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ResourceName varchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    BeforeVersion binary(8) NULL,
    AfterVersion binary(8) NULL,
    RequestId uniqueidentifier NOT NULL,
    OccurredAtUtc datetime2(7) NOT NULL CONSTRAINT DF_VE_AuditEvent_Time DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_VE_AuditEvent_Identity CHECK(LEN(ActorIssuer)>0 AND LEN(LegacyUserKey)>0
        AND ActorSubject<>'00000000-0000-0000-0000-000000000000'),
    CONSTRAINT CK_VE_AuditEvent_Operation CHECK(LEN(Operation)>0 AND LEN(ResourceName)>0
        AND RequestId<>'00000000-0000-0000-0000-000000000000')
);
GO
CREATE TRIGGER verification_ext.TR_VE_AuditEvent_Immutable
ON verification_ext.AuditEvent AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    THROW 51066,'Audit history is immutable',1;
END;
GO
CREATE TABLE verification_ext.IdempotencyRecord (
    KeyHash binary(32) NOT NULL CONSTRAINT PK_VE_IdempotencyRecord PRIMARY KEY,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    Operation varchar(64) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ResourceName varchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    RequestId uniqueidentifier NOT NULL,
    PayloadHash binary(32) NOT NULL,
    ResponseJson nvarchar(max) NOT NULL,
    CreatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_VE_Idempotency_Time DEFAULT SYSUTCDATETIME(),
    ExpiresAtUtc datetime2(7) NOT NULL,
    CONSTRAINT CK_VE_Idempotency_Identity CHECK(LEN(ActorIssuer)>0
        AND ActorSubject<>'00000000-0000-0000-0000-000000000000'),
    CONSTRAINT CK_VE_Idempotency_Request CHECK(LEN(Operation)>0 AND LEN(ResourceName)>0
        AND RequestId<>'00000000-0000-0000-0000-000000000000'),
    CONSTRAINT CK_VE_Idempotency_Json CHECK(ISJSON(ResponseJson)=1),
    CONSTRAINT CK_VE_Idempotency_Expiry CHECK(ExpiresAtUtc>CreatedAtUtc)
);
