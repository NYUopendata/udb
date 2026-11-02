# 獨立 CLI 架構與業務規則

## 建置與責任邊界

建議在同一 UDB repository 新增 `src/ulist-cli/IPWeb.Ulist.slnx`，產出獨立 `ulist` executable／publish 目錄。使用本機已確認的 .NET 10 與固定 SDK／套件鎖定檔；與 `src/cli/IPWeb.AccountingImport.slnx` 沒有 ProjectReference、命令註冊或共享 mutable runtime state。不修改相鄰 `ulist` 網站 repository。

| 元件 | 責任 | 允許依賴 |
|---|---|---|
| Ulist.Contracts | workbook／command／result／error 跨邊界資料契約 | 基礎型別 |
| Ulist.Domain | 身份、組織、聘任、學制、專長配對與具名規則 | Contracts 的穩定值契約或領域自身型別；不含 IO |
| Ulist.Application | 匯入、差異、查詢資料、書冊四個 use case；安排必要 IO 與交易 | Domain、Contracts、ports |
| Ulist.Infrastructure.Excel | 標準 workbook reader、錯誤 Excel writer | Contracts、Application ports、Excel library |
| Ulist.Infrastructure.SqlServer | 參照讀取、批次寫入、差異與投影 query、SQL transaction | Application ports、SQL driver |
| Ulist.Infrastructure.Documents | BookModel 到 GemBox DOCX | Contracts、Application port、GemBox |
| Ulist.Cli | 參數、DI composition root、stdout／exit code | Application＋adapter 組裝 |
| Python normalizer | 原始來源轉成標準 workbook 與 provenance | profile／JSON 契約、Excel readers，無 DB |

```mermaid
flowchart LR
  Raw[高教 XLS／技專 XLSX] --> Normalize[Python 來源轉換]
  Normalize --> Standard[標準 Excel＋manifest＋provenance]
  Standard --> Import[ulist import]
  Import --> Rules[列驗證／關聯解析／具名規則]
  Rules --> Write[單一 SQL 交易]
  Rules --> Error[匯入結果與錯誤 Excel]
  Write --> DB[(一覽表資料庫)]
  DB --> Diff[ulist expertise-diff]
  Diff --> DiffReport[差異 Excel]
  Diff --> QC[明示提交 QC]
  DB --> Material[ulist create-material-view]
  Material --> Query[(SYS_RPT_TEACHER_QUERY)]
  DB --> Model[ulist creat-book／BookModel]
  Model --> Doc[DOCX＋書冊 manifest]
```

四命令可獨立執行。`creat-book` 直接讀取選定一覽表 snapshot，不以 `SYS_RPT_TEACHER_QUERY` 完成當作必要條件；`import` 不觸發後三個命令。

## Kernal 參考的採用方式

ValueObject 的值相等、Enumeration、錯誤結果與規則命名可參考 Seed。不得直接參照開發者機器上的絕對路徑；實作時選固定 package 版本或固定 commit 的可重現來源建置。確認 Seed 的 net10.0、Contract 專案、Analyzer 套件供應及授權後再鎖定。

`DepartmentManagerCanNotBeEmpty.Apply` 是新版 Domain 公開操作；現有 Seed 規則介面是 `IsValid`。不為配合舊介面把所有業務塞進泛型 Validator：只有需要既有 validator pipeline 時才提供窄 adapter。業務處理永遠回具型別的結果，不傳 `Dictionary<string, object>` 當核心決策依據。

Seed `IUnitOfWork` 沒有明示 SQL transaction 控制；新版另由 `IUlistWriteSession` 保證一個 connection／transaction 涵蓋所有 bulk、錯誤表、batch receipt 與取號。不能把 `SaveChangesAsync` 當成已提供此保證。

## 公開責任契約

