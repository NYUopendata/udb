# 一覽表隔離資料庫驗收

本目錄只在獨立Docker容器建立資料庫。正式資料庫只允許讀取schema及所需基準資料，不執行CREATE、INSERT、UPDATE、DELETE或功能驗收。

`campus-schema-source.json`是透過slnOpenInfo/Web.config的IP_Conn唯讀查詢取得的三表metadata；`campus-schema.sql`保留欄位型別、nullable、collation、PK與三個RPT_SEQ的IDENTITY。範圍限校區QueryService所需SYS_B_PERIOD、SYS_B_UNIVERSITY、SYS_B_UNIVERSITY_AREA；不是完整19表初始化，也未宣稱包含正式庫全部索引、權限、觸發器或相依物件。

先在repository根目錄完成`src/ulist-cli/scripts/verify.sh`，再執行：

```sh
python3 docker/ulist-import-mssql/test-campus-query.py --report /private/campus-verification.json
```

需要Docker、Python openpyxl及pymssql，以及本機已有的SQL Server 2022 image。腳本解析該image的實際digest後啟動獨立容器，名稱含隨機尾碼、動態port只綁127.0.0.1、不掛載其他資料庫volume。帳密隨機產生於受限暫存目錄，測完移除容器。CLI使用db_datareader帳號，額外DENY資料寫入與EXECUTE；初始化由同一容器的獨立管理連線完成。

驗收涵蓋最新年度＋SECOND、最新年度缺SECOND不得退回前一年、同年THIRD不納入、明示舊年度、Y／N、重複舊列、無匹配、無效旗標、來源值不覆蓋及兩個相同來源值仍各自保留。加入每校恰好一Y／其餘N規則，缺Y整校待處理。核對7筆逐值結果、來源活頁簿hash、DB筆數及寫入拒絕；同批一次查詢由xUnit＋NSubstitute另驗證。

若要回放原始標準化結果，增加`--baseline-snapshot /private/latest-campus-baseline.json --standard-workbook /private/standard.xlsx`。snapshot是校區唯讀匯出，包含ReadCampusBaseline.sql欄名的rows陣列。資料只複製到新容器；查詢未使用的必要欄位以明示測試值初始化，因此此驗收不能延伸成所有legacy欄位等價。腳本逐筆獨立算預期值，另產生受限權限的comparison.json；不要將原始校區或教師資料加入Git。

重現本次核定跳過時，增加`--skip-campus-schools TVEDB:5009`；驗證器會逐列核對Skipped狀態與原值，跳過校不計入唯一Y已通過校數。
