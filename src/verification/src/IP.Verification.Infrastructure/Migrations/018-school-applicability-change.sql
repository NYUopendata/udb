-- Provenance for a single-school applicability change. Immutable revisions and response history
-- remain in their existing tables; this row binds the transition, signature invalidation and audit.
CREATE TABLE verification.SchoolApplicabilityChange (
    ChangeId uniqueidentifier NOT NULL,
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    BeforeApplicabilityRevision bigint NOT NULL,
    AfterApplicabilityRevision bigint NOT NULL,
    BeforeRequirementRevision bigint NOT NULL,
    AfterRequirementRevision bigint NOT NULL,
    BeforeSchoolVersion binary(8) NOT NULL,
    AfterSchoolVersion binary(8) NOT NULL,
    PreviousEvidenceId uniqueidentifier NULL,
    PendingEvidenceId uniqueidentifier NULL,
    HasSubmittedAtChange bit NOT NULL,
    SourceRevision nvarchar(max) NOT NULL,
    SourceObservedAtUtc datetime2(7) NOT NULL,
    DesiredSetHash binary(32) NOT NULL,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    LegacyUserKey nvarchar(max) NOT NULL,
    Reason nvarchar(max) NOT NULL,
    RequestId uniqueidentifier NULL,
    AppliedAtUtc datetime2(7) NOT NULL,
    CONSTRAINT PK_SchoolApplicabilityChange PRIMARY KEY(ChangeId),
    CONSTRAINT UQ_SchoolApplicabilityChange_Revision UNIQUE(PeriodId,SchoolId,AfterApplicabilityRevision),
    CONSTRAINT FK_ApplicabilityChange_School FOREIGN KEY(PeriodId,SchoolId)
        REFERENCES verification.SchoolVerification(PeriodId,SchoolId),
    CONSTRAINT FK_ApplicabilityChange_Before FOREIGN KEY(PeriodId,SchoolId,BeforeApplicabilityRevision)
        REFERENCES verification.SchoolApplicabilityRevision(PeriodId,SchoolId,ApplicabilityRevision),
    CONSTRAINT FK_ApplicabilityChange_After FOREIGN KEY(PeriodId,SchoolId,AfterApplicabilityRevision)
        REFERENCES verification.SchoolApplicabilityRevision(PeriodId,SchoolId,ApplicabilityRevision),
    CONSTRAINT FK_ApplicabilityChange_PreviousEvidence FOREIGN KEY(PeriodId,SchoolId,PreviousEvidenceId)
        REFERENCES verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId),
    CONSTRAINT FK_ApplicabilityChange_PendingEvidence FOREIGN KEY(PeriodId,SchoolId,PendingEvidenceId)
        REFERENCES verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId),
    CONSTRAINT FK_ApplicabilityChange_Audit FOREIGN KEY(ChangeId)
        REFERENCES verification.AuditEvent(AuditId),
    CONSTRAINT CK_ApplicabilityChange_Revisions CHECK(
        BeforeApplicabilityRevision>0 AND AfterApplicabilityRevision=BeforeApplicabilityRevision+1
        AND BeforeRequirementRevision>0 AND AfterRequirementRevision=BeforeRequirementRevision+1
        AND BeforeSchoolVersion<>AfterSchoolVersion),
    CONSTRAINT CK_ApplicabilityChange_Evidence CHECK(
        (HasSubmittedAtChange=0 AND PendingEvidenceId IS NULL)
        OR (HasSubmittedAtChange=1 AND PreviousEvidenceId IS NOT NULL
            AND PendingEvidenceId IS NOT NULL AND PendingEvidenceId<>PreviousEvidenceId)),
    CONSTRAINT CK_ApplicabilityChange_Identity CHECK(
        ChangeId<>'00000000-0000-0000-0000-000000000000'
        AND ActorSubject<>'00000000-0000-0000-0000-000000000000'
        AND LEN(ActorIssuer)>0 AND LEN(LegacyUserKey)>0 AND LEN(Reason)>0
        AND LEN(SourceRevision)>0 AND SourceObservedAtUtc<=AppliedAtUtc)
);
