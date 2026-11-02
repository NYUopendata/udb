# SH01-RelatedRatio SOP 前置審查

日期：2026-10-02。分支：`refactor/accounting`。基線：`a01e3800a8057868cd6c34789d9d00c9185ce864`。

狀態：VERIFIED；程式與驗收本地提交 `eab0f92ba2afefd272ded8766fb39fdf4ef1d9e3`，未push。以下前置初查保留時序；來源到位、契約三輪、red、實作、架構 gate 與 acceptance 已依序執行，最新事實見末節及 related-ratio/acceptance-facts.json。

## 範圍與順序

只處理 `RelatedRatio`／財1-5。其餘四條 Shape 拆分、十個 parser 審查、lookup 選項與 mixed-write materialization 各自走 SOP，不沿用本項的完成判定。前一項未關閉全部必要 gate、提交及更新 handoff 前，不開始下一支 importer。

依據：`src/cli/docs/shared-workbook-normalization/migration-sop.md` 1.19.0、`src/cli/docs/shared-cli-runtime/infrastructure-seed-pipeline-migration-sop.md` 1.3.0。既有 runtime handoff 的「兩條 direct、八條 adapter」為歷史狀態；本次基線十條均已 direct，不再次遷移 executor。

## Failure baseline 與 root cause matrix

本回重新執行 `test run` 的完整 `src/cli/IPWeb.AccountingImport.slnx` 基線：1621 passed、0 failed、1 skipped（正式 DB 連線測試）。既有測試全綠不代表角色符合 SOP。

| 缺口與證據 | Contract action | Test action |
| --- | --- | --- |
| `RelatedRatioApplyBusinessRulesStage.Execute` 建立四個 `RelatedRatioRow`；Shape 只包裝 batch | Rules 保留來源粒度，Shape 擁有固定四列展開 | Rules 筆數與 readonly 具名欄位 technical guard；Shape 全欄有序值測試 |
| Rules 原 N→4N、Shape 原 4N→4N；新職責會影響 public trace counts | 明訂 N→N、N→4N；其餘 summary、issue、write plan 與 schema 不變 | 兩來源列的公開 trace 筆數，不能只驗 stage 名稱 |
| 現有 functional tests 缺乏錯誤優先序及跨列錯誤證據 | 鎖定既有 GetRequired／lookup／parse 順序與 no-partial-commit | 針對缺值、lookup 失敗、多個非法 ratio、多列錯誤分開測試 |
| 真實115來源與既有 normalized corpus 不在本機 | 不得套用 EF01 metadata-only 豁免；same-source replay 仍必要 | 真實 normalization→JSON／MSSQL ordered values、numeric sums、sequence 待來源到位 |

## 預期設計草案

```mermaid
flowchart LR
  V[Validate: source workbook] --> R[Rules: N readonly business rows]
  R --> S[Shape: ordered 4N ratio rows]
  S --> P[PrepareWrite: unchanged write plan]
  P --> C[Commit: unchanged persistence port]
```

Rules business record 包含來源列號、年、資料來源、學校代碼／key，以及四個具名 decimal 比率；不得重用 raw DTO 或 persistence model。Shape 不查 DB、不重新解析字串、不做驗證／四捨五入，只按來源順序展開 TotalIncome、Debts、Quick、CashFlow。

保留規則：先完成 ReadRawRow 的所有必要欄位擷取（Year、UniversityId、四 ratio），再 NormalizeID、Resolve、ParseYear、四 ParsePercent。每列只收首個 AccountingImportException；跨列依來源順序收集並繼續後列。其他例外維持 fail-stop；只要有 issues 就不得 commit。百分比 rounding、header100 倍率、lookup predicate、PrepareWrite 配序與暫存 key、JSON／SQL 內容不改。

Public trace 的角色筆數是明示變更，不用假造 4N 維持舊數字。契約修訂前不得實作。

## QA packet 草案

GWT：合法來源應產生相同順序、學校、年度及四種財務比率；非法來源應保留原錯誤优先序並阻止全部寫入。角色內部型別、筆數與依賴屬 technical guard，不包裝成商業需求。

