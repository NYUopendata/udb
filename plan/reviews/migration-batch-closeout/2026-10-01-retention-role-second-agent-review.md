# 學16就學穩定率：獨立 closeout review

日期：2026-10-01。依 migration-batch-closeout／shared SOP 1.19.0，審查目前 staged 本批 runtime、contracts、tests、canonical acceptance packet。僅寫 review，不修改 runtime、不 commit。

## Findings 與結論

**PASS。無必要修正 finding，無阻擋 closeout 項目。** 可完成本批 selective stage／commit；此結論僅涵蓋 Retention family 與已明示修正，不擴張為其他學生 pipeline 或正式 reference 驗收。

## 審查證據

- 七階段依既有泛型 Seed 接線與執行，沒有另造 importer orchestration／pipeline engine。Effect Rules 每 accepted school 一筆 typed ruled row，保留原五 metrics 的解析／lookup／skip 次序；Pure Shape 負責 DNS／LEVEL／SYSTEM_ID／STUDB target projection。Prepare 僅 plan／temporary keys／audit defaults；Commit 透過既有 persistence port 單次提交。
- report-only numeric parser 已收 stage-private，未新增公開業務入口；與原 methods 獨立逐字比對，除 visibility 和 approved Int32 upper-bound guard 外一致。HeaderMapBuilder 仍是 Reader／Validate 所需的純結構辨識，有 contract authority，不處理數值、lookup 或 target construction。Period QueryService 是 readonly materialized DTO，原 SQL literal／parameters／QuerySingleOrDefault 語意保留，resolver 保持 trim 與 row／field error mapping。
- SQL adapter 重用同一 context 的 SEQ_RPT allocated key→checked Int32−1，修正非 identity PK local-reset collision；未新增 MAX 查詢或自動 sequence repair。JSON local index 保持不變。這是已核准 DB correctness correction，不宣稱與原第二輪 PK failure 等價。
- QA distinct controls 已落實：五學制／雙校 typed Shape ordering、zero metrics、all-blank metrics school、unknown-school skip 順序、雙 count field／兩種超界 token／合法上限、late-row fail-stop 零 write，以及 fraction／percent／scientific notation／rounding policy。Period null／blank／padding／DB error attribution 分別測試，actual duplicate period 另覆蓋 Dapper 查詢失敗。
- formal compiled red 記錄與 preflight 區別清楚；先核 contract／QA，正式 red 後填充，再 fresh Roslyn gate，再完整 green。Roslyn 26 pipelines／182 bindings、semantic 0 errors，raw graph 與 stage hash 已於 architecture gate 獨立核對。Rules 不造 target，Shape 無 parser／query；剩餘 14 wrappers 僅候選，沒有偷渡為 PASS。
- 完整 CLI 786（506 unit／46 integration／188 functional／37 architecture／9 analyzer）、Python 84 與 build 0 errors 的 evidence 一致；本次獨立讀取 green／build logs 與 cached diff check。SQL／secret hooks PASS 由本批 hook evidence 提供。無 temp／raw／normalized／credential 路徑 stage。

## 獨立來源與 DB 驗證

本 reviewer 已以 credentials file 安全注入 SQLCMDPASSWORD，唯讀重跑 canonical `verify-acceptance.py --workdir /tmp/student-retention-role-20261001 --db IPWEB_RETENTION_ROLES_20261001`，exit 0，未輸出憑證、未寫 DB。

- raw OpenXML tokens 與 fresh normalized 的 147×18 cells exact；before／after 所用實際 input hash 另 pin，與 fresh normalized binary hash 分開，完整 cells 同源。舊 contract provenance 保留為歷史，current_role_reaudit_source 明確區分。
- source→301 JSON targets 全 ordered fields、before／after whole write plan exact；8 個全空 metrics schools 不產生 target。149 個實際 reference snapshot keys 覆蓋147來源，五桶 rows 為127／92／5／35／42，counts 與 Decimal rate sums 由独立 source expansion 核對。
- DB 兩輪 602 筆：ordered business／audit fields、RPT_SEQ 0..601、continuous business hex keys、SEQ_RPT=602 均 PASS。TRX_DATE 依 clock 生成，oracle 驗格式而非固定 literal timestamp；其餘 16 欄逐列 exact，decimal 不採容差。
- 獨立重算 canonical schema arrays，17 欄 DataTable／model／actual DB 的 order、type、nullability、varchar length 與 DECIMAL(12,4) 全一致；本輪 schema runtime 無變更。
- actual failed Bulk 的 outcome 與 rollback 記錄吻合：原602筆／SEQ602／MAX601，CHECK constraint 觸發真正 SQL Bulk failure 後三者不變。Actual duplicate period 產生147個 PeriodLookupUnavailable issues，target／SEQ 不變；與 late-row unit／functional fail-stop 共同驗證寫入邊界。

## 剩餘限制

正式 reference acceptance **NOT_RUN**；本次是使用者授權的 source-derived fixture／本地隔離庫驗收。正式 SQL 到位須新庫、同來源、actual keys snapshot 重播。Existing-data deployment 須先滿足 SEQ_RPT 覆蓋 target keys 的已明示 precondition；本批不自動修復舊資料或序號。

Linux legacy full net48 與 remote CI 未執行，按已核准 hook scope 記錄，不能宣稱全 solution／production 已驗收。其他 report 的 stage 職責審查仍依 audit board 待辦，不因本批 PASS 一併關閉。
