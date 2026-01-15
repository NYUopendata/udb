# IP_Web - 大專校院校務資訊公開平台

## 🎯 目標 (Goal)

**核心價值：** 為台灣高等教育機構提供統一、安全、可靠的校務資料管理與公開系統。

**解決問題：**
- ✅ 統一校務資料格式與匯入/匯出標準
- ✅ 確保教育資料隱私與安全合規（符合個資法規定）
- ✅ 提供高可用性的報表產生與驗證機制
- ✅ 支援跨系統資料整合（IP 與 HEIP 資料庫）
- ✅ 長期可維護的企業級架構設計

---

## 🚀 服務 (Services)

### 核心服務模組

| 模組 | 說明 | 技術實作 |
|:---|:---|:---|
| **ImportExcel** | Excel 資料匯入應用程式 | Windows Forms + Expression Tree Parser |
| **ExportExcel** | 報表匯出與文件產生 | GemBox.Document + Template Engine |
| **Domain Services** | 領域服務層 | BaseService 繼承架構 + CQRS 模式 |
| **Repository Layer** | 資料存取抽象層 | Generic Repository + Unit of Work |
| **Reporting Engine** | 報表驗證與產生 | Database Views + LINQ Aggregation |
| **System Management** | 系統管理與權限控制 | Role-Based Access Control (RBAC) |

### 領域服務
- **Student Services** - 學生資料管理（學籍、註冊、統計）
- **Teacher Services** - 教師資料管理（聘任、欠薪、統計）
- **Finance Services** - 財務資料管理（學雜費、補助款）
- **Research Services** - 研究資料管理（計畫、產學合作）
- **Evaluation Services** - 評鑑資料管理（系所評鑑、報表驗證）
- **University Material Services** - 大學資料管理（校務基本資料）

---

## ✨ 功能說明 (Features)

### 📥 Excel 匯入功能
- 🔹 **型別安全解析** - 使用 `ExcelToCommandParserService` 進行強型別資料綁定
- 🔹 **YAML 驅動規格** - 匯入行為由 YAML 檔案定義，易於維護與追溯
- 🔹 **批次處理** - 支援大量資料批次插入（每批次 1000 筆）
- 🔹 **錯誤驗證** - 多層驗證（必填欄位、業務規則、外鍵參照）
- 🔹 **領域分離** - Student、Finance、Teacher、Research 各有獨立 AppService

### 📤 Excel 匯出功能
- 🔹 **範本基礎產生** - 使用預定義 Excel/Word 範本確保輸出一致性
- 🔹 **多格式支援** - Excel、Word、PDF（透過 GemBox.Document）
- 🔹 **ViewModel 模式** - 使用 `ColumnSequence` 屬性自動對應欄位
- 🔹 **動態佔位符替換** - 支援範本變數與表格動態填充

### 🏗️ 架構特色
- 🔹 **分層架構** - Presentation / Service / Domain / Infrastructure 四層分離
- 🔹 **設計模式完備** - Repository、Unit of Work、Factory、Strategy、Template Method 等 10 種模式
- 🔹 **多資料庫支援** - 同時支援 IP 與 HEIP 資料庫上下文
- 🔹 **泛型服務框架** - `BaseService<T>` 提供標準化 CRUD 操作
- 🔹 **稽核軌跡** - 所有資料變更記錄 TRX_DATE、TRX_USER_KEY

### 🔒 安全與合規
- 🔹 **參數化查詢** - 防止 SQL Injection（強制使用 LINQ 或 Parameterized SQL）
- 🔹 **角色基礎授權** - RBAC 權限控制與單位層級（UNI_UNIT）授權
- 🔹 **輸入驗證** - 所有外部輸入進行型別與業務規則驗證
- 🔹 **稽核日誌** - 完整記錄資料存取與修改歷程

---

## 🛠️ 技術堆疊

