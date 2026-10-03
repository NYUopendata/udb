# 共用報表遷移 SOP

文件中繼資料：
- 版本：1.20.0
- 狀態：active
- 最後更新：2026-10-03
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
- Pipeline orchestration 必須遵循核准的 `Infrastructure.Seed.DataPipeline` 七階段設計，以泛型與介面承接情境組合。現行 direct Seed-stage 路徑由 report stage 實作 Seed 介面；adapter mode 為既有遷移過渡模式，僅能在核准的 Seed stage adapter 邊界內橋接 legacy 行為。選用或新增 adapter 亦須符合契約與架構 gate。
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
7. 在 implementation 前先 review 或修訂 contract，鎖定預期架構、各 stage 職責、依賴邊界及設計允許的泛型／介面組合範圍。
8. 更新 contract versioning：YAML、narrative Markdown、必要時的 schema，以及 `src/cli/docs/contracts/CHANGELOG.md`。
9. 評估本文所有 conditional high-risk guardrails，並在 contract、test packet、worklog 或等價 closeout note 中標記每一項是 `apply` 還是 `skip`，並附理由。
10. 建立 test design packet。GWT scenario 描述 business behavior；AAA case 描述 observable case；implementation 細節應歸到 technical guard。
11. 先通過 QA planner review 再 implementation。必須拒絕 duplicate tests、多重目標測試、implementation-coupled business wording，以及只檢查檔案存在的測試。
12. 先做 red：新增因為功能尚未存在而失敗的測試。
13. 在已核准 scope 與設計的範圍內完成實作填充。
14. 先執行 Roslyn 架構掃描與設計符合性審查，依本文「實作後架構掃描與設計符合性 Gate」比對預期與實際架構。修正漂移或完成必要的設計變更 review 後，才進入完整 green 與 acceptance。
15. 做到 green：依實際變更範圍執行 unit、functional、integration、analyzer 與 architecture tests。 若修正影響架構節點、依賴、stage 職責或接線，必須回到第 14 步重新掃描與審查。
16. 驗證 schema contract：production DDL 或已文件化的 production schema、Docker MSSQL schema、DataTable column、persistence data model 與 contract 文件必須在 type、length、nullability 與 column order 上一致；像 `TRX_DATE` 這類 audit field 也要留下明確證據。
17. Bootstrap acceptance DB：根據該 slice 的 dependency inventory 產出或建立 shared reference table、slice target report table、seed、reset 與 bootstrap verification。
18. Acceptance：執行真實 workbook normalization 與 source-to-target 驗證。MSSQL acceptance 必須比較 numeric sum，不能只比 row count。
19. 更新目前系列的 active migration checklist / board。Accounting-first rollout 要更新 `migration-checklist.yaml` 與 `migration-checklist.md`；student slice 要更新 `src/cli/docs/student/report-migration/student-migration-checklist.md`；其他系列則更新自己的 active board。
20. 記錄 evidence tier、source fixture provenance、相關文件，以及同步後的 rollout checklist artifact（Markdown/YAML 視情況而定）。
21. 在 closeout 前整理本次 **review 作業過程** 與結論：至少回填 contract review、架構符合性 review、QA planner review、acceptance / parity review，以及任何例外核准或 deferred issue 的判定結果。
22. 在 session 結束前，重新確認並視需要補充本文的 **條件式高風險守則**、**注意事項**、**必須避免的已知錯誤**。若本次 slice 暴露出可跨 slice 重用的新風險或新誤區，必須先更新 SOP 或對應系列文件，再進入 handoff。
23. 若 CI、acceptance、review 或治理流程在 closeout 階段仍有未解決異常，必須啟動或更新 COE 紀錄，依 `Docs/COE/README.md` 與 `Docs/COE/coe-agent-general-process.md` 持續迭代，直到修復完成或帶風險摘要升級人工決策。
24. 完成一個 migration step 後必須先 commit，才可以開始下一張 sheet。
25. Session 結束前，更新 worklog 與 handoff，記錄已完成的 slice、acceptance facts、commit reference、剩餘風險，以及下一張建議處理的 sheet；若有 COE、review 補充或新增 guardrail，也必須一併連結。

## 實作後架構掃描與設計符合性 Gate

