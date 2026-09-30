# 共用報表遷移 SOP

文件中繼資料：
- 版本：1.16.0
- 狀態：active
- 最後更新：2026-06-05
- 變更紀錄：[`migration-sop.changelog.md`](migration-sop.changelog.md)

## 目的

本 SOP 是將 `ImportExcel` Excel 報表匯入流程遷移到 .NET CLI 流程時的共用標準作業指引。它整理了現金流遷移、四份 accounting workbook normalization，以及後續 student 系列 closeout 所累積的流程限制與高風險守則。

Accounting 是第一個完整走完此 SOP 的報表系列，因此目前 rollout board 與不少具體範例仍位於 `src/cli/docs/shared-workbook-normalization/`。但本文定義的流程順序、acceptance gate 與治理規則，同樣適用於後續非 accounting 系列。

目前 accounting-first rollout 的 active sheet inventory 維護於：
- `src/cli/docs/shared-workbook-normalization/migration-checklist.yaml`
- `src/cli/docs/shared-workbook-normalization/migration-checklist.md`

## Session Start

每次 migration session 都必須依照下列順序開始：

1. 先讀取目前系列最新的 handoff。
2. 再讀取目前系列的 active migration checklist / board。
3. 先確認下一張 migration target slice，再去讀更深的 implementation 文件或開始修改程式。

## 核心策略

- 驗收的根據是 **legacy equivalence**。遷移後必須保留 ImportExcel 在欄位、SQL predicate、預設值、report key 與資料表欄位上的既有行為。
- **contract-driven** 順序是強制的：contract review 與 versioning 必須發生在 red test 與 implementation 之前。
- Contract YAML 只負責 machine-readable 定義；人類可讀的說明、商業語意與設計理由必須寫在 narrative Markdown，並透過 binding 連結。
- Source Excel 一律視為唯讀。Normalization 可以產出 artifact、manifest、validation report 與 checksum，但不得修改 source workbook。
- CLI 報表匯入 command 必須吃 **shared workbook preprocessor** 產生的 normalized workbook，而不是直接吃 raw source workbook。目前第一套完成落地的 config/tooling corpus 仍在 accounting normalization toolchain。
- Normalized workbook 檔名必須遵循 mapping-owned filename policy：固定 prefix 加 report name，只能使用 deterministic 的 sheet/config/checksum suffix 來保證唯一性。
- Normalization 可以把原始 header block 攤平成單列 header，但 data row 除了 mapping 明確宣告的 presentation transform（例如 merged-cell materialization 或 target-year prepend）外，不得被任意改寫。
- 每張 slice 都必須重新審視本文定義的 **conditional high-risk guardrails**。只有在 source shape、legacy call-site 行為與 target persistence semantics 共同證明不適用時，guardrail 才能標為 `skip`。所有 `apply` / `skip` 與理由都必須在 implementation 前先記錄。
- 當多張 report sheet 共用同一張 destination table 時，importer 必須維持單一 persistence boundary，並透過 contract 宣告的 source profile 決定要走 default row expansion 或 special row expansion。special profile 只能修正 presentation-only row shape，不能默默改變數值語意。
- XLSX DTO、domain/business model 與 persistence data model 是三種不同結構，禁止跨邊界重用。
- 資料庫讀取一律透過 QueryService + Dapper，並且在 business logic 使用前先 materialize 成 readonly DTO。
- Dapper 只是工具替換，不代表可以改寫查詢語意；除非 contract 明確說明，Query predicate 必須與 legacy 等價。
- 資料庫寫入必須隔離在 persistence port / adapter 後方。`Commit` 之前的 pipeline stage 不得直接依賴 JSON、SQL Server、bulk copy 或 sequence 的實作細節。
- Pipeline orchestration 應先透過 adapter mode 遷移到 `Infrastructure.Seed.DataPipeline`。Adapter mode 只能在 Seed stage adapter 內橋接 legacy report stage；在 executor / adapter boundary 之外，仍禁止直接執行 legacy stage。
- JSON 是一種 persistence provider。它負責寫 artifact，而 stdout 只輸出 summary。
- MSSQL 寫入必須顯式指定 target。Dry-run 與 JSON path 不得誤寫資料庫。
- Acceptance 必須同時比對 row count、ordered row value 與 numeric column sum，而不是只比筆數。
- Importer sign-off 必須驗證 production contract、Docker MSSQL schema、DataTable materialization 與 persistence data model 之間的 schema type、length、nullability 與 column order 是否一致。這個 gate 是 import SOP 的一部分，與未來是否採 primitive model infrastructure 無關。
- MSSQL acceptance 必須從明確的 acceptance DB dependency inventory 開始；在 import 前先記錄 reference table、call-site、DDL source、seed source、reset policy 與 verification query。
- Source fixture evidence 必須分級。直接 workbook-to-DB 驗證最強；source replay artifact-to-DB 只有在 provenance 完整時才可接受；沒有 source replay 的 artifact-to-DB 只能算 fallback evidence。
- Cross-repo primitive model / Roslyn governance 已移交給 `kernal`；本文只治理 `src/cli` 中的 CLI 匯入遷移流程。Accounting 是第一個完整 rollout，不是本文唯一適用範圍。