### 語言與框架
- **Legacy Stack**: .NET Framework 4.8, C# 8.0
- **Modern Stack**: .NET 5.0, C# 9.0 (ServicesAndWebApps 子系統)

### 核心套件
- **Entity Framework** 6.2.0 - ORM 資料存取
- **GemBox.Document** 25.3.30.1365 - 文件產生
- **GemBox.Spreadsheet** 41.3.30.1173 - Excel 處理
- **AutoMapper** 6.1.0 - 物件對應
- **Newtonsoft.Json** 13.0.3 - JSON 序列化

### 運行環境
- **作業系統**: Windows Server 2016+ / Windows 10+
- **資料庫**: SQL Server 2016+
- **開發工具**: Visual Studio 2019+

---

## 🏛️ 架構概覽

### 系統架構圖

```mermaid
graph TB
    subgraph "Presentation Layer"
        UI[Windows Forms - ImportExcel/ExportExcel]
        API[REST APIs - ServicesAndWebApps]
    end

    subgraph "Application Layer"
        AppServices[AppServices<br/>- Student<br/>- Finance<br/>- Teacher<br/>- Research]
        Services[Service Layer<br/>IP_Web.Service.*]
        Parser[ExcelToCommandParserService<br/>YAML-Driven Parser]
    end

    subgraph "Domain Layer"
        Domain[Domain Models<br/>IP_Web.Domain.*]
        ViewModels[ViewModels<br/>AbstractViewModel]
        Validation[Validation Rules<br/>IValidationRule]
    end

    subgraph "Infrastructure Layer"
        Repository[Generic Repository<br/>IRepository&lt;T&gt;]
        UoW[Unit of Work<br/>DbContextScope]
        Factory[Factories<br/>- DbContextFactory<br/>- RepositoryFactory]
    end

    subgraph "Data Layer"
        EF[Entity Framework 6<br/>DbContext]
        IP_DB[(SQL Server - IP DB)]
        HEIP_DB[(SQL Server - HEIP DB)]
    end

    UI --> AppServices
    API --> Services
    AppServices --> Parser
    AppServices --> Services
    Services --> Domain
    Services --> Repository
    Domain --> ViewModels
    Domain --> Validation
    Repository --> UoW
    Repository --> Factory
    UoW --> EF
    Factory --> EF
    EF --> IP_DB
    EF --> HEIP_DB

    style UI fill:#e1f5ff
    style API fill:#e1f5ff
    style Parser fill:#fff3cd
    style Domain fill:#d4edda
    style Repository fill:#f8d7da
    style EF fill:#d1ecf1
```

### 資料流程圖

```mermaid
sequenceDiagram
    participant User
    participant ImportExcel
    participant Parser as ExcelToCommandParser
    participant AppService
    participant Validator
    participant Repository
    participant Database

    User->>ImportExcel: 上傳 Excel 檔案
    ImportExcel->>Parser: Parse(columnValues, headers)
    Parser->>Parser: Expression Tree 綁定
    Parser-->>ImportExcel: Command Objects
    ImportExcel->>AppService: ImportFromExcel(commands)
    AppService->>Validator: Validate(commands)

    alt 驗證通過
        Validator-->>AppService: ValidationResult.Success
        AppService->>Repository: BatchInsert(entities)
        Repository->>Database: SQL Bulk Insert (1000筆/批次)
        Database-->>Repository: Success
        Repository-->>AppService: Success
        AppService-->>ImportExcel: IResult.Success
        ImportExcel-->>User: 匯入成功訊息
    else 驗證失敗
        Validator-->>AppService: ValidationResult.Errors
        AppService-->>ImportExcel: IResult with Errors
        ImportExcel-->>User: 錯誤清單（列號、欄位、錯誤訊息）
    end
```

---

## 📁 專案結構

