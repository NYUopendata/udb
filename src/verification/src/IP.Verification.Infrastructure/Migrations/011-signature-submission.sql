-- Native immutable submission receipt. Imported evidence does not become a native submission automatically.
CREATE TABLE verification.SignatureSubmission (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SubmissionId uniqueidentifier NOT NULL,
    AttemptId uniqueidentifier NOT NULL,
    FormatVersion int NOT NULL,
    RequirementRevision bigint NOT NULL,
    SummaryEtag nvarchar(max) NOT NULL,
    ManifestHash binary(32) NOT NULL,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    LegacyUserKey nvarchar(max) NOT NULL,
    CreatedAtUtc datetime2(7) NOT NULL,
    SchoolVersion binary(8) NOT NULL,
    CONSTRAINT PK_SignatureSubmission PRIMARY KEY(PeriodId,SchoolId,SubmissionId),
    CONSTRAINT UQ_SignatureSubmission_Attempt UNIQUE(AttemptId),
    CONSTRAINT UQ_SignatureSubmission_Requirement UNIQUE(PeriodId,SchoolId,RequirementRevision),
    CONSTRAINT FK_SignatureSubmission_Attempt FOREIGN KEY(AttemptId) REFERENCES verification.SignatureUploadAttempt(AttemptId),
    CONSTRAINT FK_SignatureSubmission_Evidence FOREIGN KEY(PeriodId,SchoolId,SubmissionId)
        REFERENCES verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId),
    CONSTRAINT CK_SignatureSubmission_Identity CHECK(SubmissionId<>'00000000-0000-0000-0000-000000000000'
        AND FormatVersion=1 AND RequirementRevision>0 AND LEN(SummaryEtag)>0 AND LEN(ActorIssuer)>0
        AND ActorSubject<>'00000000-0000-0000-0000-000000000000' AND LEN(LegacyUserKey)>0)
);
