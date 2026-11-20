# 架構層級 - 詳細實作

> **父文件**：[README.md](../../README.md)
> **目的**：各架構層級的詳細實作規格

---

## 2.1 Domain Layer (IP_Web.Domain.*)

### 專案結構

| 專案 | 用途 |
|------|------|
| `IP_Web.Domain` | 核心領域定義 |
| `IP_Web.Domain.Common` | 共用工具、email 服務、SysSeq |
| `IP_Web.Domain.System` | 系統管理實體 |
| `IP_Web.Domain.Student` | 學生相關實體 |
| `IP_Web.Domain.Teacher` | 教師相關實體 |
| `IP_Web.Domain.School` | 學校/機構實體 |
| `IP_Web.Domain.Finance` | 財務管理 |
| `IP_Web.Domain.Evaluation` | 評鑑資料 |
| `IP_Web.Domain.ReportBase` | 報表基礎設施 |
| `IP_Web.Domain.ReportVerification` | 報表驗證 |
| `IP_Web.Domain.UniversityMaterial` | 大學資料 |
| `IP_Web.Domain.Research` | 研究資料 |
| `IP_Web.Domain.Ulist` | 大學清單管理 |
| `IP_Web.Domain.Manage` | 一般管理 |

### 職責

- 定義核心領域模型與業務實體
- 封裝業務規則與不變條件
- Domain 層級的驗證邏輯
- 事件與通知模式
- UI 綁定用的 ViewModels（使用 `AbstractViewModel` 模式）

### 關鍵模式

**Entity 產生：**
- Entities 由 Entity Framework 產生（從資料庫結構描述自動產生）
- ViewModel 模式搭配 `ColumnSequence` 屬性用於 Excel 匯出對應
- Service locator 模式用於跨領域相依性
- 繼承階層：`AbstractViewModel` → 特定領域的 ViewModels

**ViewModel 模式範例：**
```csharp
public abstract class AbstractViewModel : IFlattenValue
{
    public abstract bool UseGenerateValues { get; }
    public abstract IEnumerable<object> ManualFlattenValue();
    public IEnumerable<string> AutoFlattenValue(string[] columns)
}
```

---

## 2.2 Data Access Layer (IP_Web.DataAccess.*)

### A. IP_Web.DataAccess.IP

**用途：** 從 IP 資料庫結構描述產生的 Entity Framework 類別

**特性：**
- 包含約 500+ 個代表資料庫資料表的 entity 類別
- 範例：`SYS_B_USER`、`SYS_B_USER_GROUP`、`STUDENT`、`TEACHER` 等
- 包括資料庫檢視表與預存程序結果
- **無業務邏輯** - 純粹的資料對應

### B. IP_Web.DataAccess.Heip

**用途：** HEIP (Higher Education Information Platform) 資料庫整合

**特性：**
- 結構類似於 IP 但用於 HEIP 資料庫
- 學生記錄、來自 HEIP 來源系統的財務資料
- 用於跨系統整合的平行資料模型

### C. IP_Web.DataAccess.Repository

**用途：** 泛型 Repository Pattern 實作

**特色：**
- 實作 Unit of Work 模式
- DbContext 建立的 factory 方法

#### 關鍵介面模式

```csharp
public interface IRepository<TEntity>
{
    TEntity GetSingle(Expression<Func<TEntity, bool>> whereCondition);
    void Add(TEntity entity);
    void Delete(TEntity entity);
    IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> whereCondition);
    IQueryable<TEntity> GetQueryable();
    long Count(Expression<Func<TEntity, bool>> whereCondition);
}

public interface IBaseRepository<T> : IRepository<T> where T : class
{
    T Create(T obj);
    T Find(string key);
    bool Delete(string key);
    IList<T> Select(...);
}
```

#### DbContext 管理

| 元件 | 職責 |
|------|------|
| `DbContextFactory` | 建立與管理 DbContext 實例 |
| `DbContextScope` | 資料存取範圍管理的環境上下文 |
| `ContextManager` | 依上下文類型集中存取 DbContext |
| **支援的上下文** | IP 與 HEIP |

#### Unit of Work 模式

- `IUnitOfWork` 介面用於交易管理
- 跨 repositories 協調 SaveChanges

---

## 2.3 Application/Service Layer (IP_Web.Service.*)

### 服務專案

| 專案 | 用途 |
|------|------|
| `IP_Web.Service.System` | 系統管理服務 |
| `IP_Web.Service.ReportBase` | 報表功能 |
| `IP_Web.Service.ReportVerification` | 報表驗證 |
| `IP_Web.Service.Report` | 特定報表服務 |
| `IP_Web.Service.Base` | 服務的基礎類別 |
| `IP_Web.Service.Common` | 通用服務工具 |
| `IP_Web.Service.Ulist` | 大學清單管理 |

### 服務繼承階層

#### 層級 1：單一 Entity 操作
```csharp
public abstract class BaseService<T> : IService<T> where T : class
{
    public IBaseRepository<T> Repository;
    public virtual T Create(T obj);
    public virtual T Find(string key);
    public virtual IList<T> Select(...);
}
```

