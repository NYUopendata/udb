-- Additive local feature migration: school check Respond/Withdraw audit and replay facts on the existing
-- RESULT_LOG history. Legacy and pre-feature rows keep these columns NULL; nothing is backfilled or guessed.
-- Receipts are rebuilt from the immutable log row inside the retention window, as FORM_LOG creation receipts are.
ALTER TABLE dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG ADD
    REQUEST_ID uniqueidentifier NULL,
    BEFORE_VERSION binary(8) NULL,
    AFTER_VERSION binary(8) NULL,
    REQUIREMENT_REVISION bigint NULL;
GO
ALTER TABLE dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG WITH CHECK ADD CONSTRAINT CK_QA_RESULT_LOG_MUTATION CHECK (
    (REQUEST_ID IS NULL AND BEFORE_VERSION IS NULL AND AFTER_VERSION IS NULL AND REQUIREMENT_REVISION IS NULL)
    OR
    (EVENT_TYPE IS NOT NULL AND BEFORE_VERSION IS NOT NULL AND AFTER_VERSION IS NOT NULL
     AND BEFORE_VERSION<>AFTER_VERSION AND REQUIREMENT_REVISION IS NOT NULL AND REQUIREMENT_REVISION>0
     AND TRX_MODE IN (N'Add',N'Update',N'Delete')
     AND ((EVENT_TYPE='RESPONDED' AND TRX_MODE IN (N'Add',N'Update') AND ACTIVE='Y')
          OR (EVENT_TYPE='WITHDRAWN' AND TRX_MODE=N'Delete' AND ACTIVE='N')))
);
GO
-- The v1 candidate allowed WITHDRAWN events but keyed history by revision only. A withdrawal keeps the response
-- revision it withdraws, so uniqueness is per revision and event type; responses remain one per revision.
DROP INDEX UK_QA_OPENDATA_STAT_AUDIT_RESULT_LOG_RESPONSE ON dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG;
GO
CREATE UNIQUE INDEX UK_QA_OPENDATA_STAT_AUDIT_RESULT_LOG_EVENT
ON dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG
    (QA_OPENDATA_STAT_KEY,UNIVERSITY_KEY,APPLICABILITY_GENERATION,RESPONSE_REVISION,EVENT_TYPE)
WHERE RESPONSE_REVISION IS NOT NULL;
GO
-- Replay lookup is scoped to one school check and actor; unrelated legacy history is not indexed.
CREATE INDEX IX_QA_RESULT_LOG_RECEIPT
    ON dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG(QA_OPENDATA_STAT_KEY,UNIVERSITY_KEY,REQUEST_ID,ACTOR_SUBJECT)
    INCLUDE (EVENT_TYPE,RECORDED_AT_UTC)
    WHERE REQUEST_ID IS NOT NULL;