## 必要工作流程

1. 讀取目前系列最新的 handoff。
2. 讀取目前系列的 active migration checklist / board。
3. 從 active board 確認下一張 migration slice。對 accounting-first rollout 而言，就是 `migration-checklist.yaml` 中下一張 `CLI_PENDING` sheet；student slice 則以 `src/cli/docs/student/report-migration/student-migration-checklist.md` 為準；其他系列建立自己的 board 後也必須照此模式執行。
4. 讀取目前 worklog、`CHARTER.md`、`PRINCIPLES.md` 與該 slice 相關 contract。
5. 在改行為前先跑 failure baseline。
6. 建立 root cause matrix：每個缺口都必須對應一個 contract action 與一個 test action。
7. 在 implementation 前先 review 或修訂 contract。
8. 更新 contract versioning：YAML、narrative Markdown、必要時的 schema，以及 `src/cli/docs/contracts/CHANGELOG.md`。
9. 評估本文所有 conditional high-risk guardrails，並在 contract、test packet、worklog 或等價 closeout note 中標記每一項是 `apply` 還是 `skip`，並附理由。
10. 建立 test design packet。GWT scenario 描述 business behavior；AAA case 描述 observable case；implementation 細節應歸到 technical guard。
11. 先通過 QA planner review 再 implementation。必須拒絕 duplicate tests、多重目標測試、implementation-coupled business wording，以及只檢查檔案存在的測試。
12. 先做 red：新增因為功能尚未存在而失敗的測試。
13. 只實作已核准的 scope。
14. 做到 green：依實際變更範圍執行 unit、functional、integration、analyzer 與 architecture tests。
15. 驗證 schema contract：production DDL 或已文件化的 production schema、Docker MSSQL schema、DataTable column、persistence data model 與 contract 文件必須在 type、length、nullability 與 column order 上一致；像 `TRX_DATE` 這類 audit field 也要留下明確證據。
16. Bootstrap acceptance DB：根據該 slice 的 dependency inventory 產出或建立 shared reference table、slice target report table、seed、reset 與 bootstrap verification。
17. Acceptance：執行真實 workbook normalization 與 source-to-target 驗證。MSSQL acceptance 必須比較 numeric sum，不能只比 row count。
18. 更新目前系列的 active migration checklist / board。Accounting-first rollout 要更新 `migration-checklist.yaml` 與 `migration-checklist.md`；student slice 要更新 `src/cli/docs/student/report-migration/student-migration-checklist.md`；其他系列則更新自己的 active board。
19. 記錄 evidence tier、source fixture provenance、相關文件，以及同步後的 rollout checklist artifact（Markdown/YAML 視情況而定）。
20. 在 closeout 前整理本次 **review 作業過程** 與結論：至少回填 contract review、QA planner review、acceptance / parity review，以及任何例外核准或 deferred issue 的判定結果。
21. 在 session 結束前，重新確認並視需要補充本文的 **條件式高風險守則**、**注意事項**、**必須避免的已知錯誤**。若本次 slice 暴露出可跨 slice 重用的新風險或新誤區，必須先更新 SOP 或對應系列文件，再進入 handoff。
22. 若 CI、acceptance、review 或治理流程在 closeout 階段仍有未解決異常，必須啟動或更新 COE 紀錄，依 `Docs/COE/README.md` 與 `Docs/COE/coe-agent-general-process.md` 持續迭代，直到修復完成或帶風險摘要升級人工決策。
23. 完成一個 migration step 後必須先 commit，才可以開始下一張 sheet。
24. Session 結束前，更新 worklog 與 handoff，記錄已完成的 slice、acceptance facts、commit reference、剩餘風險，以及下一張建議處理的 sheet；若有 COE、review 補充或新增 guardrail，也必須一併連結。