#### 層級 2：Entity + ViewModel 對應
```csharp
public abstract class BaseService<T1, T2> : IService<T1, T2>, IViewFactory
    where T1 : class
    where T2 : class, new()
{
    // 處理 entity 與 view model 之間的對應
    // 管理橫切關注點（驗證、日誌記錄）
}
```

#### 層級 3：完整的類 CQRS Service
```csharp
public abstract class BaseService<TViewModel, TEntity, TRepository>
{
    TEntity Find(Expression<Func<TEntity, bool>> whereCondition);
    TViewModel GetSingle(...);
    IResult Validation(TViewModel entity);
    IResult Add(TViewModel entity);
}
```

### 服務實作範例

```csharp
public class SysUserGroupService :
    ServiceBase<SysUserGroupViewModel, SYS_B_USER_GROUP, SysUserGroup, SYS_B_USER_GROUP_LOG>,
    ISysUserGroupService
{
    // 操作物件：
    // - ViewModel（用於 UI）
    // - Entity（資料庫實體）
    // - Domain Model（業務邏輯）
    // - Log Entity（稽核軌跡）
}
```

### 服務職責

| 職責 | 說明 |
|------|------|
| **CRUD Operations** | Create、Read、Update、Delete 的協調 |
| **Business Logic** | 領域規則與工作流程的執行 |
| **Cross-Domain Coordination** | 管理界限上下文之間的互動 |
| **Data Validation** | 輸入驗證與業務規則驗證 |
| **Data Transformation** | 在 entities 與 ViewModels 之間轉換 |
| **Logging** | 稽核軌跡與診斷日誌記錄 |

### 服務回傳類型

```csharp
public interface IResult
{
    bool Success { get; }
    string Message { get; }
    object Data { get; }
}
```

---

## 2.4 Infrastructure Layer

### Infrastructure 專案

| 專案 | 用途 |
|------|------|
| `Infrastructure` | 核心工具、協助程式、驗證、日誌記錄 |
| `Infrastructure.Data` | 資料存取抽象 |
| `Infrastructure.Service` | 服務層級工具（email 等） |
| `Infrastructure.Shared` | 橫切工具 |
| `Infrastructure.WebExtension` | Web 特定擴充 |

### A. Helper 與工具類別

```
Infrastructure/
├── Helper/
│   ├── Log/（日誌記錄、StopWatch）
│   ├── Password/（PasswordGenerator）
│   ├── Validation/（驗證框架）
│   ├── Extension/（String、Int 擴充）
│   ├── Result/（標準化回應物件）
│   ├── PageParameter/（分頁支援）
│   ├── Domain/（DomainEvent、DomainEventHandle）
│   └── MemoryCache/（快取工具）
├── DataAccess/
│   ├── Context/（BaseContext、ContextManager）
│   ├── Repository/（GenericRepository、ReadOnlyRepository）
│   └── DbFactory/（IDbContextFactory）
├── Entity/（所有領域物件的 BaseEntity）
└── Validation/（ISelfValidation、IValidationRule）
```

### B. 驗證框架

| 元件 | 用途 |
|------|------|
| `ISelfValidation` | 能自我驗證的物件 |
| `IValidationRule` | 可重用的驗證規則 |
| `ValidationResult` | 結構化錯誤報告 |
| **驗證樣式** | 支援屬性基礎與流暢式驗證 |

### C. 授權

- `IOpenDataPrincipal` - 存取控制的 Principal 抽象
- 角色基礎存取控制模式
- 使用者群組功能對應
- 單位層級（UNI_UNIT）授權

### D. 檔案與匯出工具

| 元件 | 用途 |
|------|------|
| `IReportReader` | 讀取報表範本 |
| `ReportTemplatePrinter` | 列印/匯出功能 |
| **整合** | GemBox.Document 用於文件產生 |

---

## 層級相依性

```
Service Layer
    ↓ depends on
Domain Layer + Infrastructure Layer
    ↓ depends on
Data Access Layer
    ↓ depends on
Persistence Layer (SQL Server)
```

## 最佳實務

### Domain Layer
- 保持 entities 純淨（無 infrastructure 相依性）
- 使用 ViewModels 進行 UI 綁定（絕不直接暴露 entities）
- 在 domain 層級實作驗證
- 使用 domain events 進行跨聚合通訊

### Service Layer
- 遵循 BaseService 繼承模式
- 操作總是回傳 IResult
- 記錄所有狀態變更操作
- 使用 Unit of Work 處理交易邊界

### Data Access Layer
- 絕不繞過 repository 模式
- 使用 LINQ 查詢（除非必要否則避免原始 SQL）
- 實作適當的 DbContext 範圍管理
- 一致地支援 IP 與 HEIP 兩種上下文

### Infrastructure Layer
- 盡可能保持工具無狀態
- 對 infrastructure 服務使用依賴注入
- 實作適當的日誌記錄與監控
- 遵循一致的錯誤處理模式

---

*最後更新：2026-01-15*
