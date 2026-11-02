# 原始來源至同一容器的連續驗收

本驗收連接 Python 原始檔清洗、CLI 匯入、教師專長差異、教師資料產製及書冊內容查詢。最後一段執行容器專用 BookReplay，尚未執行完整 `creat-book` 的 DOCX 產出與渲染；不能以本報告宣稱四命令全部驗收完成。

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
| BookReplay | 149 校、規劃 15 檔；原 SQL 與 BookModel 顯示內容、重複基數、排序及查詢唯讀性 |
| 跨命令重送 | 三個寫入命令在全部階段之後重新執行原命令，不指定 operation；配號、筆數及三組報告 hash 不變 |

共用字典只初始化一次。書冊與教師產製使用到相同字典鍵時，先核對內容一致；各功能仍各自回讀核對所需參照，不略過驗證。其他獨立 runner 的預設初始化行為保持不變。

匯入完成後，以唯讀連線凍結當批全部目標記錄與五表 ledger 的有序值 hash，包括 `ULIST_IMPORT_ISSUE`。每個後續階段以及跨命令重送後都重新核對；新增歷史 fixture 不納入當批 row map，因此不會被誤認為本期資料變更。varchar 先由 SQL Server 轉 Unicode，二進位 archive 比較完整內容 SHA-256。

元培 `TVEDB:5009` 的 4 筆來源只略過公函自動補值，保留原值、來源及理由，不跳過整校匯入。馬偕的 2 筆校區投影問題及 3 筆前處理拒絕維持原處置。錯誤數量不因串接流程而歸零。

## 重現

先依 [Python 操作說明](../../../tools/ulist-normalize/README.md)重新轉換及獨立回放，並依 [匯入欄位對照](import-field-equivalence.md)建立原碼期望集。依 [容器操作說明](../../../docker/ulist-import-mssql/README.md)完成 CLI publish 與 BookReplay 建置，再執行：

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

完整 DOCX／渲染、長內容跨頁及最終 QA 仍需完成。原碼投影 oracle 不獨立證明全部候選資格；181 個匯入 issue 的欄位是報告對資料庫，不是完整原 Form 品質流程實跑。一般 314 項測試沿用 I13、52 項容器 xUnit 沿用 I11，與本輪全量連續驗收分開記錄。
