-- Additive local feature migration (user ruling D4, 2026-11-24): keep the configuration catalog revision that a
-- FORM creation was checked against, on its FORM_LOG 'Add' row, for internal audit. Earlier rows keep NULL.
ALTER TABLE dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG ADD CATALOG_REVISION nvarchar(max) NULL;
GO
ALTER TABLE dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WITH CHECK ADD CONSTRAINT CK_QA_FORM_LOG_CATALOG_REVISION CHECK (
    CATALOG_REVISION IS NULL OR (TRX_MODE=N'Add' AND LEN(CATALOG_REVISION)>0)
);
