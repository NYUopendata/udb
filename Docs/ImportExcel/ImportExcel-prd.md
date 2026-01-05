# ImportExcel PRD

## Overview
A .NET Framework 4.8 WinForms application for importing data from Excel files, exporting Word documents, sending email notifications, and running batch processing with emphasis on efficient data ingestion.

## Stakeholders
- Admin user
- Excel provider

## Goals
- Import data from Excel into the system/database efficiently (prefer bulk insert).
- Export Word documents from imported or processed data.
- Send email notifications related to import or processing events.
- Execute batch processes for import workflows.
- Export error data encountered during import to console, Excel, or database sinks.

## Description
- Platform: .NET Framework 4.8 WinForms executable.
- Kernal folder hosts core foundation components.
- Opendata folder contains multiple report import flows triggered via WinForms buttons.
- OpendataDataInputModel holds report domain commands and handlers across report subfolders; Shared provides basic ValueObjects for composition.
- Queries folder provides read-only query services to supply read models to other services.
- Specifications folder defines business rules for import report data.
- Ulist folder handles university basic data import; UlistInputModel defines domain objects for that data.
- Batch insert favored for large imports; some legacy functions still build SQL strings in loops.

## Functional Requirements
- FR-1: System imports data from Excel files into the database using bulk insert where supported (source: user, priority: high).
- FR-2: System supports report-specific import flows under Opendata, each triggered by a WinForms button (source: user, priority: high).
- FR-3: System processes commands in OpendataDataInputModel with corresponding handlers to persist report data while honoring Specifications business rules (source: user, priority: high).
- FR-4: Shared ValueObjects are used to compose report data models across Opendata imports (source: user, priority: medium).
- FR-5: Queries services expose read-only read models for other services without mutating data (source: user, priority: medium).
- FR-6: System imports university basic data via Ulist flows using UlistInputModel domain objects (source: user, priority: high).
- FR-7: System exports Word documents derived from imported or processed data (source: user, priority: medium).
- FR-8: System sends email notifications for relevant import or batch events (source: user, priority: medium).
- FR-9: System executes batch processes for import-related workflows (source: user, priority: high).
- FR-10: System exports error data detected during import to console, Excel, or database destinations (source: user, priority: high).
- FR-11: Where bulk insert is unavailable, system may fall back to loop-generated SQL string inserts while maintaining data correctness (source: user, priority: medium).

## Non-functional Requirements
- NFR-Performance-1: Batch insert operations must favor bulk insert mechanisms to maximize throughput (source: user, priority: high).
- NFR-Compatibility-1: Application must remain compatible with .NET Framework 4.8 and WinForms runtime (source: user, priority: high).
- NFR-Reliability-1: Import processes must capture and route error data to configured sinks (console, Excel, database) without loss (source: user, priority: high).

## Constraints
- Must target .NET Framework 4.8 WinForms.
- Legacy paths may still rely on loop-generated SQL string inserts.

## Dependencies
- Third-party: NPOI; Microsoft.Office.Interop.Word; GemBox.Document; EntityFramework.SqlServer; Dapper; AutoMapper.
- Internal assemblies: Infrastructure; IP_Web.Domain; IP_Web.DataAccess.Heip; IP_Web.DataAccess.IP; IP_Web.DataAccess.Repository; IP_Web.Domain.Common; IP_Web.Domain.ReportVerification; IP_Web.Domain.System; IP_Web.Domain.Ulist.

## Success Criteria
- Excel data is read, transformed into domain objects, and persisted to the database.
- Word export completes successfully for supported flows.
- Error data is exported when import validation or processing detects issues.

## Acceptance Criteria
- Import flows use bulk insert for supported cases and complete without data loss.
- Opendata report imports trigger correctly via WinForms buttons and persist according to Specifications rules.
- Error data is available in at least one configured sink (console, Excel, or database) after import runs.
- Ulist import processes store university basic data using UlistInputModel structures.
- Word export and email notification functions execute for their intended events.

## Linked Specs
- ExcelToCommandParserService.yaml
