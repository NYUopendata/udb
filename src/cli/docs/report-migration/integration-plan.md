# 業務盤點與 migration 及 CLI 整合方案

建議建立共用的業務表冊索引，將歷年來源、migration 工作項目、匯入 contract 與實際 CLI 程式串起來，再由這些關係產生統一 checklist。既有各類 checklist、contracts、驗收文件繼續承接各自的狀態與證據；統一 checklist 提供跨單位、跨年度的入口。

本方案已納入正式交付區。初版索引、來源profile及統一看板已建立；業務關係保持candidate，原始migration狀態及CLI行為未變更。後續業務審定、學生YAML轉換及來源版本驗收依批次執行。原始審閱材料保留於 `temp/excel-report-inventory/integration-review/`。

## 本次分析範圍與結果

分析來源包含先前 112、113、114 年的 Excel 盤點、學生／校務／會計 migration checklist、全部 CLI import contracts、`Program.cs`、CommandLine handlers、Importer，以及兩份 normalization 設定。另核對會計 checklist 引用的 115 年四份 Excel 是否在本機存在、其工作表名稱及 SHA256。

| 分析項目 | 核對結果 | 數量的意義 |
| --- | --- | --- |
| 歷年有效 Excel | 1,182 檔、2,670 工作表 | 11210、11310、11410 的交付資料目錄 |
| 業務來源清單 | 261 組 | 單位、報表類別、表冊名稱的組合，包含原始明細及名稱候選 |
| 跨單位名稱 | 126 組 | 去除單位後的名稱組合；還不是經業務審定的 migration 分母 |
| CLI import commands | 32 個 | 21 個學生 command、10 個會計 command、1 個校務 command |
| CLI import contracts | 33 份 | 學1-1與學2-1共用 command，但有不同 contract |
| Normalization mappings | 51 個 | 學生37個、會計14個；mapping存在不代表對應來源已驗收 |
| 現有待辦 | 11 個看板項目 | 學生10個與會計1個；其中兩個退學入口可能是同一業務 |
| 原盤點範圍外的既有來源 | 115 年會計4檔 | 全部在 `/home/cys/core/plan-work/115/會計處/` 找到 |

261 組業務來源與目前 CLI 的對照草稿分為：107 組已有相同業務表冊的 command 參照、3 組可連到現有 STUDB 待辦、146 組尚未找到已確認的本 CLI 對應、5 組名稱候選待確認。這是對照草稿的分類，不是完成率。對照依據包含公開編號、contract、實際路由及程式；同名來源仍要核對供應單位、表頭、資料期間及來源版本。

正式交付的完整對照在 [report-migration-matrix.xlsx](output/report-migration-matrix.xlsx)，包含261組業務對照、33份contracts對應的程式、全部54個原工作項目（其中11個待辦）、115來源補充及2,670個工作表觀測。原審閱版 `業務盤點與migration及CLI整合分析.xlsx` 保留在 `temp/excel-report-inventory/integration-review/`。

## 現有資料需要補上的關係

現在 checklist 以技術 slice 或指定 workbook 為單位。它能記錄實作與驗收，但缺少跨年度業務來源總覽。業務盤點則有單位及表冊名稱，尚未定義來源工作表如何進入哪一個 slice，及哪些業務報表由匯入資料衍生。

因此需要把「來源出現」、「業務身分已確認」、「程式完成」與「來源版本驗收完成」分開。各年度的一份 Excel 不能只因表冊同名或某個 command 已完成，就繼承其他來源的 `CLI_DONE`。

| 實際情況 | 整合時的處理方式 |
| --- | --- |
| 學1-1與學2-1共用 `student-stat-student-statistics import` | 保留兩個業務 contract／工作項目，共用一個程式入口；由來源profile及normalization區分 |
| 學2-2沒有獨立原始sheet或importer | 記錄為學2-1匯入結果的衍生表冊，連結其view與derived驗收 |
| 學6、學7、學8共用SIRD修讀情形匯入 | 三張業務表冊各有report身分，指向同一個slice及command |
| 技專與高教提供同一張表冊 | 來源profile分開，保留各自工作表編號、表頭及年度；不因同名合併來源驗收 |
| 財1-4與財2-4共用 `web-address import` | 共用技術入口，分別連結國立與私立業務表冊及source profiles |
| `financial-situation import` 同時處理國立財1-6及私立CPA查核財2-9 | 必須保留public與private profile、不同worksheet及各自驗收範圍 |
| 財2-9的「尚需追蹤名單1」和主表共用target | 子表仍是 `CLI_PENDING`／`DOMAIN_DECISION`，不繼承主表完成狀態；「尚需追蹤名單」保留 `SUPPORT_ONLY` |
| 校17使用 `teacher-teaching-ratio import` | 依業務定義歸在校務類，command名稱不是報表類別的分類依據 |
| 第二階段目錄含高教司、技職司、會計處 | 保留第二階段檢視分類；實際供應單位另欄記錄，避免同一交付被混成獨立機關 |

