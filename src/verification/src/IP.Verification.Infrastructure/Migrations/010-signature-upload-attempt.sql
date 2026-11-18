-- Immutable write-ahead manifests. These rows are NOT successful signature submissions.
CREATE TABLE verification.SignatureUploadAttempt (
    AttemptId uniqueidentifier NOT NULL,
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    FormatVersion int NOT NULL,
    ActorIssuer nvarchar(max) NOT NULL,
    ActorSubject uniqueidentifier NOT NULL,
    LegacyUserKey nvarchar(max) NOT NULL,
    RequirementRevision bigint NOT NULL,
    FileCount int NOT NULL,
    TotalBytes int NOT NULL,
    PayloadHash binary(32) NOT NULL,
    ManifestJson nvarchar(max) NOT NULL,
    CreatedAtUtc datetime2(7) NOT NULL,
    CONSTRAINT PK_SignatureUploadAttempt PRIMARY KEY(AttemptId),
    CONSTRAINT FK_SignatureUploadAttempt_School FOREIGN KEY(PeriodId,SchoolId)
        REFERENCES verification.SchoolVerification(PeriodId,SchoolId),
    CONSTRAINT CK_SignatureUploadAttempt_Identity CHECK(
        AttemptId<>'00000000-0000-0000-0000-000000000000' AND
        ActorSubject<>'00000000-0000-0000-0000-000000000000' AND
        LEN(ActorIssuer)>0 AND LEN(LegacyUserKey)>0 AND FormatVersion=1 AND RequirementRevision>0),
    CONSTRAINT CK_SignatureUploadAttempt_Limits CHECK(FileCount BETWEEN 1 AND 5 AND TotalBytes BETWEEN FileCount AND 4194394),
    CONSTRAINT CK_SignatureUploadAttempt_Manifest CHECK(ISJSON(ManifestJson,OBJECT)=1)
);
CREATE INDEX IX_SignatureUploadAttempt_School ON verification.SignatureUploadAttempt(PeriodId,SchoolId,CreatedAtUtc);
