# STAT 休／退學 family：填充前 contract／QA 審查

日期：2026-10-01。範圍為兩 report contract 0.2.0、narratives、stat-status/contract-qa.md、既有 stage／parser／period resolver／persistence、四表 production DDL 及 detail／university legacy 路徑。Runtime 尚未填充；本 reviewer 不修改 runtime。

## 必要修訂

目前修正方向符合既有 Seed 可行設計；以下三項 QA guard 應明列後才能核准正式 red／填充：

1. Signed source counts 的 summary 合法範圍是完整 Int32，不是 nonnegative。須覆蓋 university sum 低於 Int32.MinValue、超過 Int32.MaxValue，以及合法負值／先中間超界但最終 cancellation 合法的 control。兩 contracts 的 summary range 語意應明示上下界，不偷渡改變 signed count policy。
2. Dropout 的兩 subtotal 相加目前可 unchecked wrap，不能只測 reason-list Sum。須用 total 與兩 subtotal 的 wrap case 驗原 DropOutTotalMismatch，並分別覆蓋兩種 reason subtotal／suspension total 的 long sum、mismatch attribution 和 signed cancellation control。不能把業務錯誤退回 UnexpectedImportError。
3. Contracts 要求 invalid allocated key 在 **any Bulk 之前**失敗。既有兩個 deferred Select 先後傳 Bulk 的寫法會在 detail 第一 Bulk 後才評估 university key；QA 須加入 detail keys 合法、university 後列 key zero／overflow，仍 BulkTables empty／未 Commit 的反例。填充須在第一次 Bulk 前 materialize 並驗證兩份 DataTable。Actual second-Bulk SQL failure 仍另測整個 transaction rollback，兩個 guard 不重複。

上述不是要求新的 engine／public helper，均可在 stage-owned methods、Shape 和既有 persistence adapter 內完成。

## 已核可的設計方向

- Rules 每 accepted department／gender 一筆 ruled DTO，含 readonly typed source-field counts；保留 required cells→year／semester／school→全部 numeric／verification subtotal→period→department／text／gender（dropout Class）的既有順序。Unknown school、missing cells、subtotal mismatch／missing period 的先後不能改。
- Shape 負責 suspension 17／dropout 13 個 detail measures 及 university summary，持有 target factor／status／defaults、原 ordinal group order。StudentTotal 的 Normal row 是業務 target，不能作驗證 subtotal 剔除；真正 suspend／dropout totals 與各 subtotals 僅作 verification。Summary 保留原 grouping dimensions；不得任意加入 department／Class 或變更 gender／period grouping。
- Prepare 只將兩個已完成 target 集合投影成同一 write plan，加 technical local index／temporary keys／audit；不得留下 GroupBy／Sum 再包成假 Shape。七個泛型 roles 可承接這個多集合 batch，不需自行編排。
- Report-only parser private 化合理；純 header 結構辨識供 Reader／Validate 共用必要且已有 header contract。Period QueryService materialize readonly DTO，保持原 YEAR／SEMESTER SQL literal、QuerySingleOrDefault、no ACTIVE／no sort 與 resolver error mapping。
- 四表非 identity PK 的 repeat correction 用既有 transaction 分配 SEQ_RPT keys，分別 checked Int32−1；保留 JSON local index。Existing sequence coverage 是前置條件，不新增 MAX repair。Details 與 summaries 需單 transaction，第二 Bulk 失敗共同 rollback target 和 SEQ。
- DDL 確認 detail DEPARTMENT_ID／COUNT／CLASS／IDENTITY_STATUS nullable，以及 university COUNT nullable。只對齊 persistence model／DataTable，不放寬 business required Int32 counts、department normalization 或身份 defaults。Actual 22／19 與21／18欄 schema 需逐欄比對 type／length／nullability／order。
- Readonly schema-probe 的 optional factory method 選擇既有 CreateDetail／CreateUniversity，default Create 保持相容；屬驗收工具適配，不能依此建 importer／port 或共享 runtime engine。

