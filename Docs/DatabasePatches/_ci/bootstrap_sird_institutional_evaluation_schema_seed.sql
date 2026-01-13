/*
CI bootstrap (minimal viable schema + seed) for:
- Docs/DatabasePatches/20260113_sird_institutional_evaluation_cycle3_fix.sql

Purpose:
- Create only the required tables/columns used by the patch and its validations.
- Seed exactly 10 universities and 20 evaluation rows (cycle_seq=3, 2 categories per university).

This file is intended for CI only.
*/

IF DB_ID('UDB_CI') IS NULL
BEGIN
    CREATE DATABASE UDB_CI;
END;
GO

USE UDB_CI;
GO

IF OBJECT_ID('dbo.sird_institutional_evaluation_log','U') IS NOT NULL
    DROP TABLE dbo.sird_institutional_evaluation_log;
IF OBJECT_ID('dbo.sird_institutional_evaluation','U') IS NOT NULL
    DROP TABLE dbo.sird_institutional_evaluation;
IF OBJECT_ID('dbo.SYS_B_UNIVERSITY','U') IS NOT NULL
    DROP TABLE dbo.SYS_B_UNIVERSITY;
GO

CREATE TABLE dbo.SYS_B_UNIVERSITY
(
    UNIVERSITY_KEY varchar(12) NOT NULL,
    UNIVERSITY_ID varchar(12) NOT NULL,
    UNIVERSITY_NAME nvarchar(200) NOT NULL
);
GO

CREATE TABLE dbo.sird_institutional_evaluation
(
    rpt_seq int IDENTITY(1,1) NOT NULL,
    institutional_evaluation_key varchar(12) NOT NULL,
    version int NOT NULL,
    cycle_start int NOT NULL,
    cycle_end int NOT NULL,
    cycle_seq int NOT NULL,
    data_source varchar(12) NOT NULL,
    university_key varchar(12) NOT NULL,
    category nvarchar(64) NOT NULL,
    value nvarchar(250) NOT NULL,
    have_data varchar(1) NOT NULL,
    active varchar(1) NOT NULL,
    trx_date varchar(19) NOT NULL,
    trx_user_key varchar(12) NOT NULL,
    trx_user_serial_key int NOT NULL,
    name varchar(100) NULL
);
GO

INSERT INTO dbo.SYS_B_UNIVERSITY (UNIVERSITY_KEY, UNIVERSITY_ID, UNIVERSITY_NAME)
VALUES
('0002','0002',N'國立清華大學'),
('0004','0004',N'國立臺灣師範大學'),
('0005','0005',N'國立成功大學'),
('0008','0008',N'國立中央大學'),
('0012','0012',N'國立臺灣海洋大學'),
('0013','0013',N'國立中正大學'),
('1001','1001',N'東海大學'),
('1028','1028',N'臺北醫學大學'),
('1035','1035',N'中國醫藥大學'),
('1R08','1R08',N'中華福音神學研究學院');
GO

DECLARE @seed_trx_date varchar(19) = '2026-01-13 00:00:00';

/*
Seed values are intentionally NOT the target values,
so the patch will perform updates (and write logs) deterministically.
*/
INSERT INTO dbo.sird_institutional_evaluation
(institutional_evaluation_key, version, cycle_start, cycle_end, cycle_seq, data_source, university_key, category, value, have_data, active, trx_date, trx_user_key, trx_user_serial_key, name)
VALUES
('IE0002ACC001',1,2020,2026,3,'CI','0002',N'評鑑認可結果',N'未更新','Y','N',@seed_trx_date,'Seed',1,'CI'),
('IE0002NOT001',1,2020,2026,3,'CI','0002',N'備註',N'待更新','Y','N',@seed_trx_date,'Seed',1,'CI'),

('IE0004ACC001',1,2020,2026,3,'CI','0004',N'評鑑認可結果',N'未更新','Y','N',@seed_trx_date,'Seed',1,'CI'),
('IE0004NOT001',1,2020,2026,3,'CI','0004',N'備註',N'待更新','Y','N',@seed_trx_date,'Seed',1,'CI'),

('IE0005ACC001',1,2020,2026,3,'CI','0005',N'評鑑認可結果',N'未更新','Y','N',@seed_trx_date,'Seed',1,'CI'),
('IE0005NOT001',1,2020,2026,3,'CI','0005',N'備註',N'待更新','Y','N',@seed_trx_date,'Seed',1,'CI'),