```
IP_Web.Git/
├── 📂 ImportExcel/                       # Excel 匯入應用程式
├── 📂 ExportExcel/                       # Excel 匯出應用程式
├── 📂 IP_Web.Domain.*/                   # 領域層（依子領域分專案）
├── 📂 IP_Web.Service.*/                  # 應用服務層
├── 📂 IP_Web.DataAccess.*/               # 資料存取層
├── 📂 Infrastructure*/                   # 基礎設施層
├── 📂 Tests/                             # 測試專案
└── 📄 IP_Web.sln                         # 主方案檔
```

詳細專案結構請參閱 [CLAUDE.md](CLAUDE.md)。

---

## 📖 快速開始

### 前置需求
1. 安裝 .NET Framework 4.8 Runtime
2. 安裝 Visual Studio 2019+（含 .NET 桌面開發工作負載）
3. 準備 SQL Server 資料庫並設定連線字串

### 建置與執行
```bash
# 還原 NuGet 套件
dotnet restore IP_Web.sln

# 建置專案
dotnet build IP_Web.sln --configuration Release

# 執行測試
dotnet test IP_Web.sln
```

### 執行應用程式
- 透過 Visual Studio：開啟 `IP_Web.sln` → 設定 `ImportExcel` 為啟動專案 → 按 F5
- 直接執行：`ImportExcel/bin/Release/ImportExcel.exe`

詳細使用說明與配置方式請參閱 [Implementation-principle.md](Implementation-principle.md)。

---

## 📚 架構文件

### 主要文件
- **[CLAUDE.md](CLAUDE.md)** - 架構概覽（中英對照版：[CLAUDE_zh-TW.md](CLAUDE_zh-TW.md)）
- **[CHARTER.md](CHARTER.md)** - 組織章程與核心價值
- **[PRINCIPLES.md](PRINCIPLES.md)** - 核心工程原則
- **[Implementation-principle.md](Implementation-principle.md)** - 實作原則與指引

### 詳細技術文件
- **[Layer-Details.md](Docs/Architecture/Layer-Details.md)** - 架構層級詳細實作（[繁中版](Docs/Architecture/Layer-Details_zh-TW.md)）
- **[Design-Patterns.md](Docs/Architecture/Design-Patterns.md)** - 設計模式完整指南（[繁中版](Docs/Architecture/Design-Patterns_zh-TW.md)）
- **[ImportExcel-Implementation.md](Docs/Architecture/ImportExcel-Implementation.md)** - Excel 匯入/匯出實作（[繁中版](Docs/Architecture/ImportExcel-Implementation_zh-TW.md)）

---

## 👥 協作規範

- 請先閱讀 [.github/copilot-instructions.md](.github/copilot-instructions.md)（適用所有貢獻者：人類與 AI）
- 受保護分支僅 `main` 與 `release/*`，禁止直接 `git push`（含 `--force` / `--force-with-lease`），請走 PR
- `.claude/settings.local.json` 已移出版控，請各自本機管理（以 `.claude/settings.template.json` 為範本）

---

## 📝 Change Log

### Version 2.0.0 - 2026-01-15
**變更類型：** 重大重構 - README 全面改寫

**主要變更：**
- ✨ **新增結構化內容**：目標、服務、功能說明、技術堆疊
- 📊 **新增架構圖表**：系統架構圖、資料流程圖（Mermaid）
- 📖 **新增快速開始指南**：建置、測試、執行步驟
- 🔗 **整合架構文件連結**：串接所有主要與詳細技術文件（含繁中版）
- 🗑️ **移除實作細節**：詳細代碼範例、錯誤排查步驟移至 Implementation-principle.md
- 🎨 **改善視覺呈現**：使用 Emoji 標記、表格、清單提升可讀性

**設計原則：**
- 高層次架構概覽（詳細實作參閱連結文件）
- 快速上手指引（詳細配置參閱技術文件）
- 保持簡潔（避免文件過長影響掃描效率）

**文件版本：** v2.0.0
**最後更新：** 2026-01-15

---

*本文件提供系統高層次概覽。詳細實作指引、設計模式、錯誤排查等技術細節請參閱上方「架構文件」章節連結。*
