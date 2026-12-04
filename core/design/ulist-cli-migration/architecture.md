# 獨立 CLI 架構與業務規則

規則權威依 [程式碼優先與已確認決定](code-priority-decisions.md)：使用者明確調整優先，其餘以執行程式為主，文件僅參考。

## 建置與責任邊界

建議在同一 UDB repository 新增 `src/ulist-cli/IPWeb.Ulist.slnx`，產出獨立 `ulist` executable／publish 目錄。使用本機已確認的 .NET 10 與固定 SDK／套件鎖定檔；與 `src/cli/IPWeb.AccountingImport.slnx` 沒有 ProjectReference、命令註冊或共享 mutable runtime state。不修改相鄰 `ulist` 網站 repository。

| 元件 | 責任 | 允許依賴 |
|---|---|---|
| Ulist.Contracts | workbook／command／result／error 跨邊界資料契約 | 基礎型別 |
| Ulist.Domain | 身份、組織、聘任、學制、專長配對與具名規則 | Contracts 的穩定值契約或領域自身型別；不含 IO |
| Ulist.Application | 匯入、差異、查詢資料、書冊四個 use case；安排必要 IO 與交易 | Domain、Contracts、ports |
| Ulist.Infrastructure.Excel | 標準 workbook reader、錯誤 Excel writer | Contracts、Application ports、Excel library |
| Ulist.Infrastructure.SqlServer | 參照讀取、批次寫入、差異與投影 query、SQL transaction | Application ports、SQL driver |
| Ulist.Infrastructure.Documents | BookModel 到指定版型 DOCX | Contracts、Application port、DocumentFormat.OpenXml |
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

## 共用欄位primitive

固定規格與驗證採不可變class參考型別，詳細見 [primitive-design.md](primitive-design.md)。各表共用AcademicYear、ImportSection、StatCode、YesOrNo、Contact、ExpertiseText等；factory回typed值及問題，原始座標另留provenance。值相等不等於教師去重。零學分／年限、代理及主管必要性維持具名業務規則，不塞進通用primitive。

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
| ExpertiseComparisonService.Compare | current＋baseline snapshots＋policy → 結果集 | 只按legacy欄位條件比較資料列，不建立跨期人員身份 |
| IExpertiseReviewRepository.Save | 明確差異計畫 → QC receipt | 參數化、可重跑、不重複寫入 |
| TeacherMaterialService.Build | scope＋來源快照 → MaterialPlan | 三路投影保留每個來源教師列；字典／學制條件按程式，避免技術join重複 |
| IMaterialRepository.ReplaceScope | MaterialPlan → receipt | 只替換選定範圍、同交易與新連線查核 |
| BookAssemblyService.Build | scope＋catalogs＋snapshot → BookModel | 章節、校序、代理與學制等業務格式 |
| IBookRenderer.Render | BookModel＋版型設定 → DOCX manifest | IO／排版；不得自行查 DB 或判斷學校資格 |
| IImportResultWriter.Write | immutable run result → Excel＋JSON | 不能改業務狀態；寫檔失敗不得回成功 |

完整 C# 宣告在實作工作項目中先固定，這份設計用輸入／輸出及義務約束，避免把原始碼塞進業務規格。

## 身份與狀態

- 學校身份：來源＋學年度＋學期＋批次＋校庫學校ID；學院／系／單位依上層身份加自身外部ID。
- 人員記錄：BatchId＋SourceRowId，每個來源列獨立產內部鍵；外部ID只保存來源資訊，不作教師去重或跨期合併鍵。同ID／同名／相同內容的不同列都保留。
- `ImportPlan` 負責預期的業務結果；persisted BatchReceipt 記錄已提交事實。Trace 不能代替兩者。
- 本輪建議的 batch identity 包含 workbook 語意 hash、來源清單、契約／字典／規則版本。相同 batch 重跑回 AlreadyImported；同年度／來源／section的新內容建立修訂BatchId，明示replace-batch保留舊批與人工紀錄；未指定替換則回Conflict。
- 新增批次先為候選 `ACTIVE=N`，不自動改正式資料或通過檢核。現有學校／教師的發布另行處理。
- 多個來源組合可視為一個 ImportRun，內部身份仍保留來源。預期錯誤和有效列在同一受控結果集中，不以逐檔例外中斷後留下半批。

## 明示規則物件

每個物件提供可獨立呼叫的 `Apply`，回 `Passed / Violated / NotApplicable / Indeterminate` 與穩定 RuleId；不寫 DB、不讀 Excel、不寄信。`Indeterminate` 與業務不適用不能合併。規則清單明示順序和依賴，不用反射掃描的偶然順序。

