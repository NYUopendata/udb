-- Preserve prior assignments and evidence. Absence of current pointers means unknown, never zero/no-submission.
CREATE TABLE verification.SchoolApplicabilityRevision (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ApplicabilityRevision bigint NOT NULL,
    ExpectedReportCount int NOT NULL,
    EstablishedAtUtc datetime2(7) NOT NULL,
    SourceRevision nvarchar(max) NOT NULL,
    CONSTRAINT PK_SchoolApplicabilityRevision PRIMARY KEY(PeriodId,SchoolId,ApplicabilityRevision),
    CONSTRAINT FK_ApplicabilityRevision_School FOREIGN KEY(PeriodId,SchoolId) REFERENCES verification.SchoolVerification(PeriodId,SchoolId),
    CONSTRAINT CK_ApplicabilityRevision_Values CHECK(ApplicabilityRevision>0 AND ExpectedReportCount>=0 AND LEN(SourceRevision)>0)
);
CREATE TABLE verification.SchoolApplicabilityMember (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    ApplicabilityRevision bigint NOT NULL,
    CheckId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    CONSTRAINT PK_SchoolApplicabilityMember PRIMARY KEY(PeriodId,SchoolId,ApplicabilityRevision,CheckId),
    CONSTRAINT FK_ApplicabilityMember_Revision FOREIGN KEY(PeriodId,SchoolId,ApplicabilityRevision)
        REFERENCES verification.SchoolApplicabilityRevision(PeriodId,SchoolId,ApplicabilityRevision),
    CONSTRAINT FK_ApplicabilityMember_Check FOREIGN KEY(PeriodId,SchoolId,CheckId)
        REFERENCES verification.ReportCheck(PeriodId,SchoolId,CheckId)
);
CREATE TABLE verification.SchoolSignatureEvidence (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    EvidenceId uniqueidentifier NOT NULL,
    ObservedRequirementRevision bigint NOT NULL,
    SubmittedRequirementRevision bigint NULL,
    SubmissionReference nvarchar(max) NULL,
    VerifiedAtUtc datetime2(7) NOT NULL,
    SourceRevision nvarchar(max) NOT NULL,
    CONSTRAINT PK_SchoolSignatureEvidence PRIMARY KEY(PeriodId,SchoolId,EvidenceId),
    CONSTRAINT FK_SignatureEvidence_School FOREIGN KEY(PeriodId,SchoolId) REFERENCES verification.SchoolVerification(PeriodId,SchoolId),
    CONSTRAINT CK_SignatureEvidence_Identity CHECK(EvidenceId<>'00000000-0000-0000-0000-000000000000' AND ObservedRequirementRevision>0 AND LEN(SourceRevision)>0),
    CONSTRAINT CK_SignatureEvidence_Submission CHECK(
        (SubmittedRequirementRevision IS NULL AND SubmissionReference IS NULL) OR
        (SubmittedRequirementRevision IS NOT NULL AND SubmittedRequirementRevision>0 AND SubmittedRequirementRevision<=ObservedRequirementRevision
            AND SubmissionReference IS NOT NULL AND LEN(SubmissionReference)>0))
);
ALTER TABLE verification.SchoolVerification ADD CurrentApplicabilityRevision bigint NULL, CurrentSignatureEvidenceId uniqueidentifier NULL;
ALTER TABLE verification.SchoolVerification ADD CONSTRAINT FK_School_CurrentApplicability
    FOREIGN KEY(PeriodId,SchoolId,CurrentApplicabilityRevision) REFERENCES verification.SchoolApplicabilityRevision(PeriodId,SchoolId,ApplicabilityRevision);
ALTER TABLE verification.SchoolVerification ADD CONSTRAINT FK_School_CurrentSignatureEvidence
    FOREIGN KEY(PeriodId,SchoolId,CurrentSignatureEvidenceId) REFERENCES verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId);
