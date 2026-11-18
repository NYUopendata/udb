# 第一階段表冊清單 SQL 讀取

狀態：WI-07-0028 candidate。接合既有 [List Application](report-check-list.md) 與專用隔離 SQL；群組目錄仍是受信任的 server adapter 邊界，本輪測試使用合成來源。產品 HTTP／DI、正式目錄及業務驗收尚未完成。

## 排序責任對帳

[API 審查契約](../../../external/as-is-candidates/verification/review/03-api-contract.md) 明確指定管理者維護 ReportConfig.displayOrder，清單則採 groupOrder、reportOrder、name。此 adapter 將兩項責任分開：

- GroupOrder 由 IReportGroupOrderingSource 提供報表目錄的群組順序。
- ReportOrder 使用本期 First ReportConfig 已持久化的 DisplayOrder；未設定仍為未知，不退回零或另一張舊表的順序。
- 同序以 canonical name 做 ordinal tie-break，由既有 Application 負責。

這是目標設計的欄位映射，不聲稱所有 legacy 資料已完成轉換。legacy VIEW 的 SBR_REPORT_GROUP.GROUP_SEQ 與 SBR_REPORT_DISPLAY.REPORT_SEQ 是既有群組／表冊順序的來源證據；後續正式匯入若要保留舊排序，必須明確將其對應至目錄群組與新設定 DisplayOrder，不直接讀 SBR_REPORT_OPERATOR 的另一個 REPORT_SEQ。現有 CreateReportConfig 必填 displayOrder，因此新建設定可保留管理者實際選擇，不被 legacy 顯示表覆蓋。

群組來源僅接收 canonical 期別及本次可見報表參照；不接收學校備註、回報內容、操作者或核章。回傳期別、非空版本、實際觀測時間及每張 requested report 的 GroupOrder。必須完整且唯一對應請求集合；缺列、重複、多餘、跨期、未知順序或來源不可用均保留未知排序。已知空交集不呼叫目錄，也不產生核章要求。

來源觀測不得在未來或超過明確配置的 SchoolProgressReadPolicy；沿用本次候選讀取時效，沒有新增正式預設。UnconfiguredReportGroupOrderingSource 回未知，不創造順序。正式來源映射、版本產生方式及 X09 時效驗收仍待接合。

## SQL 一致性與最小輸出

SqlReportCheckListRepository 先驗證 canonical school parent 與全部個別讀取名稱同校同期，再進入既有 IsolatedSqlDatabase guard。無授權交集仍須查詢完整目前集合；不能以個人零權限推導學校零適用。

一次 Serializable 唯讀交易依序取得 First 期程、First 設定、學校要求與目前適用版本、授權範圍內檢核列、完整適用版本／全部成員、可見成員的目前歷史及一個 SQL UTC 觀測時間。成員完整性不加個人條件。只回傳完整目前集合與讀權交集的檢核列；已移除列、舊回報及舊集合保留在資料庫，不混入目前清單。

沿用 Get 的期程／設定 reader 與 ETag／UTC 表達，避免同一資料在兩種入口有不同語意。歷史查詢只讀目前指標的版本、資料版本與時間；不載入 comment／actor。讀權與歷史指標透過參數化 JSON 傳入 SQL，不拼接客戶端文字、不逐筆往返查詢。First／Second 及期校條件明確。

實體學校不存在回 null；缺期程、設定、目前集合、完整成員或排序仍是含未知欄位的快照，由 Application 回 DataUnavailable。這與既有 Get 的失敗分類一致，不能將未知資料當成功空清單。

## 外部來源、游標與故障

SQL 交易提交並釋放連線後才查詢外部群組來源。使用捕捉到的 DisplayOrder，不在外部查詢完成後重讀部分 SQL；這不宣稱 SQL 與外部目錄有分散式交易。SQL 快照與群組來源各自檢查時效，來源觀測時間不覆蓋 SQL 的 SnapshotTime。Application 在來源返回後再次驗權及檢查 SQL 快照時效。

OrderingRevision 綁定來源版本、期別及有效群組／表冊順序與設定對應。來源版本、排序或目前集合變更時，原游標要求重查；只有 Close、資料版本或回報狀態變更不冒充排序變更，續頁可呈現目前事實。時間及無關的設定 rowversion 不納入有效排序身分，避免每次觀測或 Close 都使分頁失效。

SQL 逾時、deadlock、lock timeout 及嚴重連線錯誤依既有分類轉為 PersistenceUnavailable；取消優先傳遞。錯誤 guard、SQL 完整性／程式錯誤不吞掉，也不自動重試或遷移。外部 CatalogUnavailable 保留未知排序，其他外部例外保留；不將外部 SQL 例外誤套本地交易的錯誤分類。

## 證據界線

[本輪證據](../../../external/as-is-candidates/verification/implementation-evidence/WI-07-0028.json) 記錄真實隔離 SQL 與合成目錄測試：完整分母與個人交集、目前／舊集合、缺漏來源、Get 等價投影、排序來源版本與設定異動使游標失效、資料異動續頁、交易提交／回滾、一連線 pool 下外部查詢釋放驗證、兩次逾時及取消後恢復。

未執行新 List 的產品 HTTP、正式 IdentityServer／目錄、業務驗收或獨立複核；WI-07 保持 PARTIAL。現行資料庫未寫入，schema v1–v6 不變。
