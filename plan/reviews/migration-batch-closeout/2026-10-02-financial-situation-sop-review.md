# FinancialSituation 財2-9：SH01 前置審查草案

狀態：使用者已裁定保留現行行為並修訂契約；contract／QA review待完成，runtime尚未修改。
基準：`a239d45fd`，分支 `refactor/accounting`。

## 批次與既有變更

本批處理 FinancialSituation Rules／Shape 職責；同一 importer 同時承接 W2 公立113／114及 W4 私校114，驗收必須涵蓋三份來源。既有 `financial-situation/upsert-handoff.md` 為未提交的使用者變更，不改動或納入本批提交。正式 DB 零寫入、不 push，不建置 net4.8。

## 已取得的 baseline

- 現有 FinancialSituation 測試：unit 9、functional 7，全部通過，0失敗。其他三個測試組件此 filter 無案例，不計入通過數。
- 指令：`dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore --filter FullyQualifiedName~FinancialSituation --logger 'trx;LogFilePrefix=financial-situation-before' --results-directory /tmp/udb-financial-situation-baseline`。
- 原始 TRX 保留 `/tmp/udb-financial-situation-baseline/`；摘要及獨立 before DLL 保留 `src/cli/.local/accounting-sh01-financial-situation/`。
- 既有 green 沒有证明 stage 職責正確，也沒有解決下列契約分歧。

## 缺口、契約處理與測試

- Rules 直接建立 `FinancialSituationRow`，Shape 只包裝：契約須定義每來源一筆 typed business record；Rules 完成解析、學校查詢、私校件數核對，Shape 才展開目標類型。新增 source-grain／展開順序／重複来源／blank／zero／負數／error accumulation 測試。
- Rules output 與 Shape input trace 目前是展開後筆數：重構後改為來源筆數，Shape output 與最終 prepared count 仍是展開筆數。須以 major contract version 明示，不聲稱公共 trace 完全相容。
- Import/persistence 契約與 legacy form 使用 `ACTIVE=T`；現行 Prepare、unit／functional tests 使用 `N`，QueryService 明確篩 `ACTIVE='N'`。這是實質業務差異，不能只改一個常數。待裁定保留現行並修訂契約，或恢復舊契約並全面重做 query/update 驗收。
- Persistence 契約寫四欄 `(YEAR, UNIVERSITY_KEY, AUDIT_RANGE, SITUATION)` 與 `Find`；實際 adapter 使用 `(YEAR, UNIVERSITY_KEY)` 群組及 `FindByYearAndUniversity`，incoming 第一列 RESULT／COMMENT 更新該學校全部既有 N 列。待同一裁定；測試須涵蓋 incoming／existing 筆數不同及非 N 列。
- 公立 TRACE：契約 row_expansion 寫 source_text factor，現行 FACTOR=null、RESULT優先取結果欄再 fallback 追蹤結果；私校 TRACE 才保留 tracking detail 到 FACTOR。須分 profile 明確定義並以逐欄 oracle 核對。
- DataTable 未宣告長度／nullability，DataModel 的 AUDIT_RANGE nullable 與 ERD NOT NULL 不同；需要 schema gate 明列，不將既有不一致視為通過。若本批納入修正，先契約及 red，另注意混合 insert/log 的 materialization 時機；MT01 不可未驗先關閉。
- ERD 主表沒有 RPT_SEQ PK／identity，且更新路徑不配新 key：不得直接套用前三張 insert-only 配號修正。保留 batch-local RPT_SEQ，除非獨立證據證明需要改動。

## 擬議階段分工

- Read／Validate 保留來源讀取、required header 與 profile selection。
- Rules 每來源建立一筆 typed business record：共同學校／年度／範圍／結果文字，六個具名 nullable integer counts 與 trace 是否存在／文字。Public blank 與 zero 要區分；private NONE固定存在，標籤件數核對及未標籤 fallback 在 Rules完成。
- Shape 依 NONE、IMPROVE、REVISE、RECOVER、INQUIRY、OTHER、TRACE順序展開，完整 materialize，無 parsing／lookup／DB。
- Prepare／Commit port／Seed 七階段及 definition 保持。既有 school-level upsert 是否為契約基準待裁定，不能把觀測到的程式直接當核准設計。

## QA 與驗收範圍

- Business cases：公立 blank 不產生列、zero保留、明示 RESULT優先；私校 V marker、五類標籤、無標籤 fallback、partial mismatch fail-stop；重複來源保序，不以 dictionary 去重。
- Technical guards：Rules typed grain、Shape output 與立即 materialization、Seed 七 bindings、Effect/Pure、trace counts。
- 三來源重新 normalization，保存原始／normalized hashes，先 before 再 after，JSON逐欄比對。
- 固定新本機隔離庫，reference使用既有已審查 formal snapshot，target／log 使用 documented ERD；聲明非本次 live capture。
- 驗收第一輪 insert、第二輪 school-level update（如裁定保留現行），main／log全部欄位、numeric sums、keys、serial、sequence及日期檢查。更新不能只看筆數。
- 混合 insert/update rollback 須同時核 main、log、SEQ；MT01是否納入完成判定取決於本批實際修改與證據。

## Conditional guardrails

- Materialized header matrix：apply，三個 normalized profile各自核 header及source checksum。
- Verification-only totals：apply，私校 tracking total只供核對或既有 IMPROVE fallback，不產生額外 total row。
- Same-pipeline companion summary：skip，無獨立summary target；LOG是同交易snapshot，不另開 importer。
- Identifier/text normalization：apply，沿用既有 UniversityCode與文字 trim，無額外Unicode改寫。
- Bootstrap run-dir/config precedence：apply，明示本機 connection override與DB_NAME驗證，local config不提交。

## 決策界線

建議保留現行 ACTIVE=N、school-level upsert與兩種TRACE語意，正式記錄相對舊契約的偏差；本批主要修復stage分工。尚未取得裁定前不修改這些正式契約或依賴此基準的runtime。

## 2026-10-02 裁定

使用者選擇「保留現行行為並修訂契約（建議）」。採本文件source-grain／Shape與trace方案；ACTIVE=N、school-level upsert與兩profile TRACE保持。僅重整Rules／Shape，schema enforcement及MT01仍獨立待辦，不改persistence runtime。

## 實作與驗證結果

Contract/QA獨立PASS→compiled red16pass6fail→Rules/Shape填充→必要build0warnings0errors→fresh Roslyn0diagnostics/7bindings不變→獨立架構PASS→完整.NET1713pass0fail9條件skip、Python245pass。三來源before/after首輪22／21／100筆全欄及三sums、JSON一致。

完整SOP仍BLOCKED：before已存在LOG TRX_DATE投影28字超過varchar19，三來源第二輪before/after均失敗且完整state rollback。另schema enforcement既有缺口保留。依使用者限定Rules／Shape，不改SQL、DataTable或MT01；本批只提交role refactor，audit board不標VERIFIED，詳COE及本張acceptance.md。
