# STUDB suspension independent final review

2026-10-01；範圍依同名 second-agent-review-prompt，涵蓋 legacy、契約、七階段 runtime、schema／oracle、測試及機器事實。Reviewer 未修改 implementation。

## Findings 與判定

**PASS；沒有阻擋 closeout 的 findings。** 本判定包括使用者授權的 simulated education-system reference 驗收；正式 reference 仍為 **NOT_RUN**。

Contract／QA review 已事前確認 YEAR113、八個有號 Int32 strict parse、HEIP 正確來源與空查詢語意，以及 production nonidentity PK 下的必要跨批 sequence 修正。要求的最後數值欄 row／field 與真實 Bulk 失敗共同 rollback 驗證已補齊。沒有在本輪新增架構政策或 allocator。

## Legacy、架構與資料邊界

- 對照 `FrmStudbFllowUpOfStudentStatus`／model／`Public.GetHeipEduSystemIdByName`：八欄嚴格 integer parse，blank、decimal、comma、exponent、overflow 不轉成0；負數／正號保留。失敗以來源列與實際欄名停止，末欄異常亦有 red／green case。
- YEAR 113 来自 source literal total header；114 是下一年度追蹤，未用目錄／filename 猜值。請求明示 year metadata，normalized 保留原13欄，沒有插入 synthetic YEAR。來源 school／degree 粒度一對一，不聚合。
- 學位查詢為 `SYS_HEIP_EDU_SYSTEM.HEIP_EDU_SYSTEM_NAME` exact parameter、首筆無排序／ACTIVE，取 trimmed `HEIP_EDU_SYSTEM`。Readonly DTO 經 Apply；unknown 保持空字串，DB 不可用為來源歸屬錯誤與零提交。不是 GIVE_GEGREE，runtime 無 mock 分支。
- Importer 只委派既有 Seed executor；七角色泛型依序承接 source wrapper／ruled counts／flat target／single plan。Apply 不構造 target，Shape 不解析，Commit 一個 persistence port 呼叫。既有 internal error／trace adapter 不承載跨角色業務。
- Production 17欄只以 nonidentity `RPT_SEQ` 為 PK；原 local AutoIncrement 每批從0開始会衝突。修正用現有 SEQ_RPT service 同 context transaction 配置連續序號，沒有新增 allocator 或 business hex-key／RPT_MST_KEY／HAVE_DATA／STATUS 欄。

## 驗收與獨立核對

- Canonical facts：source631／每輪631／兩轮DB1262、sequence1262、YEAR113、8學位 buckets、1893 subtotal checks，均 PASS。Reviewer 獨立加總8桶筆數為1262，八 numeric sums 各等於 source-facts 原始加總的兩倍。
- 獨立 Python oracle 自 original／normalized／actual university與HEIP snapshots 推導 expected rows，與 JSON／DB 全17欄逐列比較；keys 沒有硬編碼 SIM／UNI prefix。Simulated fixture 對 actual degree snapshot exact，coverage complete；formal 缺 degree 為 INCOMPLETE、success false／exit2，runtime 空字串語意維持。
- 17欄 DDL／DB／DataTable／model 的順序、SQL／CLR型別、nullability、長度對齊；DATA_SOURCE NVARCHAR(12) 在 SQL 為24bytes、CLRString MaxLength12。只有 runtime TRX_DATE 以格式驗證，其他 audit 與數值為逐欄比對。
- 已成功兩輪後在隔離 target 暫加拒絕 ACTIVE=N 的 CHECK 強制 Bulk 失敗，CLI error exit2；canonical ledger／facts顯示 target1262／SEQ1262／MaxRptSeq1261維持原值、constraint隨後移除。Oracle 另確認失敗 outcome 與 DB 最終完整逐列資料，覆蓋新 sequence 依賴的交易 rollback。
- Roslyn 九項檢查 PASS，source SHA 與現行檔案相符。CLI642／642、Python73／73、build0error 來自主 agent 完整驗證紀錄。Reviewer 另獨立執行 Python oracle 三個 tests、staged whitespace check，均通過。

## 限制與收尾

正式 SYS_HEIP_EDU_SYSTEM reference 尚未取得，未簽正式學位碼或 production-equivalent reference。提供正式SQL後須另建隔離庫、重播相同來源／normalized，實際 keys／coverage與全數值、schema、序號及失敗 rollback重驗後再review升格。不得直接改模擬目標 keys。

Linux legacy solution hook 限制依既有 COE 揭露；未宣稱 legacy 全 solution／遠端 CI 通過。35條 Seed 路徑／245 bindings 的全域事實不代表其餘 slice 已完成逐角色業務審查。主 agent 可同步 final review 狀態、board／worklog／handoff，完成本批 commit。
