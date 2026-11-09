# 教師專長差異命令

本命令對照[FrmRptUlistTeacherExpertiseDifferent](../../../ImportExcel/Ulist/FrmRptUlistTeacherExpertiseDifferent.cs)的ProcessSummary及SqlExecute，獨立比較正常教師三路及WRONG。不需要先建Teacher Query。舊程式依年度及IMPORT_TYPE(section)篩選，沒有依學期篩選；CLI沿用此年度作業範圍。邏輯以程式碼為主，以下已確認例外不冒稱原碼完全相同。

## 執行與資料範圍

```sh
ulist expertise-diff --mode report \
  --year 114 --section first --source all --batch <import-batch> \
  --baseline-year 113 --baseline-section second \
  --connection-env ULIST_TEST_CONNECTION --result-dir /private/new-comparison
```

`--mode commit`寫QC。`--baseline-snapshot <sha256>`可指定前次report回傳的BaselineHash，固定本次預期基準；不是檔案名稱或任意標籤。省略時仍須明示基準年度／section，結果會保存實際基準內容及hash。不從檔名或今年減一猜期間。

本期以年度、section及批次識別，透過ULIST_IMPORT_SELECTION及ROW_MAP選取指定批次；批次的內部semester欄位不作比對條件，也不混用舊修訂。三個section各自可選，不要求本期ACTIVE=N或先取得公開資格。來源由批次的HEDB／TVEDB隔離，同時保留舊學校類型條件：高教Reg／Rel／Air，技專Tech。非Teacher角色及無法掛接所選學校的記錄保留排除原因。

公開基準依指定年度、學校ACTIVE=Y、教師IMPORT_TYPE(section)及Teacher角色讀取；透過SYS_B_UNIVERSITY.RPT_MST_KEY關聯SYS_B_PERIOD.PERIOD_KEY。基準教師本身不新增ACTIVE=Y限制；同年度若有多個有效period key則拒絕，不猜選其一。缺少公開期間、期間模糊或指定section沒有公開教師時明確拒絕，不能當「所有人都是新教師」。

## 比較規則及來源身份

| 本期路徑 | 比較鍵 | 歷史路徑 |
|---|---|---|
| 行政教師 | 來源＋學校統計碼＋教師姓名 | 行政教師 |
| 院聘教師 | 來源＋學校統計碼＋學院名稱＋教師姓名 | 院聘教師 |
| 系聘教師 | 來源＋學校統計碼＋學系名稱＋教師姓名 | 系聘教師 |
| WRONG教師 | 來源＋學校統計碼＋原碼衍生UNIT＋教師姓名 | 系聘教師 |

行政本期UNIT取ORGAN、歷史取OFFICE，但UNIT不參與行政配對。WRONG的UNIT在學系名稱為SQL NULL時取學系外部ID，空字串不等同NULL。實體schema要求該ID非NULL，原ISNULL到學院名稱的備援不可達；沒有猜測改成行政／院教師配對。

SQL adapter依資料庫collation完成關聯及相等判斷，純Domain物件`ExpertiseDifference.Apply`決定是否選入。它不以.NET Ordinal取代SQL的大小寫、寬度或尾端空白語意。

| 本期專長 | 歷史專長 | 結果 |
|---|---|---|
| 非NULL，依SQL相等 | 非NULL | 排除Equal |
| 非NULL，依SQL不相等 | 非NULL | 選入Changed |
| 任意值 | 無匹配或NULL | 選入HistoricalNullOrUnmatched |
| NULL | 非NULL | 排除CurrentNullSqlUnknown，保留原SQL風險 |

每個本期來源列獨立；同名、同ID或相同值不合併。多筆歷史命中保留所有組合。舊表的wide unique索引不是單一TeacherKey唯一；投影身份加入參與join的RPT_SEQ，以區分同教師鍵的不同實體版本與關聯版本，不把它們合併或誤判為相同pair。SourceRowId、教師鍵、投影ID及pair ID分別保留。

## QC投影及交易

QC映射保留PERIOD_KEY、UNIVERSITY_KEY、本期UNIT、TEACHER_KEY、歷史專長；原DataRow.ToString使歷史NULL成空字串，照實保留。DATA_SOURCE區分SYS_B_TEACHER及SYS_B_TEACHER_WRONG。初始CHECK_STATUS=N、ACTIVE=Y、操作者Robot，配號沿用同交易的SYS_SEQ／12碼hex。QC的ACTIVE=Y是原碼的待核資料行為，不是網站發布。

