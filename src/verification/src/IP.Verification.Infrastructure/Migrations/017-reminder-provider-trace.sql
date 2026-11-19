-- Notification v2 permits a 320-character Message-ID and returns request/trace IDs.
-- Preserve existing attempt rows and migration 014's original script hash.
ALTER TABLE verification.ReminderAttempt DROP CONSTRAINT CK_ReminderAttempt_State;

ALTER TABLE verification.ReminderAttempt
    ALTER COLUMN ProviderReceiptId nvarchar(320) COLLATE Latin1_General_100_BIN2 NULL;

ALTER TABLE verification.ReminderAttempt ADD
    ProviderRequestId uniqueidentifier NULL,
    ProviderTraceId nvarchar(200) COLLATE Latin1_General_100_BIN2 NULL;

-- Dynamic SQL compiles this constraint after ADD has materialized the new columns.
EXEC(N'ALTER TABLE verification.ReminderAttempt ADD CONSTRAINT CK_ReminderAttempt_State CHECK(
    (State=''DISPATCHING'' AND FinishedAtUtc IS NULL AND AcceptedAtUtc IS NULL
        AND ErrorCode IS NULL AND ProviderReceiptId IS NULL
        AND ProviderRequestId IS NULL AND ProviderTraceId IS NULL)
    OR
    (State=''ACCEPTED'' AND FinishedAtUtc>=StartedAtUtc
        AND AcceptedAtUtc BETWEEN StartedAtUtc AND FinishedAtUtc AND ErrorCode IS NULL)
    OR
    (State IN (''FAILED'',''UNKNOWN'') AND FinishedAtUtc>=StartedAtUtc
        AND AcceptedAtUtc IS NULL AND ErrorCode IS NOT NULL AND LEN(ErrorCode)>0)
)');