| 介面／操作 | 輸入 → 輸出 | 核心義務／禁止事項 |
|---|---|---|
| IStandardWorkbookReader.Read | workbook＋manifest → typed rows＋來源座標 | 精確契約，不接受原始 aliases，不丟列 |
| IReferenceCatalog.Load | 來源／期間 → 不可變字典快照 | 一次批次取得；零／多筆匹配明報 |
| OrganizationImportService.Prepare | rows＋字典 → ImportPlan＋issues | 組裝關聯及規則；不配置 DB 鍵、不 IO |
| ImportCoordinator.Execute | request＋ImportPlan → ImportRunResult | 協調寫入與結果產物，不重寫業務規則 |
| IUlistWriteSession.Commit | accepted projection＋issues＋identity → receipt | 全部表同交易；失敗全回滾，沒有部分成功偽裝 |
| ExpertiseComparisonService.Compare | current＋baseline snapshots＋policy → 結果集 | 只負責配對／比較，不在 catch 選擇分支 |
| IExpertiseReviewRepository.Save | 明確差異計畫 → QC receipt | 參數化、可重跑、不重複寫入 |
| TeacherMaterialService.Build | scope＋來源快照 → MaterialPlan | 三路投影、去重與篩選由獨立規則決定 |
| IMaterialRepository.ReplaceScope | MaterialPlan → receipt | 只替換選定範圍、同交易與新連線查核 |
| BookAssemblyService.Build | scope＋catalogs＋snapshot → BookModel | 章節、校序、代理與學制等業務格式 |
| IBookRenderer.Render | BookModel＋版型設定 → DOCX manifest | IO／排版；不得自行查 DB 或判斷學校資格 |
| IImportResultWriter.Write | immutable run result → Excel＋JSON | 不能改業務狀態；寫檔失敗不得回成功 |

完整 C# 宣告在實作工作項目中先固定，這份設計用輸入／輸出及義務約束，避免把原始碼塞進業務規格。

## 身份與狀態

- 學校身份：來源＋學年度＋學期＋批次＋校庫學校ID；學院／系／單位依上層身份加自身外部ID。
- 聘任身份：學校身份＋聘任層級＋所屬單位ID＋角色＋人員外部ID；來源列身份只供追蹤，替代人員ID須另外核定例外。不能全庫按姓名或教師ID去重。
- `ImportPlan` 負責預期的業務結果；persisted BatchReceipt 記錄已提交事實。Trace 不能代替兩者。
- 本輪建議的 batch identity 包含 workbook 語意 hash、來源清單、契約／字典／規則版本。相同 batch 重跑回 AlreadyImported；同業務範圍但不同內容預設衝突，不能偷偷 append 或覆蓋。
- 新增批次先為候選 `ACTIVE=N`，不自動改正式資料或通過檢核。現有學校／教師的發布另行處理。
- 多個來源組合可視為一個 ImportRun，內部身份仍保留來源。預期錯誤和有效列在同一受控結果集中，不以逐檔例外中斷後留下半批。

## 明示規則物件

每個物件提供可獨立呼叫的 `Apply`，回 `Passed / Violated / NotApplicable / Indeterminate` 與穩定 RuleId；不寫 DB、不讀 Excel、不寄信。`Indeterminate` 與業務不適用不能合併。規則清單明示順序和依賴，不用反射掃描的偶然順序。

| RuleId | 具名物件 | 輸入與目標 |
|---|---|---|
| UL-R01 | ParentOrganizationMustExist | 校／院／系／單位外部鍵，阻止孤兒關係 |
| UL-R02 | AppointmentIdentityMustBeUnique | 聘任身份；區分合法跨單位兼任與重複列 |
| UL-R03 | UniversityMustHaveFoundingHistory | 沿革集合；至少一創校事件 |
| UL-R04 | UniversityMustHaveMainCampus | 校區集合；空集合與缺校本部分開 |
| UL-R05 | DepartmentManagerCanNotBeEmpty | 系所主管及已確認的一般／不分系分類；依格式B11 |
| UL-R06 | CollegeManagerCanNotBeEmpty | 學院主管及不分院分類；依格式B10，不依系主管錯誤旗標 |
| UL-R07 | ContactFormatMustBeValid | Phone／Fax／Email 各自結果及 sentinel |
| UL-R08 | PersonNameMustBeReadable | 姓名空值／問號／HTML實體依明訂政策 |
| UL-R09 | ExpertiseMustBeReadable | 專長空值、未知值、疑似亂碼，不等同長度 |
| UL-R10 | ExpertiseMustFitStorage | 精確字元／UTF-16／DB長度界線；超限不截斷 |
| UL-R11 | RecruitingProgramMustHaveValidDuration | 招生狀態與學分／年限，未知不自動0 |
| UL-R12 | AgentMustHaveName | 代理旗標與代理人名稱一致 |
| UL-R13 | ReferenceCodeMustResolveUniquely | 學制、縣市、職級等零／一／多重匹配 |
| UL-R14 | TeacherRoleClassifier | President／V_President／Manager／Teacher 唯一分類 |
| UL-R15 | ExpertiseIdentityMustMatchUniquely | 本次／歷史配對的 0、1、多筆 |
| UL-R16 | MaterialRowMustBelongToScope | 查詢資料期間／批次／來源及候選／發布條件 |
| UL-R17 | BookUniversityOrderMustBeComplete | 校序完整、無重複、範圍一致 |
| UL-R18 | SourceRowEligibility | 技專離職教師、校區／系所類別來源限定排除，回Excluded及原因 |
| UL-R19 | UniversityCollectionMustBeComplete | 收集清單、招生學系、各系學制、學院及至少一師資 |
| UL-R20 | AdministrativeManagerCountMustBeSufficient | 12位或不足12但不少於去年；無歷史則Indeterminate |
| UL-R21 | ExpertiseMustMeetReportingLength | 35中文字的填報規則，與儲存容量分離；計數政策待鎖定 |
| UL-R22 | PublicationEligibility | 對內招生、停招與單位類別的呈現範圍；不刪原始資料 |

