# ERD Cluster #48 — SBR_MONTHLY

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_MONTHLY_OF_QUOTAS_FOR_SPECIAL_PERSONNEL {
        int RPT_SEQ PK
        nvarchar_12 SPECIAL_PERSONNEL_KEY
        int SPECIAL_PERSONNEL_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 UNIVERSITY_KEY
        int MONTH
        int SUM_OF_EMPLOYEES
        int SUM_OF_ASSISTANTS
        int SHOULD_BE_HIRED
        int HAS_BEEN_HIRED
        int FEE_PAYABLE
        nvarchar_1 HAVE_DATA
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SBR_MONTHLY_OF_QUOTAS_FOR_SPECIAL_PERSONNEL](../tables/SBR_MONTHLY_OF_QUOTAS_FOR_SPECIAL_PERSONNEL.md) | 16 |


