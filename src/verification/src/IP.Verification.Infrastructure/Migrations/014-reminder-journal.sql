-- Isolated reminder ledger. It records intent and attempts; no mail is sent by this schema.
-- Recipient/content snapshots are opaque objects until the approved Q07 resolver supplies them.
CREATE TABLE verification.ReminderRequest (
    ReminderId uniqueidentifier NOT NULL,
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    RequestId uniqueidentifier NOT NULL,
    ActorIssuer nvarchar(128) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    ProgressETag nvarchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    RequirementRevision bigint NOT NULL,
    Reason varchar(32) COLLATE Latin1_General_100_BIN2 NOT NULL,
    OutstandingCheckCount int NOT NULL,
    RecipientSnapshotJson nvarchar(max) NULL,
    ContentSnapshotJson nvarchar(max) NULL,
    IntentState varchar(16) COLLATE Latin1_General_100_BIN2 NOT NULL,
    CreatedAtUtc datetime2(7) NOT NULL,
    Version rowversion NOT NULL,
    CONSTRAINT PK_ReminderRequest PRIMARY KEY(ReminderId),
    CONSTRAINT FK_ReminderRequest_School FOREIGN KEY(PeriodId,SchoolId)
        REFERENCES verification.SchoolVerification(PeriodId,SchoolId),
    CONSTRAINT UQ_ReminderRequest_Idempotency UNIQUE(ActorIssuer,ActorSubject,PeriodId,SchoolId,RequestId),
    CONSTRAINT CK_ReminderRequest_Identity CHECK(
        ReminderId<>'00000000-0000-0000-0000-000000000000'
        AND RequestId<>'00000000-0000-0000-0000-000000000000'
        AND ActorSubject<>'00000000-0000-0000-0000-000000000000'
        AND LEN(ActorIssuer)>0 AND LEN(ProgressETag)>0 AND RequirementRevision>0),
    CONSTRAINT CK_ReminderRequest_Intent CHECK(
        (IntentState='SKIPPED' AND Reason='SKIPPED' AND OutstandingCheckCount=0
            AND RecipientSnapshotJson IS NULL AND ContentSnapshotJson IS NULL)
        OR
        (IntentState='QUEUED' AND
            ((Reason='OUTSTANDING_CHECKS' AND OutstandingCheckCount>0)
                OR (Reason='AWAITING_SIGNATURE' AND OutstandingCheckCount=0))
            AND RecipientSnapshotJson IS NOT NULL AND ContentSnapshotJson IS NOT NULL
            AND ISJSON(RecipientSnapshotJson,OBJECT)=1 AND ISJSON(ContentSnapshotJson,OBJECT)=1))
);
CREATE INDEX IX_ReminderRequest_School ON verification.ReminderRequest(PeriodId,SchoolId,CreatedAtUtc);

-- An attempt's outcome is distinct from intent creation and from recipient delivery.
CREATE TABLE verification.ReminderAttempt (
    AttemptId uniqueidentifier NOT NULL,
    ReminderId uniqueidentifier NOT NULL,
    AttemptOrdinal int NOT NULL,
    State varchar(16) COLLATE Latin1_General_100_BIN2 NOT NULL,
    StartedAtUtc datetime2(7) NOT NULL,
    FinishedAtUtc datetime2(7) NULL,
    AcceptedAtUtc datetime2(7) NULL,
    ErrorCode varchar(128) COLLATE Latin1_General_100_BIN2 NULL,
    ProviderReceiptId nvarchar(256) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT PK_ReminderAttempt PRIMARY KEY(AttemptId),
    CONSTRAINT UQ_ReminderAttempt_Ordinal UNIQUE(ReminderId,AttemptOrdinal),
    CONSTRAINT FK_ReminderAttempt_Request FOREIGN KEY(ReminderId)
        REFERENCES verification.ReminderRequest(ReminderId),
    CONSTRAINT CK_ReminderAttempt_Identity CHECK(
        AttemptId<>'00000000-0000-0000-0000-000000000000' AND AttemptOrdinal>0),
    CONSTRAINT CK_ReminderAttempt_State CHECK(
        (State='DISPATCHING' AND FinishedAtUtc IS NULL AND AcceptedAtUtc IS NULL
            AND ErrorCode IS NULL AND ProviderReceiptId IS NULL)
        OR
        (State='ACCEPTED' AND FinishedAtUtc>=StartedAtUtc
            AND AcceptedAtUtc BETWEEN StartedAtUtc AND FinishedAtUtc AND ErrorCode IS NULL)
        OR
        (State IN ('FAILED','UNKNOWN') AND FinishedAtUtc>=StartedAtUtc
            AND AcceptedAtUtc IS NULL AND ErrorCode IS NOT NULL AND LEN(ErrorCode)>0))
);
CREATE UNIQUE INDEX UX_ReminderAttempt_Active ON verification.ReminderAttempt(ReminderId) WHERE State='DISPATCHING';
