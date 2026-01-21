@CHARTER.md
@PRINCIPLES.md
@Implementation-principle.md

# IP_Web 程式碼庫架構概覽

## 執行摘要

IP_Web 是一套基於分層架構模式（Layered Architecture）並融合領域驅動設計（Domain-Driven Design, DDD）元素的綜合性**教育資料管理系統**。本系統管理台灣高等教育機構的機構資料，具備專門的 Excel 匯入/匯出、報表、學生記錄、財務資料及大學行政管理模組。

**關鍵特性：**
- **架構模式：** 分層架構（4-5 層）並搭配 DDD 原則
- **技術堆疊：** .NET Framework 4.8、Entity Framework 6、C# 8.0
- **主要資料庫：** 透過 Entity Framework 存取的 SQL Server

> **注意**：關於文件結構本身的資訊（為何有 PRINCIPLES.md、Implementation-principle.md 等），請參閱 [ADR-001: Documentation Structure for AI Agent Guidance](Docs/ADR/001-documentation-structure-for-ai-agents.md)。

---

## 1. 整體架構模式

### 分層架構（4 層）

```
┌─────────────────────────────────────────────────────┐
│  1. Presentation Layer (Forms/UI)                   │
│     - Windows Forms Applications (ImportExcel, etc.)│
├─────────────────────────────────────────────────────┤
│  2. Application Layer (Services/Business Logic)     │
│     - IP_Web.Service.* projects                     │
│     - Infrastructure.Service                        │
│     - ImportExcel AppServices                       │
├─────────────────────────────────────────────────────┤
│  3. Domain Layer (Business Rules & Models)          │
│     - IP_Web.Domain.* projects (context-specific)   │
│     - IP_Web.DataAccess.* projects                  │
│     - Core domain entities & repositories           │
├─────────────────────────────────────────────────────┤
│  4. Infrastructure Layer (Data Access & Utilities)  │
│     - Entity Framework DbContext (IP_Web.DataContext)
│     - IP_Web.DataAccess.IP (EF entities)            │
│     - IP_Web.DataAccess.Repository (patterns)       │
│     - Infrastructure helper classes                 │
├─────────────────────────────────────────────────────┤
│  5. Persistence Layer                               │
│     - SQL Server Database                           │
│     - Views (for reporting)                         │
└─────────────────────────────────────────────────────┘
```

---

## 2. 關鍵架構層級與職責

> **📖 詳細實作**：[Layer-Details.md](Docs/Architecture/Layer-Details.md)

### 層級摘要

| 層級 | 關鍵專案 | 主要職責 |
|------|----------|----------|
| **Domain** | `IP_Web.Domain.*` | 定義業務實體、規則與 ViewModels |
| **Data Access** | `IP_Web.DataAccess.*` | Repository 模式、Entity Framework 實體 |
| **Application/Service** | `IP_Web.Service.*` | 業務邏輯協調、CRUD 操作 |
| **Infrastructure** | `Infrastructure*` | 橫切工具、驗證、日誌記錄 |

### 關鍵概念

**Domain Layer：**
- 14 個依界限上下文組織的領域專案（Student、Teacher、Finance 等）
- Entity Framework 從資料庫結構描述產生實體
- 具 `AbstractViewModel` 模式的 ViewModels 用於 UI 綁定
- Service Locator 模式用於跨領域相依性

**Data Access Layer：**
- 來自 IP 資料庫的約 500+ 個實體類別
- 用於外部整合的獨立 HEIP 資料庫實體
- 具 `IRepository<T>` 與 `IBaseRepository<T>` 的泛型 Repository 模式
- 透過 `IUnitOfWork` 介面的 Unit of Work 模式
- 透過 `ContextManager` 的多上下文支援（IP、HEIP）

**Application/Service Layer：**
- 三層服務繼承：`BaseService<T>` → `BaseService<T1, T2>` → Domain 服務
- 標準化的 `IResult` 回傳類型
- 具驗證、日誌記錄、稽核軌跡的 CRUD 協調
- ViewModel ↔ Entity 轉換

**Infrastructure Layer：**
- Helper 工具（日誌記錄、驗證、擴充、快取）
- 驗證框架（`ISelfValidation`、`IValidationRule`）
- 透過 `IOpenDataPrincipal` 的授權
- 用於匯出的 GemBox.Document 整合

