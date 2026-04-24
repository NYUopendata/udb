# FinancialSituation Upsert 實作 Handoff

> 目前已完成實作。reviewer 請優先閱讀 [reviewer-handoff.md](/home/cys/mnt/e/work/repos/IP_Web.Git/src/cli/docs/accounting-financial-situation/reviewer-handoff.md)；本檔保留為實作前 handoff / 拆解紀錄。

**目標分支**：`feature/accounting-cash-flows-cli-prototype`
**建立日期**：2026-04-24

---

## 背景

`ACCOUNTING_FINANCIAL_SITUATION` 每年由教育部查核後存在兩種狀態：

- **已存在年度（113）**：查核歷史資料已在 DB，本次匯入是「改善結果說明」更新，  
  應走 **UPDATE** 路徑，並將舊版本寫入 LOG 表（SCD Type 2 + in-place update）
- **新年度（114）**：首次匯入，走原有 **INSERT** 路徑

`ACCOUNTING_FINANCIAL_SITUATION_LOG` 表已在 production 建立（2026-04-24）。

---

## DB Schema

### 主表：`ACCOUNTING_FINANCIAL_SITUATION`

| 欄位 | 型別 | 說明 |
|------|------|------|
| RPT_SEQ | int NOT NULL | 序號（SEQ_RPT） |
| FINANCIAL_SITUATION_KEY | varchar(12) NOT NULL | PK |
| FINANCIAL_SITUATION_SERIAL_KEY | int NOT NULL | 版本號（INSERT=1, UPDATE+1） |
| YEAR | int NOT NULL | 查核年度 |
| DATA_SOURCE | varchar(12) NOT NULL | 固定 `'ACCOUNTING'` |
| UNIVERSITY_KEY | varchar(12) NOT NULL | 學校 key |
| AUDIT_RANGE | varchar(20) NOT NULL | 受查範圍（如 `112、113`） |
| SITUATION | varchar(40) NOT NULL | 查核情形（`NONE/IMPROVE/REVISE/RECOVER/INQUIRY/OTHER/TRACE`） |
| FACTOR | varchar(400) NULL | 追蹤原因（SITUATION=TRACE 時有值） |
| COUNT | int NOT NULL | 件數 |
| RESULT | varchar(400) NULL | **改善結果說明**（UPDATE 目標欄） |
| COMMENT | varchar(400) NULL | **備註**（UPDATE 目標欄） |
| HAVE_DATA | varchar(1) NOT NULL | 固定 `'Y'` |
| ACTIVE | varchar(1) NOT NULL | **固定 `'T'`**（此表 legacy 設計，非 Y/N） |
| TRX_DATE | varchar(19) NOT NULL | 格式 `yyyy/MM/dd HH:mm:ss` |
| TRX_USER_KEY | varchar(12) NOT NULL | 固定 `'Robot'` |
| TRX_USER_SERIAL_KEY | int NOT NULL | 固定 `1` |

### LOG 表：`ACCOUNTING_FINANCIAL_SITUATION_LOG`

與主表相同欄位，額外加：

| 欄位 | 型別 | 說明 |
|------|------|------|
| LOG_DATE | varchar(19) NOT NULL | 搬入 LOG 的時間（格式同 TRX_DATE） |

---

## 判斷鍵值

```
(YEAR, UNIVERSITY_KEY, AUDIT_RANGE, SITUATION)
```

四個欄位組合唯一識別一筆查核紀錄。

---

## 需修改/新建的檔案

### 1. `src/IPWeb.AccountingImport.Contracts/Accounting/FinancialSituationContracts.cs`

**新增**：
```csharp
/// <summary>查詢現有 ACCOUNTING_FINANCIAL_SITUATION 記錄</summary>
public interface IFinancialSituationQueryService
{
    /// <summary>
    /// 依 (YEAR, UNIVERSITY_KEY, AUDIT_RANGE, SITUATION) 查詢現有記錄。
    /// 若不存在回傳 null。
    /// </summary>
    FinancialSituationExistingRecord? Find(
        IAccountingDbContext context,
        int year,
        string universityKey,
        string auditRange,
        string situation);
}

/// <summary>查詢到的現有記錄資訊（供 UPDATE/LOG 路徑使用）</summary>
public sealed record FinancialSituationExistingRecord(
    string FinancialSituationKey,
    int SerialKey,
    int RptSeq,
    string? Result,
    string? Comment,
    string TrxUserKey,
    int TrxUserSerialKey);
```

**更新** `FinancialSituationPersistenceResult`：
```csharp
// 原本
public sealed record FinancialSituationPersistenceResult(
    string Provider, string TableName,
    int PreparedRowCount, int CommittedRowCount,
    string? ArtifactPath, bool HasDatabaseSideEffects);

// 修改後（加兩個欄位，保持向下相容：CommittedRowCount = InsertedRowCount + UpdatedRowCount）
public sealed record FinancialSituationPersistenceResult(
    string Provider, string TableName,
    int PreparedRowCount, int CommittedRowCount,
    string? ArtifactPath, bool HasDatabaseSideEffects,
    int InsertedRowCount = 0,
    int UpdatedRowCount = 0);
```