## 標準架構

- Preprocessor：由 source workbook 與 config 產出 normalized workbook、manifest、validation report 與 batch result。
- Pipeline：`ReadSource -> Validate -> ApplyBusinessRules -> ShapeTarget -> PrepareWrite -> Commit -> ProjectResult`。
- 新建或遷移後的 orchestration 應優先採用 `Infrastructure.Seed.DataPipeline` 同樣的七階段結構。舊的 local executor 在所有 importer 都完成遷移、且 `src/cli/docs/shared-cli-runtime/infrastructure-seed-adoption-plan.md` 中的 removal gate 全部關閉前，只能維持 compatibility 用途。
- Source profile dispatch 必須發生在 `ShapeTarget` 之前；它負責決定 normalized row 如何展開成共用的 domain/business row。Persistence adapter 不得知道 row 來自哪一張 source sheet。
- Shared domain：可重用的 value object 應放在 `IP.Report.Domain`，不得依賴 QueryService、Dapper 或 database adapter。
- QueryService：CLI 本地的唯讀 Dapper adapter，回傳 readonly DTO，且 SQL 必須與 legacy 等價。
- Persistence：每張報表自己擁有自己的 persistence adapter 與 data model。Shared infrastructure 只負責 context、transaction、bulk insert 與 key allocation。
- Test database：Docker MSSQL 為 QueryService 準備 reference data，並在 integration test 前保持 report table 為空。
- Governance：architecture test 守住 dependency direction；analyzer 守住 contract / pipeline constraint。

## Acceptance DB Bootstrap 治理

在某張 sheet 可以宣稱完成 MSSQL acceptance 之前，它必須先有一份 dependency inventory，至少包含下列欄位：

| 欄位 | 必要證據 |
| --- | --- |
| 物件名稱 | 資料表名稱或本地 projection 名稱。 |
| 物件角色 | 參照查詢、sequence、view projection，或 target report raw table。 |
| 是否被目前 call-site 使用 | 目前 slice 是否直接讀寫這個物件。 |
| Call-site 參照 | QueryService、resolver、sequence service 或 persistence adapter 的引用。 |
| DDL 來源 | ERD `CREATE TABLE` 來源，或已文件化的 view projection 來源。 |
| Seed 來源 | Workbook、source artifact、deterministic literal rows，或 derived projection source。 |
| Reset policy | 每次 acceptance run 前的 delete / truncate / reseed 規則。 |
| Verification query | Bootstrap smoke query 或 acceptance assertion。 |

共用 baseline 必要 reference table 由 `src/cli/docs/contracts/shared-acceptance-db-bootstrap.contract.yaml` 治理。Baseline 包含 `SYS_B_UNIVERSITY`、`SYS_B_PERIOD`、`SYS_SEQ`、`SSYS_COMBOBOX_LIST`、`OPENDATA_B_SBRD_UNIVERSITY_MTL` 與 `SYS_SYSTEM_DET`。某張 slice 的實際程式路徑不一定會用到每一張 baseline table，但 inventory 必須明確區分「baseline readiness」與「真正的 call-site dependency」。

Target report raw table 是 slice-specific；它們必須依據 ERD / 已文件化的 DDL 建立，在每次 import 前清空，且只能透過 CLI provider 在 acceptance 流程中寫入。

標準 MSSQL bootstrap renderer 是 `src/cli/tools/bootstrap_acceptance_db.py`。做 import acceptance 時，應優先使用它，而不是手寫臨時 DDL：

```bash
IPWEB_MSSQL_CREDENTIAL=<local-test-db-credential> \
python3 src/cli/tools/bootstrap_acceptance_db.py render \
  --slice-contract <slice-contract.yaml> \
  --output-dir src/cli/.local/<slice-bootstrap-output-dir> \
  --database <acceptance-db-name> \
  --university-source-dir <source-fixture-dir> \
  --period <year>/<semester>=<period-key>
```