詳細實作模式、程式碼範例與最佳實務，請參閱 [Layer-Details.md](Docs/Architecture/Layer-Details.md)。

---

## 3. 使用的關鍵設計模式

> **📖 詳細實作**：[Design-Patterns.md](Docs/Architecture/Design-Patterns.md)

### 模式概覽

| 模式 | 主要用途 | 關鍵元件 |
|------|----------|----------|
| **Repository** | 資料存取抽象 | `IRepository<T>`、`IBaseRepository<T>` |
| **Unit of Work** | 交易管理 | `IUnitOfWork`、`DbContextScope` |
| **Factory** | 物件建立 | `DbContextFactory`、`GenericRepositoryFactory` |
| **Service Locator** | DbContext 取得 | `ContextManager.GetObjectContext()` |
| **Template Method** | 服務操作 | `BaseService<T>` 階層 |
| **Strategy** | 演算法選擇 | 多個 DbContext、驗證規則、匯出策略 |
| **Specification** | 業務規則 | `ISpecification<T>` 用於可組合規則 |
| **Adapter** | 資料整合 | Excel 解析、資料來源轉接器、格式轉換器 |
| **Command** | 匯入操作 | 延遲執行、復原/重做支援 |
| **Parser (YAML)** | Excel 解析 | 具 YAML 規格的 `ExcelToCommandParserService` |

### 架構重點

**Repository + Unit of Work：**
```csharp
using (var scope = new DbContextScope())
{
    var repo = _factory.Create<STUDENT>();
    repo.Add(student);
    // scope dispose 時自動提交
}
```

**服務範本方法：**
- `BaseService<T>` 定義 CRUD 操作範本
- 子類別覆寫特定行為（驗證、前/後處理）
- 確保一致的操作合約

**YAML 驅動解析器：**
- 使用 Expression Trees 的型別安全 Excel 列解析
- 在 YAML 規格中定義行為
- 針對大量操作最佳化效能

詳細實作模式、使用範例與最佳實務，請參閱 [Design-Patterns.md](Docs/Architecture/Design-Patterns.md)。

---


## 4. ImportExcel/ExportExcel 功能

> **📖 詳細實作**：[ImportExcel-Implementation.md](Docs/Architecture/ImportExcel-Implementation.md)

### 概覽

**ImportExcel：** 用於將 Excel 資料匯入系統的 Windows Forms 應用程式
**ExportExcel：** 將資料匯出至 Excel 供報表與外部使用

### 關鍵元件

| 元件 | 用途 | 關鍵技術 |
|------|------|----------|
| **ExcelToCommandParserService** | 型別安全的 Excel 解析 | Expression Trees、YAML 規格 |
| **AppServices** | 領域特定的匯入邏輯 | Command 模式、驗證 |
| **Queries** | 查詢服務 | University、History、Nation 資料 |
| **ExportService** | 範本基礎的匯出 | GemBox.Document |

### 匯入工作流程

```
載入 Excel → 解析列 → 驗證 → 對應至實體 → 批次插入
```

### ExcelToCommandParserService

**核心創新：** 使用 Expression Trees 以提升效能的 YAML 驅動解析器

**設計原則：**
- 無狀態的領域服務
- 無基礎設施相依性
- 型別安全的命令物件繫結
- 屬性或 `HeaderAttribute` 對應

**YAML 規格：** 獨立於實作定義解析器行為

### 匯出功能

- 多種格式（Excel、Word、PDF）
- 範本基礎的產生
- 具 `ColumnSequence` 屬性的 ViewModel 模式
- GemBox.Document 整合

完整實作詳情、程式碼範例與最佳實務，請參閱 [ImportExcel-Implementation.md](Docs/Architecture/ImportExcel-Implementation.md)。

---

## 5. 專案相依性與關係

### 5.1 相依性圖（分層）

```
Presentation
    ↓（depends on）
Services (IP_Web.Service.*)
    ↓
Infrastructure + Domain
    ├── Infrastructure（協助程式、驗證、日誌記錄）
    ├── Domain (IP_Web.Domain.*)
    └── DataAccess
        ├── Repository（模式）
        ├── IP（EF 實體）
        └── HEIP（替代資料庫實體）
            ↓
        DataContext (DbContext)
            ↓
        SQL Server Database
```

