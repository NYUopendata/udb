-- Durable, source-neutral audit envelope. A future trusted adapter must prove the
-- source identity, batch content and visibility before any writer inserts these rows.
CREATE TABLE verification.SourceChangeReceipt (
    ReceiptId uniqueidentifier NOT NULL,
    SourceSystem nvarchar(128) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SourceBatchId nvarchar(256) COLLATE Latin1_General_100_BIN2 NOT NULL,
    PayloadHash binary(32) NOT NULL,
    SourceEvidenceHash binary(32) NOT NULL,
    ExpectedPairCount int NOT NULL,
    AppliedAtUtc datetime2(7) NOT NULL,
    CONSTRAINT PK_SourceChangeReceipt PRIMARY KEY(ReceiptId),
    CONSTRAINT UQ_SourceChangeReceipt_Batch UNIQUE(SourceSystem,SourceBatchId),
    CONSTRAINT CK_SourceChangeReceipt_Identity CHECK(ReceiptId<>'00000000-0000-0000-0000-000000000000'
        AND LEN(SourceSystem)>0 AND LEN(SourceBatchId)>0 AND ExpectedPairCount>0)
);

CREATE TABLE verification.SourceChangePair (
    ReceiptId uniqueidentifier NOT NULL,
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    CheckId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    PreviousDataRevision nvarchar(max) COLLATE Latin1_General_100_BIN2 NOT NULL,
    NewDataRevision nvarchar(max) COLLATE Latin1_General_100_BIN2 NOT NULL,
    BeforeCheckVersion binary(8) NOT NULL,
    AfterCheckVersion binary(8) NOT NULL,
    BeforeRequirementRevision bigint NOT NULL,
    AfterRequirementRevision bigint NOT NULL,
    CONSTRAINT PK_SourceChangePair PRIMARY KEY(ReceiptId,PeriodId,SchoolId,CheckId),
    CONSTRAINT FK_SourceChangePair_Receipt FOREIGN KEY(ReceiptId)
        REFERENCES verification.SourceChangeReceipt(ReceiptId),
    CONSTRAINT FK_SourceChangePair_Check FOREIGN KEY(PeriodId,SchoolId,CheckId)
        REFERENCES verification.ReportCheck(PeriodId,SchoolId,CheckId),
    CONSTRAINT CK_SourceChangePair_Versions CHECK(LEN(PreviousDataRevision)>0
        AND LEN(NewDataRevision)>0 AND PreviousDataRevision<>NewDataRevision
        AND BeforeCheckVersion<>AfterCheckVersion
        AND BeforeRequirementRevision>0 AND AfterRequirementRevision>BeforeRequirementRevision)
);
CREATE INDEX IX_SourceChangePair_Check ON verification.SourceChangePair(PeriodId,SchoolId,CheckId);
