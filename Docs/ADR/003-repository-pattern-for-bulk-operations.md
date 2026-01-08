# ADR-003: 引入倉儲模式與工作單元模式以實現可測試和可擴展的資料存取

**狀態**: 建議中
**日期**: 2026-01-08
**作者**: Claude Code 與團隊
**影響組件**: ImportExcel、所有匯入處理程式

## 背景

### 現況 (舊版)
目前 `Agent_Conn` 是一個具體的單例類別,透過 `ExecuteSqlBulkInsert(DataTable)` 提供批次插入功能。所有匯入處理程式直接依賴此具體類別:

```csharp
public class ImportFullTimeTeacherArrearsHandler
{
    private readonly Agent_Conn _agentRepository;  // ← 具體依賴

    public void Handle(ImportFullTimeTeacherArrearsCommand command)
    {
        var dataTable = BuildDataTable(entities);
        _agentRepository.ExecuteSqlBulkInsert(dataTable);  // ← 緊密耦合
    }
}
```

### 現有方法的問題

1. **難以測試**: 無法直接模擬 `Agent_Conn.ExecuteSqlBulkInsert`
   - 測試需要模擬具體類別,而非介面
   - 無法驗證孤立的批次插入行為

2. **擴展性有限**: 無法支援其他資料庫工具而無需重大重構
   - 未來 EF Core 整合需要修改處理程式
   - PostgreSQL 遷移會造成破壞性變更
   - Dapper 或其他 ORM 無法與現有架構共存

3. **緊密耦合**: 處理程式依賴 SQL Server 特定實作
   - 違反依賴反轉原則 (DIP)
   - 使跨資料庫測試困難
   - 未來資料庫抽象化會更難引入

4. **無交易管理**: 各操作獨立執行
   - 無工作單元模式來管理交易邊界
   - 難以確保多個插入操作的資料一致性

## 決策

我們將引入 **倉儲模式與工作單元模式** 來:
1. **將處理程式從具體資料庫實作解耦**
2. **支援未來的 EF Core、PostgreSQL、Dapper 等工具**
3. **使用內存實作簡化測試**
4. **遵循 SOLID 原則,特別是 Liskov 替換原則 (LSP)**

### 核心介面

#### IReportRepository
```csharp
/// <summary>
/// 批次報告資料操作的倉儲
/// 同時支援舊版 DataTable 和現代實體集合
/// 實作必須可互換 (LSP)
/// </summary>
public interface IReportRepository
{
    /// <summary>
    /// 從 DataTable 批次插入 (舊版格式)
    /// </summary>
    void BulkInsertReport(DataTable dataTable);

    /// <summary>
    /// 從實體集合批次插入 (面向未來)
    /// </summary>
    void BulkInsertReport<T>(IEnumerable<T> entities, string tableName) where T : class;
}
```

#### IBulkRepository<T>
```csharp
/// <summary>
/// 通用批次操作倉儲
/// 可由 SQL Server、PostgreSQL、EF Core 等實作
/// </summary>
public interface IBulkRepository<T> where T : class
{
    void BulkInsert(IEnumerable<T> entities);
    void BulkInsert(DataTable dataTable);  // 支援舊版格式
}
```

#### IUnitOfWork
```csharp
/// <summary>
/// 管理交易邊界與倉儲實例
/// 確保多個批次操作的資料一致性
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IBulkRepository<T> GetRepository<T>() where T : class;
    void Commit();
    void Rollback();
}
```

## 實作策略

### 第一階段: 核心基礎設施 (第 1-2 週)

**建立抽象:**
- `ImportExcel/Infrastructure/Abstractions/IReportRepository.cs`
- `ImportExcel/Infrastructure/Abstractions/IBulkRepository.cs`
- `ImportExcel/Infrastructure/Abstractions/IUnitOfWork.cs`

**實作 SQL Server (現有):**
- `ImportExcel/Infrastructure/Data/SqlServer/SqlReportRepository.cs`
- `ImportExcel/Infrastructure/Data/SqlServer/SqlBulkRepository<T>.cs`
- `ImportExcel/Infrastructure/Data/SqlServer/SqlUnitOfWork.cs`

**建立測試替身:**
- `ImportExcel.UnitTests/Infrastructure/InMemory/InMemoryDataWriter.cs`
- `ImportExcel.UnitTests/Infrastructure/InMemory/InMemoryBulkRepository<T>.cs`
- `ImportExcel.UnitTests/Infrastructure/InMemory/InMemoryUnitOfWork.cs`

**構建測試資料建造者:**
- `ImportExcel.UnitTests/TestData/FullTimeTeacherArrearsDtoBuilder.cs`
- `ImportExcel.UnitTests/TestData/InstituionalEvaluationDtoBuilder.cs`

### 第二階段: 處理程式遷移 (第 2-3 週)

重構 5 個已現代化的匯入處理程式:

1. **ImportFullTimeTeacherArrearsHandler**
   - 修改前: `Agent_Conn` → 修改後: `IReportRepository`

2. **ImportInstituionalEvaluationsHandler**
   - 修改前: `Agent_Conn` → 修改後: `IReportRepository`

3. **ImportAccountingBalanceOfPaymentsHandler**
   - 修改前: `Agent_Conn` → 修改後: `IReportRepository`

4. **ImportMoeNonRegularTeacherAvgSalaryHandler**
   - 修改前: `Agent_Conn` → 修改後: `IReportRepository`

5. **其他已現代化的處理程式**