| Case | Arrange／Act／Assert | 類型 |
| --- | --- | --- |
| T01 | 兩列不同學校／年度／比率；Rules；得到兩筆具名 readonly business rows，無 target ratio row | technical red |
| T02 | 兩筆 business rows；Shape；逐欄比對八筆，來源順序與四 ratio 順序不變 | technical red |
| T03 | 兩列合法 workbook；import；Rules 2→2、Shape 2→8，其他 stage 順序及準備筆數不變 | observable red |
| T04 | CashFlow 空白且 Year 非法；import；先 MissingCellValue 且零 lookup | behavior control |
| T05 | 完整欄位、lookup 拋含兩Issues的 AccountingImportException、Year 非法；import；兩lookup issues皆保留且優先 | behavior control |
| T06 | 同列多個非法百分比；import；只收第一個百分比錯誤 | behavior control |
| T07 | 多列非法值，含後續合法列；import；issues 保持來源序，後列仍 lookup | behavior control |
| T08 | 前列合法、後列非法；import；persistence 呼叫為零，不得提交前列 | side-effect control |
| T09 | allocator 非零起點且 write-plan index0；Commit；SQL RPT_SEQ 等於配置key減1 | persistence red |
| T10 | 配置key=2147483648→RPT_SEQ2147483647成功；key2147483649／0在bulk前失敗。此為adapter邊界，不宣稱shared allocator可產生全部邊界值 | capacity red/control |
| T11 | DataTable schema；逐欄檢查；13欄NOTNULL、字串長度、CLR型別及順序對齊DDL | schema red |
| T12 | 後列超長；Commit；零bulk與零commit。NOT NULL約束另由T11核對 | materialization red |
| T13 | 同46列來源兩輪；MSSQL；368列全欄／序號／numeric核對，JSONwriteplan不變 | real acceptance |
| T14 | 本地真實 DB 故意撞PK或後列materialization失敗；adapter；全列與SEQ回滾 | real rollback |

保留現有百分比格式／rounding、legacy100 header、write-plan 欄位測試；先盤點再新增，避免重複測試。QA planner 尚未核准本 packet；本回沒有宣稱 red 已執行。

## Conditional high-risk guardrails 初判

- Materialized header matrix：apply。現行 mapping 鎖定九欄 wrapped header；來源缺失，待實際 materialized matrix 與 checksum 複核。
- Totals／subtotals：provisional skip。已讀 legacy 與 mapping 僅四比率，沒有新增 total 欄需求；待真實 workbook 確認，不認列 final skip。
- Derived companion summary：skip。legacy、現行 contract、persistence 只有 ACCOUNTING_RELATED_RATIO，無 companion summary 寫入。
- Identifier／text：apply。保留 UniversityCode／既有 parser，以 lookup snapshot 與逐欄 parity 檢驗，不新增字串轉換。
- Bootstrap run-dir precedence：apply。只能用隔離 DB 與明示 local override；不得使用 root 設定指向正式庫。

## 來源 readiness

歷史來源：`/home/cys/計畫工作/115/會計處/(2階)(會計國立-昱宏)財1-4至財1-6-給二科(115.04.20).xlsx`，sheet 財1-5。歷史報告記載46列→184列，但不是本回執行結果。

本回檢查：lsblk 沒有 USB 磁碟；`/home/cys/計畫工作`、`/home/cys/core/plan-work` 不存在；core／掛載目錄未找到相符 workbook。Repository 的106年下載版確實存在，但 sheet 為 Current、八欄、兩列標題／header，與現行九欄／財1-5 mapping 不同。不得改名或悄悄修改 mapping 當作115來源。替代來源需另審 source profile／provenance，不在本批自動擴張。

Source acceptance：NOT_RUN。Schema comparison、slice bootstrap、before／after same-source replay 皆未完成。本項不得升格 VERIFIED，不改歷史 CLI_DONE，也不開始下一 importer。已向使用者詢問來源位置／接回 USB。

## 審查紀錄

獨立 reviewer：`related_ratio_sop_review`。Round 1：

- PO-perspective：PASS_WITH_CONDITIONS，僅 agent 代理業務觀點，不代表真人 PO 核准；明示 trace counts 變更，保留 source／target 行為。
- Architecture：PASS_WITH_CONDITIONS；source-grain business record→pure Shape 合理，不新增 parser／lookup／persistence 旁路。
- QA planner：NEEDS_PACKET；須補 T01–T08 所列精確 coverage 並審查重複性。

Round 2／3 contract review、QA packet approval、red、implementation、fresh Roslyn 預期／實際／差異圖、green、schema／bootstrap／source acceptance、三輪 QA gate、commit 與新 handoff 均待完成，不能將本輪當三輪。

## 來源到位與追加根因

使用者指出新路徑 `/home/cys/external/plan-work/115/會計處/` 後已找到原115來源。Normalization成功：46列，data checksum `7dffe95f23d26734fafc5173a49152a51a014a1ddf4413d0bee7abc95ad6f796`，與歷史相同；raw SHA256 `838297b9046a6fdd6b10f18651b0204e45952ed187485829e9971f8e2d28dc6a`。九欄header已通過既有mapping，source保持唯讀。先前 WAITING_SOURCE 已解除。

