-- Immutable creation, with an optional later consumption fact. End time is read from
-- the current First stage, so a legal schedule adjustment changes the effective deadline.
CREATE TABLE verification.UnlockGrant (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    GrantId uniqueidentifier NOT NULL,
    Stage varchar(6) COLLATE Latin1_General_100_BIN2 NOT NULL,
    Scope varchar(16) COLLATE Latin1_General_100_BIN2 NOT NULL,
    CheckId varchar(63) COLLATE Latin1_General_100_BIN2 NULL,
    Reason nvarchar(max) NOT NULL,
    CreatedRequirementRevision bigint NOT NULL,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    LegacyUserKey nvarchar(max) NOT NULL,
    CreatedAtUtc datetime2(7) NOT NULL,
    ConsumedSubmissionId uniqueidentifier NULL,
    ConsumedAtUtc datetime2(7) NULL,
    Version rowversion NOT NULL,
    CONSTRAINT PK_UnlockGrant PRIMARY KEY(PeriodId,SchoolId,GrantId),
    CONSTRAINT FK_UnlockGrant_Stage FOREIGN KEY(PeriodId,Stage) REFERENCES verification.VerificationStage(PeriodId,Stage),
    CONSTRAINT FK_UnlockGrant_School FOREIGN KEY(PeriodId,SchoolId) REFERENCES verification.SchoolVerification(PeriodId,SchoolId),
    CONSTRAINT FK_UnlockGrant_Check FOREIGN KEY(PeriodId,SchoolId,CheckId) REFERENCES verification.ReportCheck(PeriodId,SchoolId,CheckId),
    CONSTRAINT FK_UnlockGrant_Consumption FOREIGN KEY(PeriodId,SchoolId,ConsumedSubmissionId)
        REFERENCES verification.SignatureSubmission(PeriodId,SchoolId,SubmissionId),
    CONSTRAINT CK_UnlockGrant_Scope CHECK(Stage='first' AND
        ((Scope='SCHOOL_PERIOD' AND CheckId IS NULL) OR (Scope='REPORT_CHECK' AND CheckId IS NOT NULL))),
    CONSTRAINT CK_UnlockGrant_Identity CHECK(GrantId<>'00000000-0000-0000-0000-000000000000'
        AND CreatedRequirementRevision>0 AND LEN(Reason)>0 AND LEN(ActorIssuer)>0
        AND ActorSubject<>'00000000-0000-0000-0000-000000000000' AND LEN(LegacyUserKey)>0),
    CONSTRAINT CK_UnlockGrant_Consumption CHECK(
        (ConsumedSubmissionId IS NULL AND ConsumedAtUtc IS NULL) OR
        (ConsumedSubmissionId IS NOT NULL AND ConsumedAtUtc IS NOT NULL AND ConsumedAtUtc>=CreatedAtUtc))
);
CREATE INDEX IX_UnlockGrant_SchoolActive ON verification.UnlockGrant(PeriodId,SchoolId,ConsumedSubmissionId);