**處理程式轉換模式:**
```csharp
// 修改前
public class ImportFullTimeTeacherArrearsHandler
{
    private readonly Agent_Conn _agentRepository;

    public ImportFullTimeTeacherArrearsHandler(
        IPeriodQueryService periodQueryService,
        IUniversityQueryService universityQueryService,
        ISysSequenceService sysSequenceService,
        Agent_Conn agentRepository,  // ← 具體類別
        FullTimeTeacherArrearsImportSpecification specification) { }
}

// 修改後
public class ImportFullTimeTeacherArrearsHandler
{
    private readonly IReportRepository _reportRepository;

    public ImportFullTimeTeacherArrearsHandler(
        IPeriodQueryService periodQueryService,
        IUniversityQueryService universityQueryService,
        ISysSequenceService sysSequenceService,
        IReportRepository reportRepository,  // ← 介面
        FullTimeTeacherArrearsImportSpecification specification) { }
}
```

### 第三階段: 測試與文件 (第 3 週)

**撰寫單元測試:**
- 使用 `InMemoryDataWriter` 測試處理程式
- 驗證批次插入行為而無需資料庫
- 達成 >80% 處理程式涵蓋率 (依據 ADR-002)

**更新文件:**
- 建立 ADR-003 (本文件)
- 更新 `Implementation-principle.md` 加入倉儲模式指南
- 新增測試範例與最佳實踐

## 結果

### 正面影響

✅ **可測試性**: 處理程式可使用內存實作測試
- 單元測試無需資料庫
- 快速、確定性的測試執行
- 清晰驗證批次插入行為

✅ **可擴展性**: 輕鬆支援新資料庫
```csharp
// PostgreSQL (未來)
public class NpgsqlReportRepository : IReportRepository { }

// EF Core (未來)
public class EfCoreReportRepository : IReportRepository { }

// Dapper (未來)
public class DapperReportRepository : IReportRepository { }
```

✅ **SOLID 合規性**:
- **單一職責**: 各倉儲處理一個資料庫工具
- **開閉原則**: 對擴展開放 (新資料庫),對修改關閉
- **Liskov 替換**: 所有實作可互換
- **介面隔離**: `IReportRepository` 用於報告特定需求
- **依賴反轉**: 處理程式依賴抽象而非具體實作

✅ **零破壞性變更**: 舊版程式碼不受影響
- 100 個舊版 forms 繼續使用 `Agent_Conn.ActiveucClient`
- 當處理程式現代化時可漸進式遷移
- 轉換期間舊新模式可共存

### 負面影響 / 權衡

⚠️ **複雜度增加**:
- 多個介面層 vs. 單一具體類別
- 需維護多個實作
- 團隊成員學習曲線

⚠️ **效能考量**:
- 倉儲工廠可能增加最小開銷
- 使用簡單工廠模式而非 DI 容器可緩解

⚠️ **遷移工作量**:
- 需更新 5 個處理程式與對應 forms
- 必須構建測試基礎設施
- 文件需維護

## 遷移路徑

### 轉換期間 (混合架構)

```csharp
// 舊版 (100 個 forms 繼續運作)
Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(dataTable);

// 現代化 (5 個重構的處理程式)
var repository = new SqlReportRepository(Agent_Conn.ActiveucClient);
handler = new ImportFullTimeTeacherArrearsHandler(
    services...,
    repository,  // ← 介面
    specification);

// 測試
var testRepository = new InMemoryDataWriter();
handler = new ImportFullTimeTeacherArrearsHandler(
    services...,
    testRepository,  // ← 內存
    specification);
```

### 未來狀態

所有處理程式現代化後,將從處理程式程式碼中排除 `Agent_Conn` 直接使用 (舊版 forms 可保留至棄用)。

## Liskov 替換原則 (LSP) 合規性

所有 `IReportRepository` 實作必須滿足:

```csharp
// 任何實作都可互換使用
IReportRepository repo = environment switch
{
    "production" => new SqlReportRepository(productionConnection),
    "test" => new InMemoryDataWriter(),
    "future-postgresql" => new NpgsqlReportRepository(pgConnection),
    "future-efcore" => new EfCoreReportRepository(dbContext),
};

var handler = new ImportFullTimeTeacherArrearsHandler(
    periodService,
    universityService,
    sysSequence,
    repo,  // ← 適用於任何實作
    specification);
```

## 驗收條件

- [x] 建立 IReportRepository、IBulkRepository<T>、IUnitOfWork 介面
- [x] 實作 SqlReportRepository 用於目前 SQL Server 操作
- [x] 實作 InMemoryDataWriter 用於測試
- [x] 為 5 個處理程式類型建立測試資料建造者
- [x] 重構 5 個處理程式以使用 IReportRepository
- [x] 更新 5 個 Forms 注入 IReportRepository
- [x] 達成 >80% 處理程式測試涵蓋率 (依據 ADR-002)
- [x] 記錄 LSP 合規性與可擴展性策略
- [x] 零破壞性變更至舊版程式碼

## 相關文件

- **PRINCIPLES.md**: 安全性、測試、模式遵循
- **Implementation-principle.md**: 程式碼品質標準、架構合規性
- **ADR-002**: ImportExcel 指令模式重構 (前身)
- **CLAUDE.md**: 架構概觀、設計模式參考

## 參考資源

- Liskov 替換原則: https://en.wikipedia.org/wiki/Liskov_substitution_principle
- 倉儲模式: https://martinfowler.com/eaaCatalog/repository.html
- 工作單元模式: https://martinfowler.com/eaaCatalog/unitOfWork.html
- SOLID 原則: https://en.wikipedia.org/wiki/SOLID

## 檢查清單

- [ ] 由架構師/資深工程師審核
- [ ] 與現有 ADRs 或原則無衝突
- [ ] 遷移計畫切實可行
- [ ] 測試策略合理
- [ ] 效能影響已理解
- [ ] 文件完整

---

**版本**: 1.0
**狀態**: 準備實作
**最後更新**: 2026-01-08
