-- Preserve unknown metadata for stages created before the managed initial-creation use case.
ALTER TABLE verification.VerificationStage ADD
    CreatedAtUtc datetime2(7) NULL,
    CatalogRevision nvarchar(max) NULL;
EXEC(N'ALTER TABLE verification.VerificationStage ADD CONSTRAINT CK_Stage_CreationMetadata CHECK(
    (CreatedAtUtc IS NULL AND CatalogRevision IS NULL) OR
    (CreatedAtUtc IS NOT NULL AND CatalogRevision IS NOT NULL AND LEN(CatalogRevision)>0)
)');
