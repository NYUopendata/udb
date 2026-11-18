-- Existing rows have unknown creation metadata; do not manufacture history during upgrade.
ALTER TABLE verification.ReportConfig ADD
    DisplayOrder int NULL,
    CreatedAtUtc datetime2(7) NULL,
    CatalogRevision nvarchar(max) NULL;
-- Compile the constraint after ALTER ADD has made the columns visible.
EXEC(N'ALTER TABLE verification.ReportConfig ADD CONSTRAINT CK_Config_CreationMetadata CHECK(
    (DisplayOrder IS NULL AND CreatedAtUtc IS NULL AND CatalogRevision IS NULL) OR
    (DisplayOrder IS NOT NULL AND CreatedAtUtc IS NOT NULL AND CatalogRevision IS NOT NULL AND LEN(CatalogRevision)>0)
)');
