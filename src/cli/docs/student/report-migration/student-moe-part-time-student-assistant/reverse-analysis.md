# MoePartTimeStudentAssistant Reverse Analysis

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-05-26

## Legacy path

- WinForms form: `ImportExcel/OpenData/Student/FrmMoePartTimeStudentAssistant.cs`
- Create handler: `ImportExcel/OpenDataInputModel/Student/MoePartTimeStudentAssistant/Command/CreateMoePartTimeStudentAssistantCommandHandler.cs`
- Batch handler: `ImportExcel/OpenDataInputModel/Student/MoePartTimeStudentAssistant/Command/BatchMoePartTimeStudentAssistantCommandHandler.cs`
- Aggregate: `ImportExcel/OpenDataInputModel/Student/MoePartTimeStudentAssistant/AggregateModel/MoePartTimeStudentAssistantReport.cs`

## Confirmed facts

1. Target table is `MOE_PART_TIME_STUDENT_ASSISTANT`.
2. Legacy create handler writes two detail rows per source row via:
   - `AddEmploymentStituation("AWARD", int.Parse(request.Award))`
   - `AddEmploymentStituation("LABOR", int.Parse(request.Labor))`
3. Raw workbook headers use `學校統計處代碼`, not `學校代碼`.
4. Raw count headers are the longer captions:
   - `獎助生人數(含研究獎助生、附服務負擔助學生)`
   - `勞僱型學生兼任助理人數(含研究助理、教學助理、工讀生)`
5. `int.Parse` means blank counts are fail-stop, not silent `0`.
6. HEDB and TVEDB source shapes are both `title row + header row + data rows`.
7. `DATA_SOURCE` must be inferred from the full source path or normalized artifact prefix because the HEDB filename itself does not contain `高教`.

## Observed source totals

| Source | Data rows | Award sum | Labor sum |
| --- | --- | --- | --- |
| HEDB | `74` | `81701` | `108603` |
| TVEDB | `73` | `22109` | `45597` |
