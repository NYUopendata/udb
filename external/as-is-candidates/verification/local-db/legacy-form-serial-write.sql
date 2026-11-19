-- Candidate FORM configuration update for the migrated API. Execute inside the
-- same transaction as audit/idempotency; parameters are supplied by the caller.
-- This is an isolated SQL contract, not an installed procedure or live-DB patch.
UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM
SET QA_OPENDATA_STAT_SERIAL_KEY = QA_OPENDATA_STAT_SERIAL_KEY + 1,
    CHECK_STATUS = @status,
    COMMENT = @comment,
    TRX_DATE = @localDate,
    TRX_USER_KEY = @userKey,
    TRX_USER_SERIAL_KEY = @userSerial
OUTPUT INSERTED.QA_OPENDATA_STAT_SERIAL_KEY, INSERTED.ROW_VERSION
WHERE QA_OPENDATA_STAT_KEY = @formKey
  AND ROW_VERSION = @expectedVersion
  AND QA_OPENDATA_STAT_SERIAL_KEY < 2147483647
  AND ACTIVE = N'Y'
  AND (CHECK_STATUS IS NULL OR CHECK_STATUS <> @status
       OR COMMENT IS NULL OR COMMENT <> @comment);