HIS_EXPERTISE只能250個UTF-16字元、UNIT_NAME只能100；超過則該比較組合Rejected並保留原文及原因，不截字，其他可寫候選仍同批提交。當前專長不寫入QC的歷史欄位。

[03-expertise-ledger.sql](../../../docker/ulist-import-mssql/03-expertise-ledger.sql)新增操作收據與pair→QC鍵對應兩表。QC、配號、row map、收據與報告封存同一交易，既有人工QC不修改。操作身份由scope、本期內容hash、公開基準hash及規則hash決定；同次操作重送不新增。

report是一批SELECT；commit在寫入交易內再次整批讀取並核對快照hash，防止比較後資料已變動。沒有逐筆往返DB。匯入／差異共用交易應用鎖，fresh snapshot與QC提交在Serializable交易內；基準或本期變更回衝突，不提交過期比較。

## 報告與恢復

輸出五sheet：Summary、Selected、Excluded、Rejected、Issues。分開呈現來源筆數、投影筆數、比較組合及QC筆數；非NULL相同、SQL Unknown及角色排除不從報告消失。Excel全部文字儲存格，來源內容不能成公式。

另有run-result.json、snapshot.json、qc-receipt.json、qc-row-map.jsonl及xlsx hash。snapshot含本期／歷史必要比較資料，屬私有產物，不加入Git。提交前先在私人目錄完整製作archive，與QC同交易保存；提交後才發布目錄。共用固定檔名白名單／hash檢查及不覆蓋異內容的發布器。

提交後無法發布報告回exit5／Committed=true及OperationId。原命令加`--operation <OperationId>`可直接恢復原報告，不重新查現在基準、不重新寫QC；仍核對請求scope，必要時也核對baseline pin。一般重送會重新取得比較快照並辨識相同操作；若要精確恢復舊操作，必須使用輸出的OperationId。

exit0表示無儲存問題，exit2表示有Rejected／issue；同次重送仍保留原issue狀態。exit3參數／基準契約錯誤、exit6批次或快照衝突；提交狀態無法確認時exit4／Committed=null，不誤報false。人工QC狀態不影響新比較，也不由此命令停用或重啟。

## 相對於原碼的明確調整

- 期間、來源、section及batch參數化；WRONG不用硬編碼TRX_DATE或SYS_RPT_MST的錯誤歷史期間。
- 本期取指定選定批次，不要求舊ACTIVE=N狀態；公開資格僅約束歷史基準。
- 不使用既有QC的NOT IN條件管理人工生命週期；以操作收據防同次重送。
- 每個來源及歷史比較組合獨立，不使用WRONG原DISTINCT合併相同結果；移除無業務輸出用途、會跨校擴張的WRONG院／系left join。
- 交易、儲存限制診斷及可恢復報告取代分路個別提交。NULL差異真值與QC欄位映射保持程式行為。

## 驗收證據

單元情境涵蓋完整NULL真值表、重複來源×歷史組合、角色排除、WRONG及250字邊界；容器情境另外使用真實SQL collation、同教師鍵多版本、來源隔離、快照衝突及回滾。完整原始來源的容器回放以獨立SQL對照五個QC業務欄位及重複基數，另驗證report唯讀、提交後報告恢復、重送與人工記錄保留。

獨立SQL oracle依原Form查詢另寫，明列上述例外；不執行原WinForms或原ProcessSummary整支程式。公開基準由SELECT-only collector取必要欄位，其他初始化欄位／serial使用明示合成值，並在容器回讀核對所有擷取欄位與重複次數。不得將這份比較驗收擴張為所有legacy欄位或書冊已完成。

I8最終結果：259項一般測試、27項容器測試通過；全量89,274本期來源與83,011歷史投影形成89,313比較組合，18,317寫入QC、70,996排除、0儲存拒絕。五個QC業務欄位與重複次數經獨立SQL逐值核對；詳細產物hash及限制見[I8驗收摘要](evidence/implementation-expertise-diff.json)。兩個容器runner均於清理確認後發布Passed結果。
