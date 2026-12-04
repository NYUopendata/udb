-- Additional audit ledger; run only as an explicit deployment migration.
-- Batch receipts/maps survive removal as historical evidence. No cascade.
SET XACT_ABORT ON;
IF @@TRANCOUNT <> 0 THROW 51040, 'DedicatedConnectionRequired', 1;
BEGIN TRY
 BEGIN TRANSACTION;
 IF OBJECT_ID(N'dbo.ULIST_BATCH_OPERATION') IS NOT NULL THROW 51041, 'BatchOperationAlreadyExists', 1;
 CREATE TABLE dbo.ULIST_BATCH_OPERATION (
  OPERATION_ID uniqueidentifier NOT NULL PRIMARY KEY,
  BATCH_ID nvarchar(128) COLLATE Latin1_General_100_BIN2 NOT NULL REFERENCES dbo.ULIST_IMPORT_BATCH(BATCH_ID),
  ACTION varchar(7) NOT NULL CHECK (ACTION IN ('approve','remove')),
  RECEIPT_JSON nvarchar(max) NOT NULL CHECK (ISJSON(RECEIPT_JSON)=1),
  COMMITTED_AT_UTC datetimeoffset NOT NULL,
  DATABASE_LOGIN nvarchar(128) NOT NULL
 );
 CREATE INDEX IX_ULIST_BATCH_OPERATION_BATCH_ACTION ON dbo.ULIST_BATCH_OPERATION(BATCH_ID,ACTION);
 COMMIT;
END TRY
BEGIN CATCH
 IF XACT_STATE() <> 0 ROLLBACK;
 THROW;
END CATCH;