未明載於contracts或closeout證據的衍生表，不自動標記已完成。例如學1-2、學3-6、學2-5等可能有衍生關係，仍需逐一追到legacy view／查詢及驗收依據。

## 建議的資料模型

保留五個身分，各自使用穩定識別碼，而不是以中文名稱或Excel檔名作唯一鍵。

| 身分 | 必要內容 | 用途 |
| --- | --- | --- |
| 業務表冊 report | report ID、類別、公開編號、名稱、適用期間、輸出粒度 | 回答業務要哪張表；既有JSON report ID可沿用，已確認的legacy名稱另設alias |
| 來源格式 source profile | profile ID、供應單位、交付分類、來源sheet aliases、表頭形狀、normalization ID、允許期間 | 回答哪種來源可以供這張表使用；第二階段保留交付分類 |
| 來源版本 source instance | relative path、SHA256、sheet literal、交付年度、資料學年學期、原始標記、觀測日期 | 區分同名不同年度、批次、修正版；由掃描工具生成 |
| Migration 工作項目 | 現有checklist項目ID／參照、contract ID、狀態及驗收證據參照 | 保留目前已完成與待辦的權威資料；一個command可對應多個工作項目 |
| CLI 實作 | contract command、Program路由、handler、Importer、pipeline／reader、persistence、connection role、database／schema／target tables | 從既有contracts及原始碼擷取，讓業務表冊能追到實際程式；未明載的DB資訊保留待核對 |

主要關係是「來源版本符合來源profile → 供應業務表冊 → 對應migration工作項目 → 由contract指定command → 實際程式」。它允許多對多，並將 `direct_import`、`shared_import`、`derived_output`、`support_only`、`candidate` 關係明確標示。

同一份source sheet可供多張report使用；一張report可接受多個profiles；同一個工作項目可產生多張report；一個command可實作多個contracts。正式對應必須有人審定及證據參照，掃描與名稱比對只產生候選。

## 建議的檔案與權威分工

先增加兩份資料文件；程式路徑、原始檔清單及Excel檢視均生成，不建立第二套手寫清單。

| 建議位置 | 維護責任 |
| --- | --- |
| `src/cli/docs/report-migration/report-registry.yaml` | 業務表冊身分與alias；report、source profile、migration項目間的已確認關係及derived依賴 |
| `src/cli/docs/report-migration/source-profiles.yaml` | 已確認來源格式、單位、交付分類、sheet aliases、normalization bindings及適用範圍 |
| 現有各family checklist與其機器可讀資料 | Migration狀態及原始驗收證據；整合索引只引用，避免重抄CLI_DONE |
| 現有 `contracts/*.contract.yaml` | command、options、pipeline、target及其已宣告來源格式的技術契約 |
| `Program.cs`及handlers | 可執行路由與真正的實作入口；generated索引需驗證與contract一致 |
| Generated `observed-sources.jsonl` | 每份Excel及工作表的觀測資料、版本與原始標記 |
| Generated `report-migration-checklist.md`及Excel | 使用者的統一入口，從上述資料產生，提供單位、類別、年度、進度與程式查詢 |

來源根目錄採alias＋相對路徑。本機、OpenInfo掛載及115會計資料都可各自綁定根目錄；不可把 `/home/cys` 路徑寫成必須存在的環境設定。保留原始sheet名稱，包括空白；alias規則必須宣告，不讓字串trim暗中改變選sheet行為。