## SOP 驗收條件與限制

目前 current raw／normalized hashes 與歷史 source provenance 已分級，formal reference acceptance 為 NOT_RUN。149 source-derived school fixture 必須先以完整來源 coverage 和 before whole-plan evidence 證明足夠，不能用 skip 後結果作等價基線。

必要順序為 contract／QA 核准→baseline-compatible 正式 red（compile failure 不算）→fill→fresh semantic Roslyn＋獨立 architecture gate→full green／build→獨立 raw／normalized／ordered JSON／detail-and-summary DB oracle。真實三來源情境與兩期、所有欄位／numeric buckets／group sums／keys／SEQ、兩輪重播、actual second-Bulk rollback、duplicate period zeroWrite 都必須完成後才 final closeout。

目前不簽 final acceptance，也不升格其他 pipeline 或正式 reference。

## 三項必要補充複審

**Contract／QA PASS：可準備並執行 baseline-compatible 正式 red。** 填充仍須等 before 完整來源 coverage／whole-plan baseline 完成，不能以執行時間取代 gate。

已 focused 核對新版 QA 末段與兩份 role_amendment：

- Summary 使用 Int64 並驗兩個 Int32 bounds；signed negative、上下界與合法 cancellation controls 明載，未新增 nonnegative 政策。Cancellation case 應使用至少三個 operands，例如 Max／Max／−Max，才能實際辨識中間 Int32 overflow 而最終合法的錯誤实现。
- Dropout total 的 Max＋Max／負 wrap total 已明載為原 DropOutTotalMismatch；suspension／兩 reason subtotals long sum 及合法 cancellation 均納入。只修算術與診斷，不改 source count lexical policy。
- 兩份 contracts 新增 both_DataTables_complete_before_first_Bulk_including_late_university_key_failure；QA 明列 detail valid、university count2 的後列 zero／overflow，BulkTables empty／Commit false 的三個反例，與 actual second-Bulk rollback 分開。

三項設計 finding 已關閉。Runtime 尚未改，本核准不預先簽測試結果；正式 red 必須成功編譯並對這些反例出現預期 assertions，fill 後由 fresh architecture gate 核對兩集合 materialization、summary ownership 與 signed bounds，再進 full green／真實資料驗收。

## Before fixture correction 複審

**Fixture 修正及 reference coverage gate PASS；完整 before acceptance 仍待完成。** 此複審不涉及 runtime 變更。

獨立讀取 `source-derived-1195.xlsx`，其 header 現為既有 school-list parser 所需的序號／設立別／學校類別／學校代碼／學校名稱五欄，1195 名稱來自實際 source，不新增 parser 能力。兩份 bootstrap summary 均 selected150，period seeds 為113/1與113/2；新版 current-role contract 與 QA 已採本次 source periods，歷史114/1說明不拿來種本次 fixture。

本 reviewer 安全 env 注入憑證，唯讀查詢兩個隔離 DB 的實際 UNIVERSITY_ID 集合，再獨立讀 normalized sources：suspension18986筆／dropout38989筆，各148來源學校，actual DB150校均含1195，兩 profile 的 missing source IDs 均為空。這是 actual-reference coverage 證明，不能只用 bootstrap 總數宣稱 coverage。

初次149 pool漏1195以及不符既有格式的兩欄 workbook，皆屬 acceptance fixture 缺陷；修正 fixture 並 reset 本批兩隔離庫、以同 source 重新跑 before／after 合理。不得改 runtime unknown-school skip 或 period predicate 掩蓋缺漏；先前缺列與 missing-period baseline 已在 review-process 明確判 INCOMPLETE，沒有混作完整 acceptance 或 PK-red。

補校後的 full ordered before JSON、第一輪 DB／第二輪 PK failure 與 sequence rollback 尚須各自完成，才能 fill；本附錄只關閉 fixture／coverage 阻礙。150 source-derived reference 仍為使用者授權測試 tier，formal reference NOT_RUN。