### 5.2 關鍵模組相依性

**IP_Web.Service.System** 依賴於：
- Infrastructure
- IP_Web.DataAccess.Heip
- IP_Web.DataAccess.IP
- IP_Web.DataAccess.Repository
- IP_Web.Domain.Common
- IP_Web.Domain.ReportBase
- IP_Web.Domain.System
- IP_Web.Service.ReportBase

**IP_Web.Domain.Common** 依賴於：
- Infrastructure
- IP_Web.Domain（核心）
- IP_Web.DataAccess.IP
- IP_Web.DataAccess.Repository

**ImportExcel.AppService** 依賴於：
- IP_Web.Service.*（所有領域服務）
- ExcelToCommandParserService（共用）
- Domain 實體

---

## 6. 資料存取模式

### 6.1 DbContext 管理

**多資料庫支援：**
```csharp
public enum DataAccessContext
{
    DataAccessIP,      // 主要機構資料庫
    DataAccessHEIP     // HEIP（高等教育）資料庫
}

// 使用方式
var ipContext = ContextManager.GetObjectContext(DataAccessContext.DataAccessIP) as IPEntities;
var heipContext = ContextManager.GetObjectContext(DataAccessContext.DataAccessHEIP) as HEIPEntities;
```

**DbContextScope 模式（環境上下文）：**
```csharp
using (var scope = new DbContextScope())
{
    // 在 dispose 時自動 SaveChanges
    var service = new SomeService();
    service.DoWork();
} // 自動呼叫 SaveChanges
```

### 6.2 Repository 存取

**泛型 Repository 模式：**
```csharp
// 型別安全、基於 LINQ
IRepository<USER> userRepo = factory.Create<USER>();
var users = userRepo
    .GetAll(u => u.ACTIVE == "Y")
    .OrderBy(u => u.USER_NAME)
    .ToList();

// 直接 SQL 後備方案
var results = repo.SqlQuery("SELECT * FROM USERS WHERE ...", parameters);
```

### 6.3 檢視表基礎報表

- 複雜查詢的實體化資料庫檢視表
- 範例：`QA_OPENDATA_STAT_AUDIT_FORM_VIEW`、`SBRD_UNIVERSITY_MTL`
- 唯讀 repository 支援
- 支援無預存程序的彙總

---

## 7. 重要的架構決策

### 7.1 UI 綁定的 ViewModel 模式
**決策：** 使用 ViewModels 作為實體與 UI 之間的投影層
**理由：** 解耦領域實體與 UI 需求；支援跨聚合邊界的對應
**實作：** `AbstractViewModel` 搭配 `ColumnSequence` 屬性

### 7.2 多 DbContext 策略
**決策：** 為 IP 與 HEIP 資料庫維護獨立的 DbContext
**理由：** 整合外部高等教育資料而不耦合；允許獨立擴展
**取捨：** 增加上下文管理的複雜度

### 7.3 運算式樹基礎繫結
**決策：** 在 ExcelToCommandParserService 中使用 LINQ Expression Trees 而非基於反射的設定器
**理由：** 大量操作時效能較佳；避免重複反射；更易測試
**限制：** 領域服務保持基礎設施無關

### 7.4 YAML 驅動規格
**決策：** 在 YAML 中記錄服務合約（而非僅在程式碼中）
**理由：** 行為的單一真實來源；啟用程式碼產生；改善可追溯性
**使用：** ExcelToCommandParserService、Transformer 規格

### 7.5 服務繼承優於組合
**決策：** 服務的深繼承階層（BaseService → DomainService → ConcreteService）
**理由：** 通用 CRUD 模式的程式碼重用；一致的操作合約
**風險：** 脆弱基礎類別問題；需要謹慎的版本控制

### 7.6 服務層的 Unit of Work
**決策：** 在服務層級而非 repository 層級進行交易管理
**理由：** 支援多 repository 交易；與使用案例邊界對齊
**實作：** 由 DbContextScope 管理的 `IUnitOfWork`

### 7.7 無 Async/Await（舊版技術堆疊）
**決策：** .NET Framework 4.8 程式碼庫中的同步操作
**理由：** 舊版技術選擇；適用於內部應用程式；遷移成本高