學生checklist目前是Markdown，會計及校務已有YAML。因此第一批索引先引用現在的權威位置；後續把學生看板補為YAML並保留35個原始項目及closeout證據，再由它生成Markdown。會計與校務的YAML／Markdown差異也要先核對，以免轉換時遺失欄位或改寫狀態。

## 統一 checklist 的欄位

主檢視以使用者要求的三欄開頭，展開其他資訊時仍保持業務名稱為入口。

| 欄位 | 顯示內容 |
| --- | --- |
| 單位、報表類別、表冊名稱 | 前三欄；第二階段可作交付分類查詢，另保留真正供應單位 |
| 公開編號／來源編號 | 分欄顯示，避免把高教「學26」當公開「學26」 |
| 歷年來源 | 112、113、114與既有115的交付紀錄；交付年度與資料年度分開 |
| 來源版本與格式 | 路徑、sheet、SHA256、source profile、normalization ID及X／待補等標記 |
| 對應類型 | direct、shared、derived、support或candidate |
| Migration工作項目及狀態 | 連回原checklist與contract，未納入看板者顯示「尚未盤入migration」 |
| CLI command與程式 | 完整command、handler及Importer，可再追到reader／pipeline／persistence |
| Target／derived view | 保留connection role、database、schema及table／view參照；匯入表與業務輸出view分開，不能用target相同當完成的證據 |
| 此來源版本驗收 | 具體版本與profile的驗收結果及日期；沒有證據就顯示未驗收 |
| 缺口與下一步 | 尚缺來源、identity、profile、legacy對照、實作、驗收或業務決策 |

統計分為「業務對應涵蓋率」、「已納入工作項目的完成率」與「來源版本驗收涵蓋率」。不用261檔名／單位組合、126名稱或32commands當成同一個migration分母。還沒納入看板的146組對照項目，也不能一律改成CLI_PENDING。

## 可直接追到程式的例子

| 業務／來源 | Migration／對應類型 | 現有command | Handler及Importer |
| --- | --- | --- | --- |
| 統計處學1-1在學生 | `student.stat_student_statistics.import`，直接匯入 | `ipweb-import student-stat-student-statistics import` | `CommandLine/StatStudentStatisticsCommand.cs`、`Student/StatStudentStatisticsImporter.cs` |
| 統計處學2-1畢業生及derived學2-2 | `student.stat_graduate_student_statistics.import`，共用入口／衍生 | `ipweb-import student-stat-student-statistics import` | 同一handler與Importer，使用graduate來源profile及normalization |
| 技專／高教學6、學7、學8 | `student.sird_study_situation_statistics.import`，三張表共用slice | `ipweb-import student-sird-study-situation-statistics import` | `CommandLine/SirdStudySituationStatisticsCommand.cs`、`Student/SirdStudySituationStatisticsImporter.cs` |
| 技職司／高教司校17 | `school.teacher_teaching_ratio.import` | `ipweb-import teacher-teaching-ratio import` | `CommandLine/TeacherTeachingRatioCommand.cs`、`School/TeacherTeachingRatioImporter.cs` |
| 會計財1-4、財2-4 | `accounting.web_address.import`，國立私立共用入口 | `ipweb-import web-address import` | `CommandLine/WebAddressCommand.cs`、`Accounting/WebAddressImporter.cs` |
| 學基庫休學追蹤 | 現有 `StudbFllowUpOfStudentStatus`，CLI_PENDING | 尚無已確認本CLI command | Legacy `ImportExcel/OpenData/Student/FrmStudbFllowUpOfStudentStatus.cs` |

程式路徑皆以 `src/cli/src/IPWeb.AccountingImport.Cli/` 為前綴。完整33份contract的handler、Importer、相關組件及target參照可在附表查詢。

## 分析中確認的差異

### 本機來源與驗收來源的版本

學1-1 contract 記錄的統計處PART3為9,103,351 bytes，SHA256為 `bea45b2ce8aef7b1c836d563f604c7cde383ae881da007dcd2924cc8cb45d9b1`。本機114交付目錄的PART3為9,065,265 bytes，SHA256為 `91d333b6f64e07ea3e9817daab3d364fefd6f154b4e2ac3b829d6eb5ed1c2045`。

這只能證明檔案bytes不同，不能據此判斷資料值是否不同或哪一份有錯。兩份來源需比較sheet、headers、期間及相關資料列，再決定是否屬同一accepted profile、是否有必要重跑驗收。整合索引要把既有slice完成與目前來源待核對並列。