此 gate 位於實作填充完成之後、完整 green 與資料 acceptance 之前，適用於所有報表系列。架構掃描與測試互補；測試通過或七階段類別存在，均不能取代設計符合性審查。

### 預期設計與實際節點

- 預期架構來自已核准的 contract、narrative、設計及其 review 決策；在 implementation 前鎖定。實際程式不能直接反向成為預期設計。
- 使用 Roslyn API，依實際 MSBuild Compile、ReferencePath、package version、LangVersion、defines 與必要 source generator 建立 semantic compilation。為取得語意事實可先做必要建置／reference resolution；這不等於完整 green 已通過。
- 從公共 command／importer 入口追蹤宣告、建構、方法呼叫、介面與 delegate binding，以及 Seed definition 實際泛型 input/output 和 executor 使用的 definition。記錄 source revision、工作目錄差異及工具版本。
- 圖需區分解析到的呼叫、definition binding、推定 dispatch 與尚未解析的路徑。不可把 method group 當作已執行呼叫，也不可把型別存在視為 runtime 可達。

### 必要檢查

| 面向 | 檢查要求 |
| --- | --- |
| 公共入口與編排 | Importer 委派既定 Seed；Seed 擁有順序、失敗停止及內部執行狀態。公共 trace 是結果投影，不可取代執行證據。 |
| 七階段與泛型接線 | 七角色順序及相鄰 input/output 相符；executor 實際使用的 definition 與該 importer 對應。 |
| 情境組合 | 多 sheet、不同來源形式與規則物件透過設計允許的泛型與介面承接，維持契約指定的 persistence boundary。 |
| 職責與資料邊界 | 各 stage 實際行為符合 contract 的角色分工；XLSX DTO、business model、persistence model 分離。 |
| 依賴與效果 | 依賴方向、QueryService／persistence 邊界及 Pure／Effect 聲明符合實際行為。修改效果標記不能自動消除職責或依賴漂移。 |
| 擴充與旁路 | 新增型別、方法、helper、adapter 或執行入口是否落在核准設計範圍；是否能跳過驗證、錯誤映射、追蹤或提交邊界。 |
| 維護與演化 | 審視責任混雜、耦合、重複、隱藏相依及替換困難，指出具體節點與影響。 |

### 擴充與設計變更判定

static、public、internal、private 或 helper 命名只是審查線索，不單憑修飾詞判定錯誤，也不一律要求 private。設計原本允許的 stage 實作、泛型資料型別與介面組合可正常使用，不須逐一另開變更案。

每個超出既定設計範圍的擴充必須回答：需求是什麼、既有能力為何不足、不擴充是否仍能清楚且可維護地完成、額外入口／抽象的責任與使用者是誰，以及是否存在核准依據。

- 既有設計足以承接，卻自行建立未核准的替代路徑／擴充，判為架構漂移；修正實作並補必要架構保護，再重新掃描。
- 既有設計無法達成需求，或在設計內勉強完成會造成具體壞味道，可提出設計變更。提案須包含限制與證據、既有設計內的方案、建議與替代方案的取捨，以及對職責、介面、依賴、相容性、測試與演化的影響。
- 設計變更需完成 review，回到 contract amendment／versioning 及 test design／red-first，更新核准基準後再實作。不得先實作擴充，再把程式現況補寫成已核准設計。
- 未找到 review／授權依據時記錄「未見核准依據」，不推論作者意圖或斷言外部從未 review。影響當前架構邊界者，在依據釐清或修正前不得通過 gate。

### 產物、判定與重跑

必要產物為預期架構圖、實際節點／關係圖、標記差異的對照圖及差異清單。每項差異記錄 symbol、source location、基準來源、判定、處理結果與必要 review reference；另記錄 revision、設計／contract 版本、semantic diagnostics 及分析限制。

判定使用 `PASS`、`PASS_WITH_CONDITIONS` 或 `FAIL`。影響本次正確性、職責或邊界的未解漂移／未核准變更必須是 `FAIL`；非阻擋條件須記錄 owner、完成條件與追蹤位置。未解析但會影響結論的 interface、delegate 或 reflection 路徑必須補證據，不能算作通過。

修正或核准變更後重新掃描；後續 green／acceptance 修正若影響架構亦須重跑。本 gate 通過只代表架構符合性，不等於 JSON／MSSQL／source-to-target acceptance 完成。

