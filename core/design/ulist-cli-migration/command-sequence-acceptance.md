# 原始來源至同一容器的連續驗收

本驗收連接Python清洗套件、CLI匯入、教師專長差異、教師資料產製、原SQL／BookModel核對及真正`creat-book`。I25已完成四命令至15份／149校DOCX內容驗收；實際字型與逐頁版面仍未驗收，不能將內容一致當完整視覺驗收。

I25最終third回放通過且容器已確認移除，見[最新證據](evidence/implementation-book-docx.json)。本輪重用I14標準套件，未重新執行Python；保留原始清洗的獨立證據及本輪輸入hash不變斷言。完整流程最新狀態為VerifiedThroughDocxContent、four_cli_commands_executed=true、docx_content_verified=true；full_four_command_acceptance及document_rendered仍為false，visual_acceptance_pending=true。

I14最終回放通過且容器已確認移除，見[證據摘要](evidence/implementation-command-sequence.json)。初次回放沿用舊標準套件且只凍結四張ledger；最終回放改用重新清洗套件，補入全部1,253筆`ULIST_IMPORT_ISSUE`的不變性核對。兩次私人產物均保留，沒有覆寫初次結果。

## 來源與查核範圍

13 份高教／技專原始檔重新產生標準套件。獨立驗證器不引用轉換器作為期望值，逐格核對 2,441,092 格及全部來源座標，並確認原檔執行前後 SHA-256 不變。107,074 來源紀錄包含 107,032 標準列、39 標題／說明列及 3 表示錯誤；375 格去除前後空白、534 格整格 NULL 改為 `-`。

新舊套件語意 hash 與批次 fingerprint 一致。Excel ZIP 時間戳會使產物位元組 hash 不同，因此以各自 manifest 驗證產物，再比較相同的語意身份；不把舊產物 hash 複製到新套件。

所有資料庫階段在同一個新建 loopback SQL Server 容器執行，不接受正式連線參數。參照與比較基準使用已封存快照；初始化及各項功能驗收均不存取正式資料庫。當期來源為 114／1／first，校區補值使用最新年度 114／1／SECOND；教師專長公開比較基準為 113／1／SECOND，兩者用途不同。

## 執行與獨立證據

| 階段 | 驗證內容 |
| --- | --- |
| import | 來源處置守恆、200,963 筆目標寫入、結果 Excel、五表 ledger、重送及原公開資料保留 |
| 原碼欄位比對 | I13 舊 Reader／AppService／DataTable 期望集對 200,782 正常／WRONG 記錄、3,271,139 存庫欄位值；16 個 numeric 儲存精度變化另驗證 |
| expertise-diff | 89,313 配對、18,317 QC；獨立 SQL 逐值與重複基數、報告恢復、重送及人工 QC 保留 |
| create-material-view | 69,778 產製、19,415 排除、81 儲存拒絕；原 SQL 21 欄、業務排序、恢復與重送 |
| BookReplay＋creat-book | 149校、15份實際DOCX；原SQL與模型逐值／重複基數／排序、714表48,076格及466,300個非CR／LF／TAB文字字元；唯讀、manifest及分節／對齊設定 |
| 書冊故障與重試 | 僅第2份DOCX寫入注入EIO；第1份已存在、exit4／BookFailed、無成品或暫存殘留；原命令重試exit0。再次指定既有結果回exit3、全部檔案hash不變 |
| 跨命令重送 | 三個寫入命令在全部階段之後重新執行原命令，不指定 operation；配號、筆數及三組報告 hash 不變 |

共用字典只初始化一次。書冊與教師產製使用到相同字典鍵時，先核對內容一致；各功能仍各自回讀核對所需參照，不略過驗證。其他獨立 runner 的預設初始化行為保持不變。

匯入完成後，以唯讀連線凍結當批全部目標記錄與五表 ledger 的有序值 hash，包括 `ULIST_IMPORT_ISSUE`。每個後續階段以及跨命令重送後都重新核對；新增歷史 fixture 不納入當批 row map，因此不會被誤認為本期資料變更。varchar 先由 SQL Server 轉 Unicode，二進位 archive 比較完整內容 SHA-256。

元培 `TVEDB:5009` 的 4 筆來源只略過公函自動補值，保留原值、來源及理由，不跳過整校匯入。馬偕的 2 筆校區投影問題及 3 筆前處理拒絕維持原處置。錯誤數量不因串接流程而歸零。

## 重現

首次依[Python操作說明](../../../tools/ulist-normalize/README.md)轉換及獨立回放，並依[匯入欄位對照](import-field-equivalence.md)建立原碼期望集；重用已驗套件時核對全部hash，不將重用宣稱成重新清洗。依[容器操作說明](../../../docker/ulist-import-mssql/README.md)完成CLI publish與BookReplay建置，再執行。第2檔故障測試需Linux的cc，測試攔截器不納入產品：

```sh
python3 docker/ulist-import-mssql/test-command-sequence.py \
  --package /private/new-normalized-package \
  --references /private/import-references-unicode.json \
  --campuses /private/latest-campus-baseline.json \
  --oracle /private/projection-oracle \
  --baseline /private/expertise-baseline.json \
  --material-references /private/material-references.json \
  --book-references /private/book-references.json \
  --skip-campus-schools TVEDB:5009 \
  --output /private/new-command-sequence.json
```

輸出路徑必須是新路徑。失敗時保留既有產物，分類修正後另開新輸出；不得改寫原始檔或既有 evidence。只有容器確認移除後，外層報告才會寫入 Passed。

## 限制與後續

I25前兩輪未完成書冊命令。second確認跨校主管交錯順序造成BookSnapshotChanged，各校內序列、重複基數與文件模型相同；穩定分組六個子清單後，third以相同快照成功通過故障與重試。出版選校順序不變、校內排序不變，沒有藉移除snapshot參數繞過問題。失敗快照及診斷摘要保留。

仍須完成實際PMingLiU、長內容跨頁及逐頁視覺檢查。I25的348項一般／77項容器測試與此全量回放分開記錄；Python27項沿用I19。原碼投影oracle不獨立證明全部候選資格；本輪使用I15品質oracle實跑原Form品質迴圈及核定差異，比對181個問題，但其正常輸入集合由候選提供。沒有執行原WinForms UI，也沒有正式DB功能驗收。