Renderer 會輸出 `00-create-database.sql`、`01-shared-reference-schema.sql`、`02-slice-target-schema.sql`、`03-reference-seed.sql`、`04-reset-target-tables.sql`、`90-verify-bootstrap.sql` 與 `bootstrap-summary.json`。`--connection-string-output` 只能指向 `.local` 路徑或 `*.local.json`；不得提交任何自動產生的 local connection override。

Bootstrap verification 必須在 import acceptance 前完成。最低要求包含：必要 baseline table 存在、deterministic seed row 已建立、target report table 已存在且初始為空，以及該 slice call-site 所需的 lookup smoke query 可以通過。

證據分級：

| Tier | 意義 | Sign-off 指引 |
| --- | --- | --- |
| A | 驗證器直接讀 CLI 實際消費的 raw 或 normalized workbook，並直接對 DB row。 | 最佳的 final sign-off。 |
| B | 先將 source workbook replay 成穩定 artifact，再用 artifact 值對 DB row。 | 若有完整 provenance / checksum，可接受。 |
| C | 不重放 source、直接拿既有 artifact 對 DB row。 | 只可作 fallback，不得宣稱是 direct source-to-DB proof。 |

## 條件式高風險守則

這些 guardrail 是從近期非 accounting slice 抽象出的共通風險。它們不是一律強制套用的 blanket transform，但每張 slice 都必須逐條審視，並記錄 `apply` 或 `skip` 與理由。

| Guardrail | 何時應 `apply` | 何時可 `skip` | 套用後的必要動作 |
| --- | --- | --- | --- |
| Materialized header matrix parity | Source sheet 有 merged cell、多列 header block、wrapped title / unit row，或任何會改變 importer 實際看到 header matrix 的 preprocessor 步驟。 | Source 本來就是穩定的單列 flat header，且沒有宣告任何 materialized-header transform。 | `sourceHeaders` 與 normalization test 必須鎖定在 preprocessor 真正產出的 materialized matrix，而不是肉眼看到的 merged blank-cell 版面。當 shape drift 有風險時，還要記錄 header row 數與欄寬證據。 |
| Verification-only totals and subtotals | Source 提供 total / subtotal 欄或列，但它們只是 detail measure 的算術檢核，legacy insert 與 target DDL 都不會把它們落成 business row。 | Legacy 真的會寫這些 total，target DDL 也有持久化欄位，或 total row 本身就是真實的 business grain。 | total / subtotal 只保留作 arithmetic verification，除非 legacy / table 證據能證明它們本來就屬於 target shape，否則不得產生 pseudo-row 或 persisted field。 |
| Same-pipeline derived companion summary | Legacy 或 downstream reporting 會由 detail row 推導 companion summary table / view，而 workbook-level summary 只是 verification context，不是獨立 SSOT。 | Companion summary 本身有獨立 source grain、獨立 target semantics，或 contract / PO 已明確要求獨立 importer。 | Summary row 應在同一條 pipeline 與 acceptance run 中由 detail row 推導，不得只因為有 summary worksheet 或 verification workbook 就再開一支 importer。 |
| Identifier and text parity normalization | Ordered parity 依賴共用 identifier parsing、alphanumeric ID、Unicode shape normalization，或 SQL `varchar` 的 persistence semantics。 | 文件已明示 raw passthrough 就是 legacy 行為，而且 acceptance parity 在不額外 normalize 的情況下完全一致。 | 只在受影響欄位重用已文件化的 shared identifier / text normalization，例如 `UniversityCode.FromText` 或明確的 Unicode normalization（如 NFKC），並用 parity 導向測試或 acceptance assertion 覆蓋。 |
| Bootstrap run-dir and config precedence | Acceptance 依賴 renderer 產生的 local connection override，或 repo-root / default appsettings 可能會把 CLI 靜默指到錯的 DB。 | Command 已明確收到 isolated connection override，且執行環境不存在 config precedence 歧義。 | Acceptance 必須從 bootstrap run dir 執行，或顯式傳入產生的 local override。所有 `appsettings.local.json` 類 artifact 必須保持 untracked，且不得把 root-config-driven replay 當成 final acceptance evidence。 |

## 每張 Sheet 的 Migration Gate

每張位於 active rollout board 的 report sheet，在從 `CLI_PENDING` 移到 `CLI_DONE` 前，都必須關閉下列 gate：

