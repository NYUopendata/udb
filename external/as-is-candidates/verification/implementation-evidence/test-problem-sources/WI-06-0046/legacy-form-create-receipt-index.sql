-- Support period/actor/request replay lookup without indexing unrelated historical operations.
CREATE INDEX IX_QA_FORM_LOG_CREATE_RECEIPT
    ON dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG(PERIOD_KEY,REQUEST_ID,ACTOR_SUBJECT)
    INCLUDE (OCCURRED_AT_UTC)
    WHERE TRX_MODE=N'Add' AND REQUEST_ID IS NOT NULL;