```mermaid
flowchart TD
  I[實作填充完成] --> S[Roslyn 掃描與預期／實際架構比較]
  S --> J{設計符合性審查}
  J -->|符合| T[完整 green 與資料 acceptance]
  J -->|既有設計足以承接| F[修正漂移並補架構保護]
  F --> S
  J -->|設計不足或造成壞味道| P[提出設計變更]
  P --> R{設計 review}
  R -->|核准| C[更新設計／contract／測試基準]
  C --> I
  R -->|未核准| F
```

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

標準 MSSQL bootstrap renderer 是 `src/cli/tools/acceptance/bootstrap_acceptance_db.py`。做 import acceptance 時，應優先使用它，而不是手寫臨時 DDL：

```bash
IPWEB_MSSQL_CREDENTIAL=<local-test-db-credential> \
python3 src/cli/tools/acceptance/bootstrap_acceptance_db.py render \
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
- 已完成實作後 Roslyn 架構掃描與設計符合性審查，保存預期／實際圖、差異與判定；阻擋漂移已修正，必要設計變更已 review 核准，後續影響架構的修正亦已重跑。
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

### 模擬 reference 與正式資料替換

當正式對照或建置SQL尚未提供且使用者明示授權模擬時：在驗收庫建置設定中保存明示fixture、provenance與hash，不新增importer/QueryService mock分支。source-to-DB驗收和reference真實性分開記錄；標示simulated與realReferenceAcceptance NOT_RUN，禁止宣称production-equivalent代碼驗收。正式SQL到位後使用新隔離庫重建／相同source重播，oracle以actuallookup snapshot驗證keys，逐欄與numeric核對，review後才升格正式驗收。不得直接搬入模擬目標列或就地改key。Schema改變須回schema gate。

來源Excel numeric的短文字與XML長文字若表示相同IEEE-754值，僅數值欄可用binary equality驗證表示等價，另檢查目標decimal精度的原始值一致；identifier／text仍exact，不使用一般容差掩蓋資料差異，不改source值。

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
| 七階段類別／trace 存在或測試 green，就直接宣稱架構符合。 | 必須從實際入口掃描呼叫與 definition，逐項對照核准的職責、邊界及擴充範圍。 |
| 自行長出替代入口，完成後才把程式現況寫成設計。 | 既有設計足以承接時修正漂移；不足或有具體壞味道時，先提出並 review 設計變更，再更新 contract／tests 與實作。 |
| 僅因 static／public 判錯，或僅因 helper 在 stage 內呼叫就判定合法。 | 必須檢查設計授權、必要性、職責及可繞過的邊界。 |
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

## 2026-10-01 複核補充：同表與驗收環境

- Source coverage必須對actual reference snapshot逐碼核；runtime合法unknownschool-skip不表示缺school seed的驗收fixture完整。缺參照導致target不足時先列INCOMPLETE、補source-derived／授權reference再重跑before，不能改runtime去吞掉或硬塞keys。
- 同表多 source profile 與重複執行都要驗。Prepare 的 batch-local RPT_SEQ 是 JSON／write plan placeholder；若目標為 IDENTITY 且 bulk 未啟用 KeepIdentity，實際值由 DB 產生，不得從 SYS_SEQ 業務 key 反算。驗收須獨立指定 identity 起點／增量與 business-key 起點，核對兩輪匯入、既有列全欄保持及失敗時 rows／SYS_SEQ 回滾；identity gap 不等於交易回滾失敗。不得因驗收 fixture 遺漏 IDENTITY 就歸因 legacy 或 runtime 缺陷。離線 identity overlay 必須明列假設，不代表正式 schema。
- Schema nullability三方核對包含persistence model；DDL／DataTable nullable時DataModel必須如實表達。這不放寬來源business counts要求；分別守住兩層contract。
- SQLCMD執行renderer SQL必須明示`-v DB_NAME=<isolated-db>`，並先query `DB_NAME()`、target空表與SEQ。只看exitcode0或table存在不足；未定義macro可能建到字面名稱錯庫。
- Source／JSON oracle只按writer明訂的nullable欄省略規則處理（例如Class），DB仍逐欄核null；不得省略必要欄位或使用一般容差。
