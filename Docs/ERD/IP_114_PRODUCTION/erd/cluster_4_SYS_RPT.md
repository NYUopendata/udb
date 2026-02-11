# ERD Cluster #4 — SYS_RPT

> Tables: 2
> Generated: 2026-02-11T10:25:32

## Entity Relationship Diagram

```mermaid
erDiagram
    SYS_RPT_LINK_QUERY {
        nvarchar_12 LINK_QUERY_KEY PK
        int LINK_QUERY_SERIAL_KEY PK
        varchar_12 UNIVERSITY_KIND
        nvarchar_12 UNIVERSITY_TYPE
        nvarchar_12 UNIVERSITY_ID
        nvarchar_50 UNIVERSITY_NAME
        nvarchar_30 COLLEGE_NAME
        nvarchar_12 DEPARTMENT_KEY
        nvarchar_6 DEPARTMENT_ID
        nvarchar_50 DEPARTMENT_NAME
        nvarchar_100 WEB_ADDRESS
        nvarchar_1 CHECK_STATUS
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_MST {
        varchar_12 RPT_MST_KEY PK
        int RPT_MST_SERIAL_KEY PK
        int YEAR
        int SEMESTER
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SYS_RPT_LINK_QUERY](../tables/SYS_RPT_LINK_QUERY.md) | 16 |
| 2 | [SYS_RPT_MST](../tables/SYS_RPT_MST.md) | 8 |


