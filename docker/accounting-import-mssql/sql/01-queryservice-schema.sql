-- QueryService support table DDL is generated at runtime from:
-- Docs/ERD/HEIP_114_PRODUCTION/tables/*.md
-- Docs/ERD/HEIP_114_PRODUCTION/views/*.md
--
-- Use docker/accounting-import-mssql/run.sh, which renders:
-- docker/accounting-import-mssql/.local/generated/01-queryservice-schema.sql
--
-- This tracked file is intentionally not a schema source. Keeping hand-written
-- QueryService CREATE TABLE statements here causes the test database to drift
-- from HEIP_114_PRODUCTION.
THROW 51021, 'Use the ERD-backed generated queryservice schema instead of docker/accounting-import-mssql/sql/01-queryservice-schema.sql.', 1;
GO
