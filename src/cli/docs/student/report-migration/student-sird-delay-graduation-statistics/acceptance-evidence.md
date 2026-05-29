# Acceptance Evidence: SirdDelayGraduationStatistics

Document metadata:
- Version: 1.0.0
- Status: pending
- Last updated: 2026-05-30

## Status

This slice's acceptance evidence is **pending**. End-to-end acceptance (normalization → CLI import → MSSQL bulk insert → parity check) has not yet been executed against real workbooks.

## What Has Been Verified

- [x] Unit tests: 14 passing (`SirdDelayGraduationStatisticsTests.cs`)
- [x] Functional tests - Command: 3 passing (`SirdDelayGraduationStatisticsCommandTests.cs`)
- [x] Functional tests - Importer: 3 passing (`SirdDelayGraduationStatisticsImporterFunctionalTests.cs`)
- [x] Python normalization tests: 2 passing (HEDB + TVEDB)
- [x] Build: 0 errors, 0 warnings (net10.0)
- [x] Real workbook normalization smoke:
  - TVEDB `學4` -> `6051` rows
    - normalized workbook: `/tmp/ipweb-delay-graduation-normalized-tvedb/技職司-學生類-學4-申請延長修業年限學生數-學4-student-sird-delay-graduation-statistics-tvedb-cfe050120c6c.normalized.xlsx`
    - workbook SHA-256: `97c2402b3f20baa64858f3d802013e67bc52b1ee5e176ff8b960bcf2624c4ae6`
    - data checksum: `cfe050120c6cf76caec8c315ff605e6b764885b3b1b9773689bb82dc0ddef3c8`
  - HEDB `學26` -> `6730` rows
    - normalized workbook: `/tmp/ipweb-delay-graduation-normalized-hedb/高教司-學生類-學26-申請延長修業年限學生數-學26-student-sird-delay-graduation-statistics-hedb-38033fe969f8.normalized.xlsx`
    - workbook SHA-256: `8d6949b83f2b44e172118b07750f4eb697db00ef6c1dad7afaa5bfdaac0202ed`
    - data checksum: `38033fe969f8e674b48b491fc54c5903d39a55e6e89d879b686789f03de4d9be`

## Pending Acceptance Evidence

When running against real workbooks, record:

1. CLI JSON import outcome (sourceRowCount, preparedRowCount = sourceRowCount × 10)
2. MSSQL bulk insert row count
3. Legacy vs new system parity check for a sample school
4. Dedicated acceptance DB bootstrap for 114/1 report master rows and delay-graduation `SYS_SYSTEM_DET` lookup coverage

## Current Blocker

The current local `appsettings.local.json` still points to `IPWEB_STUDENT_MOE_ASSISTANT_AVG_SALARY_IT`, which does not provide the 114/1 delay-graduation reference seeds needed by the CLI command. A real CLI/MSSQL acceptance run therefore still requires a dedicated delay-graduation bootstrap database.