### DepartmentManagerCanNotBeEmpty 決策表

依 [格式分析](format-reference.md) 的主要業務邏輯B11及表8 G15修正舊候選決策表。表8收集範圍與不分系身份須先確定，不能靠名稱含「不分」猜測。

| 先決條件 | 已有系所主管 | 系所分類 | 結果 |
|---|---|---|---|
| 關聯或分類無法確認 | 任意 | 未知 | Indeterminate，回報資料缺口 |
| 資料完整且在主管表收集範圍 | 是 | 已知 | Passed |
| 資料完整且在主管表收集範圍 | 否 | 一般系所／學位學程 | Violated，ERROR_DEP_M／具名RuleId |
| 資料完整 | 否 | 已確認不分系 | NotApplicable於強制規則，另回建議填報提醒 |

不再把舊STATUS=Y當缺主管檢核的唯一先決條件。停招不呈現是另一條規則，不能以此掩蓋收集資料缺主管。學院主管同理依B10檢查，不依系主管旗標。技專分類缺失須由受控對照補足或回Indeterminate。是否阻擋候選匯入仍由IssueDispositionPolicy決定。

## 錯誤與交易

| 類別 | 處理 | DB結果 |
|---|---|---|
| workbook／批次結構錯誤 | 整批拒絕，產結果 | 零寫入、零取號 |
| 明訂來源排除 | Excluded＋原因與來源座標 | 不寫一般候選資料，結果／ledger保留處置 |
| 列型別／身份／關聯錯誤 | 該列拒絕；其依賴子列明示 ParentRejected | 合法可投影者進 WRONG／issue；不能造正常孤兒 |
| 業務品質 issue | 依鎖定政策保存候選＋SBR_IMPORT_ERROR | ACTIVE=N，不宣稱可發布 |
| 非預期 SQL／磁碟錯誤 | 非零 exit、技術錯誤 receipt | SQL 未提交則 rollback；已提交則明示 committed/report_pending |

對候選可匯入的品質錯誤維持舊作業用途；缺關聯、鍵或欄位型別則不能當正常列寫入。錯誤表沒有合適欄位的拒絕列留在 run result／Excel，不為湊數塞入不相容表。每個問題有 RowId、RuleId、severity、disposition、source coordinate、關聯身份與修正提示。

DB 與檔案不是同一交易：先產結果暫存並驗證可寫，再提交資料與持久化 receipt，最後原子發布檔案。若最後步驟失敗，回 `CommittedReportPending`，可依同 BatchId 重新產生報告，不能重新 insert。全部必要 IO 由協調者等待，不能用背景事件使結果提早成功。

## 資料量與效能

規劃樣本含高教系聘 sheet 45,229 列、技專系聘 24,684 列（含標題／尾端格式，非有效筆數）。reader 以順序讀取，字典與父關係建 hash index，按階段處理，不對每列查 SQL。大型資料可用 staging tables 或可控記憶體的 batch projection；同一 run 的交易／回滾義務不因分批 bulk 而放寬。

配對查詢避免姓名多重 join 造成乘積；先算 match cardinality。書冊先批次查詢建立 snapshot，避免每校每系 N+1。效能門檻由同環境基準量測後鎖定，不能捏造目前秒數或記憶體上限。
