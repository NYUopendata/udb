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

## 完整目標表與配號驗收

[full-schema-source.json](full-schema-source.json)為正式庫唯讀metadata，包含19張目標表及7張參照表、415欄、20個IDENTITY；[01-legacy-schema.sql](01-legacy-schema.sql)由此產生。保留順序、型別、長度、nullable、collation、identity、default及PK／unique／索引欄位。本次26表沒有CHECK、FK或trigger；若日後出現這些額外行為，產生器會拒絕略過，要求先補相容處理。正式庫教師表有歷史刪欄留下的column_id缺號，容器不仿造內部編號，仍逐一比對有序欄名及其餘已擷取屬性。不複製實體filegroup、統計資料、壓縮及伺服器設定。

唯讀collector與離線DDL產生器分離，collector只含固定SELECT，不執行產生的SQL；所有命令拒絕覆寫已有輸出：

```sh
python3 docker/ulist-import-mssql/schema_metadata.py --config /private/Web.config --output /private/new-schema.json
python3 docker/ulist-import-mssql/generate_schema.py --metadata /private/new-schema.json --output /private/new-schema.sql
```

容器整合測試是獨立xUnit專案，沒有正式連線設定參數；只有下列runner會建立臨時連線檔並傳給測試。須在`src/ulist-cli`執行locked restore，再回repository根目錄啟動：

```sh
cd src/ulist-cli
dotnet restore tests/IPWeb.Ulist.IntegrationTests/IPWeb.Ulist.IntegrationTests.csproj --locked-mode
cd ../..
python3 docker/ulist-import-mssql/test-full-schema.py --output /private/new-schema-verification.json
```

runner建立全新loopback容器、固定測試DB及用途標記，重建26表後從catalog逐欄回讀比對；測試程式再次檢查loopback、測試DB名與用途標記，缺設定直接失敗。原11項xUnit涵蓋：12碼十六進位配號、8個並行交易共800鍵不重複、配號與業務列共同rollback、Int32容量、空批／負數／缺SEQ_RPT、跨連線交易拒絕，以及實際SqlBulkCopy小數儲存與教師450／查詢250字上限。

舊版IPEntities.GetsysKey是SYS_SEQ.NOW_VALUE的Int32計數，不是SQL SEQUENCE；新SqlReportKeyAllocator以UPDLOCK／HOLDLOCK參與呼叫端交易，不自行commit，不代填缺少的SEQ_RPT。其格式與容量依原碼，START_VAL／MAX_VAL／ID_LEN也不自行解讀成新規則。驗收計數由合成fixture起算，沒有讀取或使用正式配號值。

numeric(18,0)實測SqlBulkCopy把1.25→1、1.50→2、-1.50→-2。這是相容行為證據，完整匯入尚須將原值與實際儲存值差異列入結果，不能無聲捨入。書冊View只封存在metadata、未部署或驗收；字典種子及完整匯入已於I6／I7接線，其他三命令仍待完成。

## 完整import validate容器回放

[reference_snapshot.py](reference_snapshot.py)只以固定SELECT讀指定年度／學期、SYS_SYSTEM_DET及CITY字典；不讀教師或正式配號值，不執行功能驗收。匯出到私人目錄：

```sh
python3 docker/ulist-import-mssql/reference_snapshot.py --config /private/Web.config --year 114 --semester 1 --output /private/new-reference-snapshot.json
```

[驗收runner](test-import-validation.py)不接受正式連線，建立新的loopback SQL容器與26表，以已封存的校區／字典作查詢fixture，其餘未使用必要欄位填合成值。CLI帳號只有SELECT並明確拒寫：

```sh
python3 docker/ulist-import-mssql/test-import-validation.py \
  --package /private/normalized-package \
  --references /private/new-reference-snapshot.json \
  --campuses /private/latest-campus-baseline.json \
  --output /private/new-import-validation.json --skip-campus-schools TVEDB:5009
```

runner實際呼叫已publish的CLI，逐一核對107,074來源身份在Accepted／Excluded／Rejected中恰好一次、Issues列數、輸入hash及26表前後筆數，並實測寫入權限拒絕。結果目錄只含私有產物，不加入Git。此驗收證明validate流程與結果守恆，不證明17表已寫入或全欄位與舊WinForms等價；容器測畢移除。

## 完整import commit、重送與恢復

[02-import-ledger.sql](02-import-ledger.sql)是CLI新增五表，不屬正式庫metadata。test-full-schema.py先驗證26表metadata，再初始化ledger並執行19項容器xUnit；新增8項涵蓋完整候選逐欄寫入、四種WRONG、兩種中途失敗回滾、同批重送／並行、明示替換、section並存及報告發布／損壞狀態。缺隔離標記時拒絕測試。

[全量commit runner](test-import-commit.py)同樣不接受正式連線，建立新的loopback容器，CLI使用該容器限定的讀寫帳號：

```sh
python3 docker/ulist-import-mssql/test-import-commit.py \
  --package /private/normalized-package \
  --references /private/new-reference-snapshot.json \
  --campuses /private/latest-campus-baseline.json \
  --output /private/new-import-commit.json --skip-campus-schools TVEDB:5009
```

驗收107,074來源身份、200,963筆候選記錄、row map、issue與報告封存hash，重送原命令確認無重插或配號；原公開學校保留。獨立Python逐筆核對89,059教師姓名／外部ID／專長／代理姓名、9,256學制的三個decimal及所有issue欄位。報告依輸入資料可能exit2／Committed=true，代表成功提交但仍有資料問題。

與validate runner不同，這裡的容器本來就預期增加候選與ledger；另保留只讀帳號並確認拒寫。測完移除容器。未執行原WinForms全欄位oracle；數量、鍵及上述欄位核對不能代替全部業務等價。