| RuleId | 具名物件 | 輸入與目標 |
|---|---|---|
| UL-R01 | ParentOrganizationMustExist | 校／院／系／單位外部鍵，阻止孤兒關係 |
| UL-R02 | SourceRecordMustRemainIndependent | 每個來源教師列獨立；同次操作重送保護不等於按人員去重 |
| UL-R03 | UniversityMustHaveFoundingHistory | 沿革集合；至少一創校事件 |
| UL-R04 | MainCampusCanNotBeEmpty | I30使用者核定修正：每校可匯入校區至少一筆分類代碼0；沒有時記「無校本部」品質問題，與公函Y／N及缺全部校區分開 |
| UL-R05 | DepartmentManagerCanNotBeEmpty | 無Manager且任一學制Stop=Y、類別為一般系所或院設班別/學位學程；依程式 |
| UL-R06 | CollegeManagerCanNotBeEmpty | I32核定：無院主管＋院內至少一系有STATUS=Y學制＋名稱不含不分院；不依賴系主管缺漏或學制單位類別 |
| UL-R07 | ContactFormatMustBeValid | Phone／Fax／Email 各自結果及 sentinel |
| UL-R08 | PersonNameMustBeReadable | 姓名空值／問號／HTML實體依明訂政策 |
| UL-R09 | ExpertiseMustBeReadable | 專長空值、未知值、疑似亂碼，不等同長度 |
| UL-R10 | ExpertiseMustFitStorage | 精確字元／UTF-16／DB長度界線；超限不截斷 |
| UL-R11 | ImportDurationValidation | Stop=Y的0學分／年限按FrmRptQueryImport記issue，保留legacy檢查位置 |
| UL-R12 | ActingManagerUsesOwnName | 使用者指定代理旗標為是時，代理姓名即本列教師姓名 |
| UL-R13 | LegacyReferenceFirstMatch | Public學制／縣市查詢取快照首筆，缺值回空；多筆另揭露候選及所選鍵，不自行改成拒絕 |
| UL-R14 | TeacherRoleClassifier | President／V_President／Manager／Teacher 唯一分類 |
| UL-R15 | ExpertiseDifferenceSelection | legacy資料列join與比較條件；多筆保留組合，不做長期身份或去重 |
| UL-R16 | MaterialRowMustBelongToScope | 指定年度／來源／section／BatchId；不增加校稿／正式選擇 |
| UL-R17 | BookUniversityOrderMustBeComplete | 校序完整、無重複、範圍一致 |
| UL-R18 | DurationErrorReportEligibility | 依GetEduSystemInfoError的Additional／系名／Comment排除條件，另揭露NULL影響 |
| UL-R19 | LegacyUniversityValidation | 僅遷移程式實際執行的校級檢查；文件新增規則另列差異 |
| UL-R20 | PostalCodeMustHaveSixDigits | 使用者指定6碼數字文字，保留前導零 |
| UL-R21 | ExpertiseMustMeetReportingLength | 使用者指定中文／標點1、英文0.5，上限35；不截字 |
| UL-R22 | BookRowSelection | 依ExportDoc實際條件選取；只將版本硬編碼改成section |
| UL-R23 | UrlMustBeReachable | 全部標準網址欄位批次HTTP檢查，結果與品質處置分開；詳[網址檢查](url-accessibility.md) |
| UL-R24 | UniversityTeacherCanNotBeEmpty | 每校至少一名已接受的校聘／院聘／系聘Teacher；主管、WRONG及拒絕列不計，缺少時產一筆校級「學校無任何師資」品質問題 |
| UL-R25 | CollegeSchoolFieldsMustBeNone | 沿用舊分類Col的學校，其正常衍生學院識別碼與名稱須皆為「無」；每個不符學院一筆品質問題，保留原值與關聯 |
| UL-R26 | HtmlEncodingMustBeAbsent | 全部標準資料欄在轉型與關聯前掃描；命中核定HTML編碼形式即逐欄列錯並拒絕來源，不解碼。詳[規則契約](html-encoding.md) |

### DepartmentManagerCanNotBeEmpty 決策表

以FrmRptQueryImport的實際條件為主，撤回P4依文件改成無條件必填的決策表。

| 系主管 | 任一學制符合Stop=Y且指定類別 | 結果 |
|---|---|---|
| 存在 | 任意 | Passed |
| 不存在 | 是 | Violated／ERROR_DEP_M；系主管結果不參與院主管判斷 |
| 不存在 | 否 | NotApplicable |
| 前置資料無法解析 | 無法求值 | Indeterminate，屬技術資料缺口，不假冒已知合法值 |

類別集合為「一般系所」「院設班別/學位學程」。來源未供值時須重現reader及模型的空值結果，不把文件要求變成新條件。I32依使用者核定，學院直接按其已接受學系／學制的STATUS=Y判斷是否仍招生，不再累積缺系主管旗標；全停招、不分院或已有院主管不產ERROR_COL_M。已指定的IssueDispositionPolicy決定候選寫入。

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

比較保留legacy條件形成的資料列組合並記錄基數，不因同名去重；查詢產製須避免多學制帶來的非來源重複。書冊先批次查詢建立 snapshot，避免每校每系 N+1。效能門檻由同環境基準量測後鎖定，不能捏造目前秒數或記憶體上限。

## I6接線狀態

PrepareImportService協調兩個批次查詢；ImportCandidatePlanner串接型別解析、父參照、17表投影、storage contract及Domain規則。DatabaseCandidate的欄位字典僅作SQL投影邊界，品質規則使用TeacherQualityInput、TelecomNumber及具名Apply，不將字典當領域規則介面。新增TeacherImportQuality、CampusImportQuality、OrganizationContactQuality、UniversityImportQuality及ProjectedCampusMustKeepSingleDelivery；既有院系主管／年限規則直接復用。

Public查詢實際有多筆學制碼，I6撤回UL-R13名稱暗示的全面唯一拒絕；回到原碼首筆行為並封存每批字典與候選診斷。目標期間與校區歷史期間仍不得模糊。空文字儲存格在欄位投影中對應舊reader的空字串；原始null保留於來源，不任意變成`-`或數字0。

未完成的寫入協調／receipt／重送及其餘命令仍依上列責任契約繼續，不能以validate成功取代提交證據。
