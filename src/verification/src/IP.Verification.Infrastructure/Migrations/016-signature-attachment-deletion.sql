-- Durable intent: invalidate the current signature in the same transaction as this row.
-- External blob removal follows commit and can be retried from rows with ContentDeletedAtUtc IS NULL.
CREATE TABLE verification.SignatureAttachmentDeletion (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    DeletionId uniqueidentifier NOT NULL,
    SubmissionId uniqueidentifier NOT NULL,
    AttachmentId uniqueidentifier NOT NULL,
    PreviousEvidenceId uniqueidentifier NOT NULL,
    PendingEvidenceId uniqueidentifier NOT NULL,
    RequirementRevision bigint NOT NULL,
    FileSizeBytes int NOT NULL,
    FileSha256 char(64) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    LegacyUserKey nvarchar(max) NOT NULL,
    RequestKey binary(32) NOT NULL,
    RequestId uniqueidentifier NOT NULL,
    CreatedAtUtc datetime2(7) NOT NULL,
    ContentDeletedAtUtc datetime2(7) NULL,
    CONSTRAINT PK_SignatureAttachmentDeletion PRIMARY KEY(PeriodId,SchoolId,DeletionId),
    CONSTRAINT UQ_SignatureAttachmentDeletion_File UNIQUE(PeriodId,SchoolId,SubmissionId,AttachmentId),
    CONSTRAINT UQ_SignatureAttachmentDeletion_Request UNIQUE(RequestKey),
    CONSTRAINT UQ_SignatureAttachmentDeletion_Evidence UNIQUE(PeriodId,SchoolId,PendingEvidenceId),
    CONSTRAINT FK_SignatureAttachmentDeletion_Submission FOREIGN KEY(PeriodId,SchoolId,SubmissionId)
        REFERENCES verification.SignatureSubmission(PeriodId,SchoolId,SubmissionId),
    CONSTRAINT FK_SignatureAttachmentDeletion_Previous FOREIGN KEY(PeriodId,SchoolId,PreviousEvidenceId)
        REFERENCES verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId),
    CONSTRAINT FK_SignatureAttachmentDeletion_Pending FOREIGN KEY(PeriodId,SchoolId,PendingEvidenceId)
        REFERENCES verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId),
    CONSTRAINT CK_SignatureAttachmentDeletion_Identity CHECK(DeletionId<>'00000000-0000-0000-0000-000000000000'
        AND SubmissionId<>'00000000-0000-0000-0000-000000000000'
        AND AttachmentId<>'00000000-0000-0000-0000-000000000000'
        AND PendingEvidenceId<>PreviousEvidenceId AND RequirementRevision>0 AND FileSizeBytes>0
        AND LEN(FileSha256)=64 AND ActorSubject<>'00000000-0000-0000-0000-000000000000'
        AND LEN(ActorIssuer)>0 AND LEN(LegacyUserKey)>0 AND RequestId<>'00000000-0000-0000-0000-000000000000')
);
CREATE INDEX IX_SignatureAttachmentDeletion_Pending
    ON verification.SignatureAttachmentDeletion(ContentDeletedAtUtc,CreatedAtUtc);