('IE0008ACC001',1,2020,2026,3,'CI','0008',N'評鑑認可結果',N'未更新','Y','N',@seed_trx_date,'Seed',1,'CI'),
('IE0008NOT001',1,2020,2026,3,'CI','0008',N'備註',N'待更新','Y','N',@seed_trx_date,'Seed',1,'CI'),

('IE0012ACC001',1,2020,2026,3,'CI','0012',N'評鑑認可結果',N'未更新','Y','N',@seed_trx_date,'Seed',1,'CI'),
('IE0012NOT001',1,2020,2026,3,'CI','0012',N'備註',N'待更新','Y','N',@seed_trx_date,'Seed',1,'CI'),

('IE0013ACC001',1,2020,2026,3,'CI','0013',N'評鑑認可結果',N'未更新','Y','N',@seed_trx_date,'Seed',1,'CI'),
('IE0013NOT001',1,2020,2026,3,'CI','0013',N'備註',N'待更新','Y','N',@seed_trx_date,'Seed',1,'CI'),

('IE1001ACC001',1,2020,2026,3,'CI','1001',N'評鑑認可結果',N'未更新','Y','N',@seed_trx_date,'Seed',1,'CI'),
('IE1001NOT001',1,2020,2026,3,'CI','1001',N'備註',N'待更新','Y','N',@seed_trx_date,'Seed',1,'CI'),

('IE1028ACC001',1,2020,2026,3,'CI','1028',N'評鑑認可結果',N'未更新','Y','N',@seed_trx_date,'Seed',1,'CI'),
('IE1028NOT001',1,2020,2026,3,'CI','1028',N'備註',N'待更新','Y','N',@seed_trx_date,'Seed',1,'CI'),

('IE1035ACC001',1,2020,2026,3,'CI','1035',N'評鑑認可結果',N'未更新','Y','N',@seed_trx_date,'Seed',1,'CI'),
('IE1035NOT001',1,2020,2026,3,'CI','1035',N'備註',N'待更新','Y','N',@seed_trx_date,'Seed',1,'CI'),

('IE1R08ACC001',1,2020,2026,3,'CI','1R08',N'評鑑認可結果',N'未更新','Y','N',@seed_trx_date,'Seed',1,'CI'),
('IE1R08NOT001',1,2020,2026,3,'CI','1R08',N'備註',N'待更新','Y','N',@seed_trx_date,'Seed',1,'CI');
GO

PRINT 'Bootstrap summary';
SELECT DB_NAME() AS db_name, CONVERT(varchar(19), GETDATE(), 120) AS finished_at;

SELECT
    (SELECT COUNT(*) FROM dbo.SYS_B_UNIVERSITY) AS university_rows,
    (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation WHERE cycle_seq = 3) AS evaluation_rows_cycle3,
    (SELECT COUNT(DISTINCT university_key) FROM dbo.sird_institutional_evaluation WHERE cycle_seq = 3) AS distinct_university_key_cycle3,
    (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation WHERE cycle_seq = 3 AND category = N'評鑑認可結果') AS acc_rows_cycle3,
    (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation WHERE cycle_seq = 3 AND category = N'備註') AS note_rows_cycle3;

SELECT e.category, COUNT(*) AS rows
FROM dbo.sird_institutional_evaluation e
WHERE e.cycle_seq = 3
GROUP BY e.category
ORDER BY e.category;

-- 檢查 10 校是否都已 seed
SELECT ex.UNIVERSITY_ID, ex.EXPECTED_NAME, u.UNIVERSITY_NAME AS actual_name
FROM (VALUES
    ('0002', N'國立清華大學'),
    ('0004', N'國立臺灣師範大學'),
    ('0005', N'國立成功大學'),
    ('0008', N'國立中央大學'),
    ('0012', N'國立臺灣海洋大學'),
    ('0013', N'國立中正大學'),
    ('1001', N'東海大學'),
    ('1028', N'臺北醫學大學'),
    ('1035', N'中國醫藥大學'),
    ('1R08', N'中華福音神學研究學院')
) ex(UNIVERSITY_ID, EXPECTED_NAME)
LEFT JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_ID = ex.UNIVERSITY_ID
ORDER BY ex.UNIVERSITY_ID;