### 115 年會計來源

現有會計看板13個已完成來源項目及1個DOMAIN_DECISION待辦，對應115年四份workbooks，並不是112至114全部會計表冊的完成紀錄。本機四份檔案都已找到，因此統一索引必須以「盤點來源與既有migration來源的聯集」建構，保留115來源的原始範圍。

115資料的交付年度與其內部113、114年度財務查核資料也要分開。這次只有確認檔案、工作表及檔案hash，尚未重新執行驗收。

### 機器可讀 contract 的語法

`student-sird-study-situation-statistics.contract.yaml`第270行的未引號反引號字串，無法通過PyYAML標準讀取。本次對照僅分段讀取有效的context及command區塊，並在附表保留完整檔案讀取失敗；沒有把它列為合法contract。

正式產生統一索引前，要修正語法並執行既有contract/schema檢查。這屬文件格式修正，不需要更動業務行為或先重寫CLI。

### 新來源線索與待辦身分

技專114第三次資料中的 `校務類/result.xlsx` 有助學措施類別、補助人次及教育部／學校自籌經費欄位，是現有SIRD學生補助待辦的候選線索。仍需逐欄對照legacy後才能正式綁定。

STUDB退學追蹤的兩個legacy入口指向同一候選來源與target；要先確認是兩個業務或重複入口。SIRD宿舍與統計處校8／校9維持不同業務，不因名稱相近而合併。

## 建議執行順序

| 批次 | 具體工作 | 完成條件 |
| --- | --- | --- |
| 1 核定業務身分與關係 | 審閱261組來源、derived關係、115補充、名稱候選、來源單位差異與未納入migration項目 | 每筆來源都有已確認業務、candidate或support歸屬；不靠檔名直接決定實作狀態 |
| 2 建立對應索引 | 增加兩份registry/profile文件，綁定現有工作項目及contracts；修正contract語法，補學生YAML | 32commands／33contracts均可追溯；學生35項、會計18項、校務1項原狀態與證據不丟失 |
| 3 產生統一 checklist | 產生Markdown、Excel及business／年度／command反向查詢；更新現有README與各family看板連結 | 同一report能查全部來源與實作；從任一command能反查全部業務表冊；generated狀態與權威資料一致 |
| 4 逐來源版本驗證 | 先核對114既有完成slice的本機檔，再抽選112／113與115profile回放，按缺口建立工作項目 | 每個accepted source variant有shape、期間、資料列及持久化／derived parity證據；未測版本保留未驗收 |

新CLI開發依已確認的業務缺口逐批排定。階段1至3先完成索引與可追溯性；階段4驗證來源覆蓋。表冊名稱不清、DOMAIN_DECISION或來源尚未確認的項目，維持原始阻塞原因。

## 整合驗證要求

- 每份來源instance能追到原檔及原始sheet，含隱藏、X、未提供、已刪除與support標記。
- 來源年度、資料年度、實作完成與驗收範圍分別保存；沒有對應證據不得跨年度複製完成狀態。
- 所有已綁定contract的command在Program與handler存在；Importer及target參照可驗證。
- 每個derived report有producer工作項目、view／計算依據及其驗收參照，沒有獨立來源時明確顯示。
- 國立與私立、統計處與學基庫、SIRD與STAT、第二階段與實際供應單位都不因名稱或target相同而混合。
- 共用command與source profile均支援反查；沒有command的業務仍留在索引中。
- 掃描工具與schema只檢查事實、參照及結構；候選業務對應由審閱確認。

## 本次已產出的審閱材料

- `業務盤點與migration及CLI整合分析.xlsx`：261組業務對照、33份contract的程式路徑、11個待辦、115來源補充與限制。
- `業務盤點-migration-CLI對照草稿.csv`：可篩選的完整主清單。
- `cli-contract-map.json`：程式與contract的可追溯資料。
- `analysis-facts.json`：分析統計與YAML讀取問題。
- `proposed-registry.example.yaml`：用學1-1、學2-1及derived學2-2示範關係；為草稿，不是active registry。

本次交付完成正式registry、observed profiles及看板產生工具；業務核定、contract語法修正、學生看板YAML化與來源回放仍列為後續工作，不視為已完成。
