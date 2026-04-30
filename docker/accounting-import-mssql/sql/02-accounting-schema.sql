-- Accounting report table DDL is generated at runtime from:
-- Docs/ERD/HEIP_114_PRODUCTION/tables/*.md
--
-- Use docker/accounting-import-mssql/run.sh, which renders:
-- docker/accounting-import-mssql/.local/generated/02-accounting-schema.sql
--
-- This tracked file is intentionally not a schema source. Keeping hand-written
-- accounting CREATE TABLE statements here caused the test database to drift
-- from HEIP_114_PRODUCTION.
THROW 51020, 'Use the ERD-backed generated accounting schema instead of docker/accounting-import-mssql/sql/02-accounting-schema.sql.', 1;
GO