---

## 8. 橫切關注點

### 8.1 驗證框架
- 多層驗證：
  1. **實體層級：** 資料庫限制
  2. **服務層級：** 業務規則驗證
  3. **UI 層級：** 用戶端規則
- `IValidationRule` 介面用於可組合的規則
- `ValidationResult` 具詳細錯誤訊息
- 屬性基礎的中繼資料

### 8.2 日誌記錄與監控
- `WriteLog` 工具用於結構化日誌記錄
- `StopWatch` 用於效能監控
- 透過日誌實體的稽核軌跡（例如 `SYS_B_USER_GROUP_LOG`）
- 所有實體中追蹤 TRX_DATE、TRX_USER_KEY

### 8.3 快取
- `MemoryCache` 協助程式用於處理序內快取
- 查找用的字典快取
- 實體更新時的快取失效

### 8.4 Email 通知
- `IEmailNotification` 抽象
- `INotificationService` 實作
- 範本基礎的訊息
- 支援非同步操作

### 8.5 授權與存取控制
- `IOpenDataPrincipal` 用於使用者上下文
- 角色基礎存取控制
- 使用者群組功能對應
- 單位層級（UNI_UNIT）授權

---

## 9. 測試策略

**測試專案：**
- `IP_Web.Domain.UnitTests` - 領域邏輯測試
- `IP.Universities.Unittests` - 微服務單元測試
- `IP.Universities.FunctionalTests` - 整合測試
- `ImportExcel.FunctionalTests` - Excel 匯入驗證
- 各種整合測試專案

**測試模式：**
- Repository 模擬模式
- 服務行為驗證
- 實體狀態追蹤
- 基於 Fixture 的設定

---

## 10. 開發工作流程與程式碼組織

### 10.1 解決方案組織（根層級）

```
IP_Web.Git/
├── IP_Web.Domain.*                    # Domain 專案（單層）
├── IP_Web.Service.*                   # Application 服務
├── IP_Web.DataAccess.*                # Data access 層
├── IP_Web.DataContext                 # DbContext 定義
├── Infrastructure*                    # 橫切工具
├── ImportExcel                        # Excel 匯入應用程式
├── ExportExcel                        # Excel 匯出應用程式
├── ExportExcelService                 # 匯出服務
├── Docs/                              # 文件與規格
│   ├── ImportExcel/                   # Parser YAML 規格
│   ├── Instructions/                  # Transformer 規格
│   └── 統計說明/                       # 統計定義（JSON）
├── Tests/                             # 測試專案
├── Tools/                             # 工具腳本
└── IP_Web.sln                         # 主要解決方案檔
```

### 10.2 命名慣例

**專案：**
- `IP_Web.Domain.{Subdomain}` - Domain 層
- `IP_Web.Service.{Subdomain}` - Application 服務
- `IP_Web.DataAccess.{Database}` - Data access

**命名空間：**
- `IP_Web.Domain.{Subdomain}` - 模型、實體、領域邏輯
- `IP_Web.Service.{Subdomain}` - 服務實作
- `IP_Web.Service.{Subdomain}.Interface` - 服務合約
- `IP_Web.Service.{Subdomain}.ViewModel` - UI 投影

**類別：**
- Entity：`[SCHEMA]_[TABLE_NAME]`（例如 `SYS_B_USER`）
- Service：`{Domain}{Function}Service`（例如 `SysUserGroupService`）
- ViewModel：`{Domain}{Entity}ViewModel`（例如 `SysUserGroupViewModel`）
- Repository：`{Entity}Repository`（通常自動產生）

---

## 11. 架構挑戰與演進

### 11.1 目前挑戰
1. **規模化的單體式：** 具有 500+ 實體的單一資料庫使變更具有風險
2. **服務繼承深度：** 深繼承階層難以理解
3. **ViewModel 擴散：** 許多 ViewModels 降低可發現性
4. **無非同步支援：** 阻礙可擴展性改進
5. **上下文耦合：** 某些服務依賴多個 DbContexts

### 11.2 進行中的關鍵改進
- DDD 聚合根與值物件
- 測試驅動開發
- 基於 YAML 的規格以提高可追溯性
- 增強驗證框架
- 改善日誌記錄與監控

---