- 已建立 contract entry，且仍保持 machine-readable。
- 已完成 legacy form / table equivalence review。
- 已鎖定 source header 與 normalized header。
- 已在 active mapping config 中鎖定 filename prefix / report name policy。
- 已鎖定 data-row policy：未宣告的 data-row transform 必須讓 normalization 失敗，且 manifest 必須記錄 source、expected 與 output checksum。
- Read-from-xlsx DTO 為 readonly，且不得兼作 data model。
- Domain / business model 必須與 DTO、persistence data model 分離。
- Persistence data model 必須與資料庫欄位完全一致。
- 已留下 production contract、Docker MSSQL schema、DataTable materialization 與 persistence data model 的 schema type / length / nullability / column-order 證據。
- JSON writer 與 database writer 都有實作共用 persistence interface。
- 已涵蓋 transaction 與 bulk insert 行為。
- Dry-run 可以查 `UNIVERSITY_KEY`，但不得寫入。
- Acceptance DB dependency inventory 已完成，且能分辨 shared baseline readiness 與真實 call-site dependency。
- 已記錄 source fixture provenance 與 evidence tier。
- Bootstrap verification 已證明 reference data ready，且 target report raw table 在 import 前為空。
- 已逐條審視本文的 conditional high-risk guardrail，並為每一項記錄 `apply` 或 `skip`、理由、對應證據，或明確的 skip justification。
- Acceptance 已比較 source row、target row、numeric sum，以及必要時的 key sequence position。

## 現金流基準模式

已完成的 `ACCOUNTING_CASH_FLOWS_STATEMENT` migration 是目前的基準模式：

- `CASH_FLOWS_KEY` 由 `ISysSequenceService` 配發。
- Key formatting 必須與 legacy 一致：12 字元、補零、全大寫十六進位。
- `UNIVERSITY_KEY` 解析必須遵循 legacy `Public.GetUniversityKey` 語意，即使是 dry-run 也一樣。
- `YEAR_TYPE` 與 `DATA_SOURCE` 由檔名決定；無法匹配的檔名一律落為 `N/A`。
- JSON target 一定要搭配 `--output`；stdout 只負責輸出 provider summary。
- `--dry-run --target mssql` 必須在讀 source data 前，以 `DryRunTargetConflict` 失敗。
- MSSQL persistence 必須把 key allocation 與 bulk insert 包在同一個 transaction boundary。
- Final acceptance 會用讀 normalized workbook 的 Python verifier，直接比對資料庫值與 numeric sum。
- 目前 `財2-1` 的 baseline evidence 已是完整 normalized-corpus MSSQL acceptance；只做單筆 smoke evidence 不足以 sign-off。

## 注意事項

- 不要把 database field 改名成 application-style 的 persistence model 欄位名稱。
- 不要新增任何 legacy SQL 沒有的 database query filter。
- 除非 PO 明確開新需求，否則不要把 support sheet 當成 report import target。
- 不要提交自動產生的 normalized workbook、manifest、database `.local` artifact，或與本次工作無關的 local cache 檔。
- 除非重新獲得明確同意，否則不要在這台機器上 build / test net4.8 legacy project。
- 在 physical IO、command composition 與 DB wiring 還沒有合適 seam 前，不要擴大 mutation-test 範圍去碰這些面向。
- 不要接受只有 row count 的 MSSQL evidence。
- 在目前 sheet 尚未完成 checklist 更新、evidence 補齊、commit 與 handoff/worklog 刷新前，不要開始下一張 sheet migration。
- 在每一支 importer 都已有對等的 Seed 時代測試覆蓋 stage shape、fail-stop behavior、error mapping、CLI trace projection 與 source-to-target data equivalence 前，不要刪掉 legacy local pipeline executor 或 legacy pipeline test。
- 不要把前一張 slice 的 fix 直接 cargo-cult 到新 slice；先記錄為什麼該 guardrail 在新 slice 也適用。有理由的 `skip` 是正確答案，沒有說明的沿用不是。

## 必須避免的已知錯誤