> ⚠️ `IAccountingDbContext` 需從 `IPWeb.AccountingImport.Cli.Infrastructure.Database` 使用，  
> Contracts 專案如不能直接引用，改將介面放在 `Cli` 專案的 `Queries/` 目錄。

---

### 2. `src/IPWeb.AccountingImport.Cli/Queries/SqlFinancialSituationQueryService.cs`（新建）

```csharp
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed class SqlFinancialSituationQueryService : IFinancialSituationQueryService
{
    private const string Sql = """
        SELECT
            FINANCIAL_SITUATION_KEY   AS FinancialSituationKey,
            FINANCIAL_SITUATION_SERIAL_KEY AS SerialKey,
            RPT_SEQ                   AS RptSeq,
            RESULT                    AS Result,
            COMMENT                   AS Comment,
            TRX_USER_KEY              AS TrxUserKey,
            TRX_USER_SERIAL_KEY       AS TrxUserSerialKey
        FROM dbo.ACCOUNTING_FINANCIAL_SITUATION
        WHERE YEAR           = @Year
          AND UNIVERSITY_KEY = @UniversityKey
          AND AUDIT_RANGE    = @AuditRange
          AND SITUATION      = @Situation
        """;

    public FinancialSituationExistingRecord? Find(
        IAccountingDbContext context,
        int year, string universityKey, string auditRange, string situation)
        => context.Connection.QueryFirstOrDefault<FinancialSituationExistingRecord>(
            Sql,
            new { Year = year, UniversityKey = universityKey, AuditRange = auditRange, Situation = situation },
            (System.Data.IDbTransaction)context.Transaction);
}
```

---

### 3. `src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/FinancialSituationLogDataModel.cs`（新建）

```csharp
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record FinancialSituationLogDataModel(
    int RPT_SEQ,
    string FINANCIAL_SITUATION_KEY,
    int FINANCIAL_SITUATION_SERIAL_KEY,
    int YEAR,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string? AUDIT_RANGE,
    string SITUATION,
    string? FACTOR,
    int COUNT,
    string? RESULT,
    string? COMMENT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY,
    string LOG_DATE);
```

---

### 4. `src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/FinancialSituationLogDataTable.cs`（新建）

Mirror `FinancialSituationDataTable`，`TableName = "dbo.ACCOUNTING_FINANCIAL_SITUATION_LOG"`，
加入 `LOG_DATE` 欄。

---

### 5. `src/IPWeb.AccountingImport.Cli/Infrastructure/Persistence/SqlFinancialSituationPersistence.cs`（改寫）

**核心邏輯**：

```csharp
public sealed class SqlFinancialSituationPersistence(
    IAccountingDbContextFactory contextFactory,
    ISysSequenceService sysSequenceService,
    IFinancialSituationQueryService queryService,
    Func<DateTime>? clock = null) : IFinancialSituationPersistence
{
    public FinancialSituationPersistenceResult Commit(
        FinancialSituationWritePlan writePlan, ImportRequest request)
    {
        using var context = contextFactory.Create();
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var logDate = trxDate;

        // 分流：INSERT vs UPDATE
        var insertRows = new List<FinancialSituationWritePlanRow>();
        var updateRows = new List<(FinancialSituationWritePlanRow Row, FinancialSituationExistingRecord Existing)>();

        foreach (var row in writePlan.Rows)
        {
            var existing = queryService.Find(context, row.Year, row.UniversityKey, row.AuditRange, row.Situation);
            if (existing is null)
                insertRows.Add(row);
            else
                updateRows.Add((row, existing));
        }

        // INSERT 路徑：取新 KEY，BulkInsert
        if (insertRows.Count > 0)
        {
            var keys = sysSequenceService.GetsysKey(context, "SEQ_RPT", insertRows.Count);
            var models = insertRows.Select((row, i) => new FinancialSituationDataModel(
                RPT_SEQ: row.RptSeq, FINANCIAL_SITUATION_KEY: keys[i],
                FINANCIAL_SITUATION_SERIAL_KEY: 1, /* ... 其餘欄位 ... */
                TRX_DATE: trxDate));
            context.BulkInsert(FinancialSituationDataTable.Create(models));
        }

        // UPDATE 路徑：先搬 LOG，再 UPDATE 主表
        foreach (var (row, existing) in updateRows)
        {
            // 1. INSERT INTO LOG（舊版本快照）
            var logModel = new FinancialSituationLogDataModel(
                RPT_SEQ: existing.RptSeq,
                FINANCIAL_SITUATION_KEY: existing.FinancialSituationKey,
                FINANCIAL_SITUATION_SERIAL_KEY: existing.SerialKey,
                /* ... 其餘欄位從 existing 取 ... */
                LOG_DATE: logDate);
            context.BulkInsert(FinancialSituationLogDataTable.Create([logModel]));

            // 2. UPDATE 主表
            using var cmd = context.Connection.CreateCommand();
            cmd.Transaction = context.Transaction;
            cmd.CommandText = """
                UPDATE dbo.ACCOUNTING_FINANCIAL_SITUATION
                SET RESULT = @Result,
                    COMMENT = @Comment,
                    FINANCIAL_SITUATION_SERIAL_KEY = FINANCIAL_SITUATION_SERIAL_KEY + 1,
                    TRX_DATE = @TrxDate
                WHERE FINANCIAL_SITUATION_KEY = @Key
                """;
            // AddParameter helpers...
            cmd.ExecuteNonQuery();
        }

        context.Commit();
        var total = insertRows.Count + updateRows.Count;
        return new FinancialSituationPersistenceResult(
            "mssql", writePlan.TableName,
            total, total, null, true,
            InsertedRowCount: insertRows.Count,
            UpdatedRowCount: updateRows.Count);
    }
}
```