## 12. 快速參考：關鍵抽象

### 核心介面
```csharp
// 服務合約
IService<TEntity>                      // 單一實體操作
IService<TEntity, TViewModel>          // 具對應
IService<TViewModel, TEntity, TRepo>   // 完整泛型
IServiceViewData<T>                    // 檢視資料產生
IServiceLog<M, L>                      // 日誌記錄/稽核

// Repository 模式
IRepository<T>                         // 讀取操作
IBaseRepository<T>                     // 完整 CRUD
IDbContextFactory                      // Context 建立
IUnitOfWork                            // 交易管理
IDbContextScope                        // 環境上下文

// Domain 模式
IAggregateRoot                         // DDD 聚合根
IDomainEventRepository                 // Event sourcing
ISpecification<T>                      // 業務規則
ISelfValidation                        // 自我驗證實體

// 橫切關注點
IResult                                // 標準回應
IValidationRule                        // 可組合驗證
IPasswordGenerator                     // 安全性
IReportTemplatePrinter                 // 轉譯
```

---

## 13. 建議的學習路徑

對於加入專案的新開發人員：

1. **從舊版技術堆疊理解開始（第 1 週）**
   - 閱讀：`IP_Web.Domain.Common`
   - 理解：Entity Framework 設定、DbContext
   - 練習：撰寫簡單服務

2. **精通服務模式（第 2 週）**
   - 研究：`IP_Web.Service.System` 實作
   - 理解：BaseService 繼承、ViewModels
   - 練習：實作具 CRUD 的領域服務

3. **資料存取精通（第 3 週）**
   - 研究：Repository 模式、DbContextScope
   - 理解：多上下文管理（IP、HEIP）
   - 練習：撰寫具複雜 LINQ 的 repository

4. **Excel 匯入深入探討（第 4 週）**
   - 研究：ExcelToCommandParserService
   - 理解：YAML 規格、Expression Trees
   - 練習：新增新的匯入領域

---

## 結論

IP_Web 是一個成熟、結構良好的企業系統，管理台灣高等教育機構的關鍵資料。採用 DDD 原則的分層架構為管理複雜的教育工作流程與資料關係提供了堅實的基礎。設計模式的一致使用與清晰的架構分層使程式碼庫儘管規模龐大仍可維護。

IP_Web 的關鍵優勢包括依界限上下文組織的完整 Domain Layer、解析器行為的 YAML 驅動規格，以及用於效能關鍵匯入操作的基於 Expression Tree 的解析。這些展現了深思熟慮的領域驅動工程決策，支援長期可維護性與演進。

---

## 變更記錄

### 版本 1.2 - 2026-01-15
**重組文件以提升可維護性：**
- 將實作細節提取至 `Docs/Architecture/` 下的子文件：
  - `Layer-Details.md` - 具程式碼範例的詳細層級實作
  - `Design-Patterns.md` - 具使用範例的完整模式指南
  - `ImportExcel-Implementation.md` - Excel 匯入/匯出實作細節
- 簡化 CLAUDE_zh-TW.md 以專注於架構概覽
- 加入詳細實作文件的交叉引用
- 與英文版 CLAUDE.md 保持一致

**理由：** 將實作細節與架構概覽分離，以提升可讀性與可維護性。主文件現在提供高層次理解，而子文件包含詳細技術規格。

### 版本 1.1 - 2026-01-15
**移除過時元件：**
- 移除所有對 ServicesAndWebApps（現代微服務層）的引用
- 移除第 2.5 節「API/Web Layer (ServicesAndWebApps)」
- 移除第 7.4 節「雙重架構（舊版 + 微服務）」
- 從學習路徑中移除第 5 週「微服務探索」
- 從 ImportExcel 結構中移除 SirdContinuingEducationAndExchangeStudents
- 更新結論以反映目前單體式架構的重點
- 在移除雙重架構章節後，將第 7.5-7.8 節重新編號為 7.4-7.7

**理由：** ServicesAndWebApps、Archive、CICD、ConsoleApp1 與 ContinuingEducationAndExchangeStudents.UnitTests 不屬於活躍的程式碼庫，在文件中造成混淆。

### 版本 1.0 - 2026-01-04
初版完整架構文件，涵蓋所有層級、模式與工作流程。

