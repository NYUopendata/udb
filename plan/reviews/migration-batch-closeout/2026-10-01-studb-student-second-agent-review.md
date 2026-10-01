# STUDB 在學生獨立 closeout review

日期：2026-10-01。範圍：本批 StudbStudentStatistics runtime、contract／narrative、normalization mapping、測試、獨立 oracle 與驗收 packet；只 review，不修改 production。

## 已修正 findings

- **P2 — oracle rows() 不應提前 trim data cells。** `src/cli/tools/verify_studb_student_mssql_acceptance.py` 的 workbook reader 對每個 cell 使用 `str(v).strip()`，會掩蓋 source→normalized 外層空白改變，也會在數字 converter 前破壞 quote／whitespace 次序。需保留 lexical whitespace，補 reader regression，重跑完整 oracle。本批真實 source 沒有外層空白；reviewer 已另以 openpyxl 不 trim 比對 147×12 data cells 相等，沒有發現本次實際數值錯誤。

Focused 複審：rows() 已改為僅 `str(v)`，保留原始外層空白；新增真實 workbook reader regression，確保外層空白包 quote 的 cell 保持原值且 converter 拒絕。四個 oracle tests reviewer 獨立執行 PASS；主 agent 已重跑完整 oracle，全 147×12／2352／13 欄／八桶／1062 零列／rollback PASS。P2 關閉。

**Final verdict：PASS。** 未發現需阻擋本批 closeout 的 production、legacy、contract、架構或驗收 finding。此結論限本批，不等於未來正式 SQL 的重播已完成。

## 審查證據

- Legacy Frm／Create／Batch／domain／shared parser 與 13 欄 production ERD 逐項對照：固定 D／MR／MT／4R／4T／2R／2T／5，零也展列；source-school-major，HaveData=Y、Active=N、serial=1、Robot／1。無 HEIP／GIVE_GEGREE lookup 或 degree simulation。
- YEAR=114 由 literal sheet「114在學生」明示 request metadata；唯一 normalized header rename 是「學校統計處代碼」→「學校代碼」，原 12 data cells 不補 YEAR。來源 SHA 與 source-facts 相符；原始／normalized data 直接比對通過。
- Apply 的私有 local parsing 忠實 `Trim('"').Trim()` 與 TypeDescriptor Int32Converter；blank／missing header／missing cell 預設 0，signed／hex 支援；invalid／overflow帶 row／field fail-stop。內外 quote whitespace 反例、末欄與後列失敗、unknown school、不同校碼完整 key/code/count 序列已覆蓋。
- Importer 只委派既有 generic Seed executor。Apply 形成校級 DTO＋八 details，Shape 才展 target，Prepare 單 plan，Commit 單 persistence 呼叫。七個 role 接線、介面與中間型別清楚；無新增自行編排或 public 跨 stage 業務 helper。internal transport／error mapper 與 infrastructure DataTable adapter 不承載跨 stage 業務。
- MSSQL 經既有 context 與 SEQ_RPT service，在同一 transaction 配 business hex keys、continuous RPT_SEQ、Bulk、Commit。legacy local AutoIncrement 每批 0 的 PK 衝突修正已事前寫入 contract。13 欄 model／DataTable 與 DDL 型別、nullable、length 一致。
- 已檢閱 31 valid-red→填充→fresh Roslyn→full green 的記錄。Roslyn 九 checks PASS 且九份 source SHA 仍符合目前檔案；student 37 paths／259 bindings、main 11／77 僅屬接線證據，未擴張成其他 slices 的語意驗收。
- 驗收 facts：147→JSON1176、MSSQL兩輪2352，RptSeq0..2351、hex1..2352、SEQ2352；八桶各294列、八來源 sums×2、1062零列；13 columns逐列 source→JSON→DB、schema parity、JSON零DB，以及實際 CHECK 強制 Bulk 失敗 target＋SEQ 保持2352均有 evidence。facts provenance hashes 與實檔全相符，group counts 加總2352。
- reviewer 獨立執行本批 Python oracle 四測試 PASS；full CLI706（core697＋analyzer9）、Python82、build0 errors 為本批執行證據，lexical guard 修正不涉及 runtime，既有 Roslyn／CLI／build 結果仍適用。不宣稱 Linux legacy 全 solution 或 remote CI。

## 剩餘風險與範圍

正式建置 SQL 尚未提供；未來新 DB／container 以同份 source、actual school-key snapshot 重新驗證 schema、數值、零列、sequence 與 rollback，不能直接換舊資料 key。當前八 code 是 legacy 固定值，沒有模擬學位風險。既有 SEQ_RPT→int RPT_SEQ 仍受 production int 欄位上限約束。

休／退學 JsonPersistence 的 artifact.schema 複製錯誤已由主 agent 登記為下一個獨立修正批次，本在學生 schema 正確；不混入本批，也不以本次 review 宣稱前兩批該問題已修復。