> ⚠️ `context.Transaction` 型別是 `IDbTransaction`（interface），  
> `cmd.Transaction` 需要 `SqlTransaction`（concrete），  
> 請用 `(SqlTransaction)context.Transaction` 強轉，  
> 或在 `IAccountingDbContext` 加一個 `SqlTransaction SqlTransaction { get; }` 屬性。

---

### 6. `src/IPWeb.AccountingImport.Cli/Accounting/FinancialSituationImporter.cs`（更新）

`CreateDefault` 加入 `IFinancialSituationQueryService queryService` 參數，
並傳入 `SqlFinancialSituationPersistence` 建構子。

---

### 7. `src/IPWeb.AccountingImport.Cli/CommandLine/FinancialSituationCommand.cs`（更新）

在建立 persistence 時，補上：
```csharp
var queryService = new SqlFinancialSituationQueryService();
var persistence = new SqlFinancialSituationPersistence(contextFactory, sysSequenceService, queryService);
```

---

## 測試需求

### Unit Tests（`FinancialSituationPersistenceTests.cs`）

1. **INSERT 路徑**：`queryService.Find()` 回傳 `null` → `BulkInsert` 主表，`InsertedRowCount=1, UpdatedRowCount=0`
2. **UPDATE 路徑**：`queryService.Find()` 回傳現有記錄 → LOG 寫入（`LOG_DATE` 非空）+ UPDATE SQL 執行，`InsertedRowCount=0, UpdatedRowCount=1`
3. **混合路徑**：1 筆 INSERT + 1 筆 UPDATE → 兩個分支都觸發

### Functional Tests（`FinancialSituationImporterFunctionalTests.cs`）

4. **113 update**：檔名 `公立學校-會計處-...財1-6-113年度查核...`，mock queryService 回傳現有記錄 → RESULT/COMMENT 更新
5. **114 insert**：同上 mock queryService 回傳 null → INSERT 路徑

---

## 重新匯入

```bash
# 財1-6-113（22 rows，UPDATE）
dotnet IPWeb.AccountingImport.Cli.dll financial-situation import \
  --file "/tmp/udb-w2-renorm-*/公立學校-會計處-*財1-6-113*.normalized.xlsx" \
  --sheet "財1-6-113年度查核(已更新至115年3月)" \
  --target mssql

# 財1-6-114（21 rows，INSERT）
dotnet IPWeb.AccountingImport.Cli.dll financial-situation import \
  --file "/tmp/udb-w2-renorm-*/公立學校-會計處-*財1-6-114*.normalized.xlsx" \
  --sheet "財1-6-114年度查核(已更新至115年3月)" \
  --target mssql
```

**驗收**：
```sql
-- 主表 113：SERIAL_KEY > 1
SELECT FINANCIAL_SITUATION_SERIAL_KEY, COUNT(*) FROM ACCOUNTING_FINANCIAL_SITUATION WHERE YEAR=113 GROUP BY FINANCIAL_SITUATION_SERIAL_KEY;
-- LOG 表：22 筆
SELECT COUNT(*) FROM ACCOUNTING_FINANCIAL_SITUATION_LOG WHERE YEAR=113;
-- 主表 114：全部 SERIAL_KEY = 1
SELECT FINANCIAL_SITUATION_SERIAL_KEY, COUNT(*) FROM ACCOUNTING_FINANCIAL_SITUATION WHERE YEAR=114 GROUP BY FINANCIAL_SITUATION_SERIAL_KEY;
```

---

## 注意事項

- `ACTIVE = "T"` 是此表 legacy 設計的有效值，**不要改為 "Y" 或 "N"**
- UPDATE 路徑不更新 `FINANCIAL_SITUATION_KEY`（沿用現有 key，不呼叫 SysSequenceService）
- LOG INSERT 的 `FINANCIAL_SITUATION_SERIAL_KEY` = 舊版本的值（快照）
- 現有 functional tests 使用 `RecordingFinancialSituationPersistence`（不依賴 queryService），不需改動
- `IFinancialSituationPersistence` 介面 signature 不變
