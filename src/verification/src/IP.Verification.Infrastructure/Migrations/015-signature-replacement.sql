-- A school may submit multiple immutable complete groups for the same requirement revision.
-- AttemptId remains unique for idempotent retries; SchoolVerification points at the current group.
ALTER TABLE verification.SignatureSubmission DROP CONSTRAINT UQ_SignatureSubmission_Requirement;
