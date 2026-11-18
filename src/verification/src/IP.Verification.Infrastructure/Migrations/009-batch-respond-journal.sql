-- Isolated SQL Server 2022 candidate. No adoption/backfill of legacy operations.
-- Request/result JSON object shape is checked here; semantic hashes and complete item coverage
-- are verified by the repository under the operation's exclusive transaction boundary.
CREATE TABLE verification.BatchRespondOperation (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    OperationId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    FormatVersion int NOT NULL CONSTRAINT DF_BatchOperation_Format DEFAULT 1,
    Revision bigint NOT NULL CONSTRAINT DF_BatchOperation_Revision DEFAULT 1,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    LegacyUserKey nvarchar(max) NOT NULL,
    RequestId uniqueidentifier NULL,
    RequestKeyHash binary(32) NULL,
    RequestIdExpiresAtUtc datetime2(7) NULL,
    PayloadHash binary(32) NOT NULL,
    RequestJson nvarchar(max) NOT NULL,
    TotalCount int NOT NULL,
    State varchar(16) COLLATE Latin1_General_100_BIN2 NOT NULL CONSTRAINT DF_BatchOperation_State DEFAULT 'RUNNING',
    ErrorJson nvarchar(max) NULL,
    CreatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_BatchOperation_Created DEFAULT SYSUTCDATETIME(),
    CompletedAtUtc datetime2(7) NULL,
    RetainUntilUtc datetime2(7) NULL,
    CONSTRAINT PK_BatchRespondOperation PRIMARY KEY(PeriodId,SchoolId,OperationId),
    CONSTRAINT FK_BatchOperation_School FOREIGN KEY(PeriodId,SchoolId) REFERENCES verification.SchoolVerification(PeriodId,SchoolId),
    CONSTRAINT CK_BatchOperation_Id CHECK(OperationId NOT LIKE '%[^a-z0-9-]%' AND OperationId LIKE '[a-z0-9]%' AND OperationId LIKE '%[a-z0-9]' AND DATALENGTH(OperationId)=LEN(OperationId)),
    CONSTRAINT CK_BatchOperation_Version CHECK(FormatVersion=1 AND Revision>0 AND TotalCount>0),
    CONSTRAINT CK_BatchOperation_Actor CHECK(LEN(ActorIssuer)>0 AND LEN(LegacyUserKey)>0 AND ActorSubject<>'00000000-0000-0000-0000-000000000000'),
    CONSTRAINT CK_BatchOperation_Request CHECK(
        (RequestId IS NULL AND RequestKeyHash IS NULL AND RequestIdExpiresAtUtc IS NULL) OR
        (RequestId IS NOT NULL AND RequestKeyHash IS NOT NULL AND RequestIdExpiresAtUtc IS NOT NULL
            AND SUBSTRING(CONVERT(char(36),RequestId),15,1)='4' AND SUBSTRING(CONVERT(char(36),RequestId),20,1) IN ('8','9','a','b')
            AND RequestIdExpiresAtUtc>CreatedAtUtc)),
    CONSTRAINT CK_BatchOperation_Json CHECK(ISJSON(RequestJson,OBJECT)=1 AND (ErrorJson IS NULL OR ISJSON(ErrorJson,OBJECT)=1)),
    CONSTRAINT CK_BatchOperation_State CHECK(
        (State='RUNNING' AND CompletedAtUtc IS NULL AND ErrorJson IS NULL) OR
        (State='COMPLETED' AND CompletedAtUtc IS NOT NULL AND CompletedAtUtc>=CreatedAtUtc AND ErrorJson IS NULL) OR
        (State='FAILED' AND CompletedAtUtc IS NOT NULL AND CompletedAtUtc>=CreatedAtUtc AND ErrorJson IS NOT NULL)),
    -- NULL means no deletion deadline established. A running operation cannot become cleanup-eligible.
    CONSTRAINT CK_BatchOperation_Retention CHECK(RetainUntilUtc IS NULL OR
        (CompletedAtUtc IS NOT NULL AND RetainUntilUtc>=CompletedAtUtc
            AND (RequestIdExpiresAtUtc IS NULL OR RetainUntilUtc>=RequestIdExpiresAtUtc)))
);
CREATE UNIQUE INDEX UX_BatchOperation_RequestKey ON verification.BatchRespondOperation(RequestKeyHash) WHERE RequestKeyHash IS NOT NULL;

CREATE TABLE verification.BatchRespondItem (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    OperationId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ItemIndex int NOT NULL,
    CheckId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    State varchar(16) COLLATE Latin1_General_100_BIN2 NOT NULL CONSTRAINT DF_BatchItem_State DEFAULT 'PENDING',
    AttemptId uniqueidentifier NULL,
    SuccessJson nvarchar(max) NULL,
    FailureCode varchar(32) COLLATE Latin1_General_100_BIN2 NULL,
    CompletedAtUtc datetime2(7) NULL,
    CONSTRAINT PK_BatchRespondItem PRIMARY KEY(PeriodId,SchoolId,OperationId,ItemIndex),
    CONSTRAINT UQ_BatchItem_Check UNIQUE(PeriodId,SchoolId,OperationId,CheckId),
    CONSTRAINT FK_BatchItem_Operation FOREIGN KEY(PeriodId,SchoolId,OperationId) REFERENCES verification.BatchRespondOperation(PeriodId,SchoolId,OperationId),
    -- No ReportCheck FK: a valid accepted target may not exist and still needs a durable NOT_FOUND result.
    CONSTRAINT CK_BatchItem_Index CHECK(ItemIndex>=0),
    CONSTRAINT CK_BatchItem_CheckId CHECK(CheckId NOT LIKE '%[^a-z0-9-]%' AND CheckId LIKE '[a-z0-9]%' AND CheckId LIKE '%[a-z0-9]' AND DATALENGTH(CheckId)=LEN(CheckId)),
    CONSTRAINT CK_BatchItem_Json CHECK(SuccessJson IS NULL OR ISJSON(SuccessJson,OBJECT)=1),
    CONSTRAINT CK_BatchItem_Failure CHECK(FailureCode IS NULL OR FailureCode IN
        ('INVALID_REQUEST','DENIED','ACCESS_UNAVAILABLE','NOT_FOUND','DATA_UNAVAILABLE','VERSION_CONFLICT','DATA_REVISION_CONFLICT',
         'REQUEST_ID_REUSED','PERIOD_NOT_OPEN','PERIOD_CLOSED','REPORT_CLOSED','POST_UPLOAD_POLICY_REQUIRED','STORAGE_ROLLED_BACK')),
    CONSTRAINT CK_BatchItem_State CHECK(
        (State='PENDING' AND AttemptId IS NULL AND SuccessJson IS NULL AND FailureCode IS NULL AND CompletedAtUtc IS NULL) OR
        (State='RUNNING' AND AttemptId IS NOT NULL AND AttemptId<>'00000000-0000-0000-0000-000000000000' AND SuccessJson IS NULL AND FailureCode IS NULL AND CompletedAtUtc IS NULL) OR
        (State='SUCCEEDED' AND AttemptId IS NULL AND SuccessJson IS NOT NULL AND FailureCode IS NULL AND CompletedAtUtc IS NOT NULL) OR
        (State='FAILED' AND AttemptId IS NULL AND SuccessJson IS NULL AND FailureCode IS NOT NULL AND CompletedAtUtc IS NOT NULL))
);
CREATE UNIQUE INDEX UX_BatchItem_Attempt ON verification.BatchRespondItem(PeriodId,SchoolId,OperationId,AttemptId) WHERE AttemptId IS NOT NULL;
