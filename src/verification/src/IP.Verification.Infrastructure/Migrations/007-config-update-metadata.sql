-- Last-update time is unknown for historical rows. Do not backfill it or advance rowversion.
ALTER TABLE verification.ReportConfig ADD UpdatedAtUtc datetime2(7) NULL;
-- Display order is mutable independently of immutable creation provenance.
ALTER TABLE verification.ReportConfig DROP CONSTRAINT CK_Config_CreationMetadata;
ALTER TABLE verification.ReportConfig ADD CONSTRAINT CK_Config_CreationMetadata CHECK(
    (CreatedAtUtc IS NULL AND CatalogRevision IS NULL) OR
    (CreatedAtUtc IS NOT NULL AND CatalogRevision IS NOT NULL AND LEN(CatalogRevision)>0)
);