| 錯誤 | 修正規則 |
| --- | --- |
| Contract 放在 implementation 後面才補。 | Contract review、修訂與 versioning 必須在 red test 前完成。 |
| 跳過 failure baseline 與 root cause matrix。 | 兩者都必須在 contract amendment 前先完成。 |
| 把 persistence model 欄位改成 application-style 名稱。 | Public 欄位名必須與 ImportExcel / table column 完全一致。 |
| `CASH_FLOWS_KEY` 配號偏離 legacy sequence 行為。 | 必須使用 `ISysSequenceService` 與 legacy `SEQ_RPT` 行為。 |
| Key 被輸出成十進位或未補零值。 | 必須使用 12 字元、全大寫十六進位。 |
| Dry-run 直接用 passthrough school code。 | Dry-run 可以讀 DB，但必須遵守 legacy university lookup 語意。 |
| Dapper QueryService 多加了 active/current/old filter。 | Dapper SQL predicate 必須與 legacy 等價。 |
| `YEAR_TYPE` 推導出 legacy 沒定義的值。 | 無法辨識的檔名一律落為 `N/A`。 |
| `DATA_SOURCE` 預設成 `ACCOUNTING`。 | 無法辨識的 source token 一律落為 `N/A`。 |
| MSSQL acceptance 只檢查 row count。 | 必須比較來自 source XLSX 的 ordered value 與 numeric sum。 |
| 測試只檢查值或欄位名，卻忽略實體 schema 漂移。 | Sign-off 前必須明確驗證 SQL type、length、nullability 與 DataTable schema。 |
| Acceptance 時臨時手工初始化 container DB。 | 在跑 MSSQL import 前，必須先完成 dependency inventory 與 bootstrap verification。 |
| 把 artifact-to-DB evidence 說成 direct source parity。 | 必須明確宣告 evidence tier 與 source fixture provenance。 |
| JSON output 被放在 command layer 管理。 | JSON 應視為 persistence provider artifact。 |
| Transaction、bulk insert 與 key allocation 沒有放在 port 後面。 | 必須使用 persistence port 與 context abstraction。 |
| `--dry-run --target mssql` 仍然走到 DB path。 | 必須在 source read 與 adapter construction 前就拒絕。 |
| Write plan 的 `DryRun` 被寫死。 | 它必須反映實際選到的 persistence target。 |
| GWT / AAA case 寫成 implementation 細節。 | Business behavior 應寫在 GWT / AAA；implementation 檢查應寫進 technical guard。 |
| 缺少 rollback / no-partial-row 行為測試。 | 必須補 adapter / integration coverage，驗證 commit 前失敗的行為。 |
| Mutation baseline 把還沒隔離好的 glue 與 IO 算進來。 | 在 seam 補好前，80% baseline 只應覆蓋 business-rule 與 persistence-mapping core。 |
| `sourceHeaders` 對的是肉眼看到的 merged workbook，而不是 preprocessor 實際 materialize 出來的 header matrix。 | Normalization 必須鎖定 materialized header matrix；需要時還要留下 row-width / header-depth 證據。 |
| 把 total / subtotal 當 pseudo-row 落表，即使 legacy 只是拿它們做 verification。 | 除非 legacy insert logic 或 target DDL 能證明這些值本來就要持久化，否則 derived total / subtotal 只能拿來做 verification。 |
| 明明 legacy 或 downstream SQL 已由 detail row 推導 companion summary，卻又多開一支 importer。 | 除非存在獨立 SSOT 且 scope 已明確核准，否則應維持單一 persistence boundary，並在同一 pipeline 中推導 companion summary。 |
| Identifier / text normalization 採 ad hoc 做法，或該 normalize 的 parity-critical 欄位完全沒做。 | 只在受影響欄位重用已文件化的 shared normalization，並提供 ordered-parity 證據。 |
| Acceptance replay 靜默吃到 repo-root appsettings，而不是 bootstrap run-dir override。 | Acceptance 必須從 rendered run dir 執行，或顯式傳入產生的 local override；所有 local config 都必須保持 untracked。 |

## Checklist、Commit 與 Handoff 紀律

- Closeout 前一定要先更新目前系列的 active migration checklist。Student slice 更新 `src/cli/docs/student/report-migration/student-migration-checklist.md`；accounting-first rollout 更新 `migration-checklist.yaml` 與 `migration-checklist.md`。
- 每完成一個 migration step 就要 commit。
- 只 stage 屬於當前完成步驟的檔案。
- 排除 `.codex`、local cache、產生的 workbook、Docker `.local` artifact，以及與本次工作無關的使用者變更。
- Commit message 採 zh-TW subject；若是 feature、refactor、SQL 或影響面較大的變更，必須補 body。
- 建立 commit 後，必須在同一個 closeout 裡更新 worklog 與 handoff，讓下一個 session 能從已提交狀態接續，而不是重建 in-flight context。