真實基線：新建 `udb-acceptance-accounting-sh01`（loopback14337），DB `IPWEB_ACCOUNTING_SH01_RELATED_RATIO`；core operation套用既有正式reference snapshot及documented ERD target，8 tables readiness PASS。重構前JSON46→184、空schoolkeys0；MSSQL第一輪184列全欄PASS，RPT_SEQ總和16836、ACCOUNTING_PERCENT總和22844.56、SEQ184。第二輪PK碰撞失敗，rowcount與SEQ均回滾維持184。原始產物位於 `src/cli/.local/accounting-sh01-related-ratio/`，不提交資料列／密碼。

追加root cause：SQLadapter將每批writeplanindex當PK；契約action為persistence2.0的same-transactionallocatedkey減1checkedInt32，tests T09/T10/T13/T14。DataTable預設nullable且string無限長與13欄NOTNULL DDL不同；契約action為schema constraints，tests T11/T12。這些修正須與Shape一起review後才red/fill，不再宣稱所有persistencebehavior不變。

Dependency inventory：SYS_B_UNIVERSITY與OPENDATA_B_SBRD_UNIVERSITY_MTL為DapperUniversityQueryService實際lookup，SYS_SEQ為allocator，ACCOUNTING_RELATED_RATIO為target；其餘4表僅baseline readiness。Reference schema/rows採既有formal snapshot（來源hash存bootstrap manifest），target DDL來自 `Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_RELATED_RATIO.md`。只在明確隔離本批DB且指定reset時清本表／歸零本庫SEQ；兩輪之間禁止reset。Verification包含DB_NAME、初始空表／SEQ0、46個source school lookup、全欄／總和與終值。

Guardrail更新：header apply已核；totals skip已確認normalized只有四ratio測量欄及46校，尾註由既有stop policy排除。其餘初判保持。正式production無寫入。

## Contract／QA planner 審查完成

Round2：PO-perspective／Architecture／QA 三面向有條件通過；T01–T07目的不同，T08改為前合法後非法的獨立no-partial-commit案例。SOP repeat gate要求把已重現的PK修正納入本slice，不可忽略或清表假通過。

Round3初查：指出narrative全SQL值不變與新配號矛盾、首exception全部Issues語意、key上界off-by-one歧義、bootstrap七reference完整性及SQLhash不能證明payload parity。已逐項修正；operation使用sqlcmd `-b`，固定新container並拒絕existing destination。後續獨立複核：PO-perspective／Architecture／QA planner PASS，可進red-first。Agent review不是真人PO签核，也不是acceptance通過。

Shared `DapperSysSequenceService` 的既有unchecked容量邊界列為另項風險；adapter fake key邊界不聲稱解決sharedallocator能力。早期草案的persistence unchanged已被2.0修訂取代；本批不得沿用EF01 metadata豁免。

## Red／架構／Acceptance 審查

編譯後 red：8項預期失敗（Rules粒度、trace、SQL非零配號／上界／非法值、materialization與schema）；其餘控制案例保持通過。新增readonly型別的init-only由source review確認，T01不聲稱反射驗證唯讀性。實作後fresh Roslyn三compilation 0 errors，7 binding／executor不變；獨立架構review PASS後才執行完整green。

QA Round1：真實來源兩輪184／368列、12業務／固定欄逐值及加總一致，TRX_DATE另核合法19字時間；兩個真實交易後列失敗測試全rows＋SEQ均回滾。發現正式verifier的非零配號oracle尚未同步2.0（replay臨時補值不夠），與T11缺CLR型別／nullable metadata對照，要求修正。

修正：正式oracle新增非零起點及decimal五位投影的2個Python red，再修verifier；刪除replay臨時加值。T11補constructor與DataColumn欄序／CLR型別及NullabilityInfoContext。runtime架構未再變更。Python完整224 passed；新oracle重跑真實來源兩次PASS。JSON僅排除輸出artifactPath，其餘內容完全相等。DB schema初版驗收器誤寫char已依ERD改varchar重跑，不曾將失敗結果標完成。下一張sheet不可沿用本slice驗收。

可重用風險：更改SQL配號規則必須同步正式source oracle，不能只修一次性的replay；schema小數投影不能降低DDL精度。共用allocator溢位仍為獨立待辦，不在本批修改。

QA Round2 PASS：核對正式oracle及型別／nullable metadata修正、全Python224通過、真實來源兩轮重跑；未增加runtime漂移。

QA Round3初查：native TRX核實1637 pass／0 fail／1舊連線skip，兩項真實rollback均Passed；要求補本次Seed effectiveness七面向。補§20及1.4.4後最終PASS，無本slice correctness／boundary blocker；批准scoped commit及後續文件commit reference更新。SH01整體仍IN_PROGRESS。獨立review收據見同目錄second-agent-review.md。
