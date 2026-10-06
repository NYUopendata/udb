# 校17 JSON mapping 與共用 Python flatten 核准修訂

## 範圍

三份原始資料：技職司校17工作表A:L 148列、高教司113下與114上公告工作表1 U:AF，各148列中選一般大學、宗教研修學院74列。其他工作表與左側112-1歷史區塊不匯入。

四份既有平面表新增共用JSON mapping，仍各自獨立append輸入，不合併/覆蓋raw。113/全的高教原始回填屬不同版本，僅盤點不當本次期別來源。

## 結構mapping

JSON指定source column區塊、完整三層materialized表頭、9個output column索引、資料來源分類與期別、class selection、ratio檢查及核准排除列條件。共用runtime不得按校17名稱分支。

來源columns均採1-based索引；三raw的輸出相對索引為[1,2,5,7,8,9,10,11,12]。高教sourceRange[21,32]、技職[1,12]。class filter高教第4欄一般大學/宗教研修學院；技職第4欄技專校院。

## 資料完整性

來源XML儲存值保持字串精度，不格式化百分比，不計算覆寫formula。所選ratio公式必須匹配JSON宣告的同列counts加總公式，必須存在cache。Decimal(cache*100) 與所選counts計算比例四捨五入至2位必須一致，輸出仍原cache。非法公式、缺cache、未知錯誤cell、未知空counts皆拒絕整份產物。

使用者核准技職114/上/1148四count空與兩#DIV/0!、高教114/上/1R04四count皆0與兩#DIV/0!精確隔離；高教兩期原始校碼1195保持1195，不轉1085，新碼由呈現機制處理。既有平面表1085依原值保留，來源差異明示。排除列必須精確期別+校碼+原值条件命中一次，並保存整個實體原列、source sheet/row、理由。未命中或多命中不得默默忽略。

不得根據外觀百分比乘除100、不能從檔名猜年度、不能在Python補0或讓錯誤列無紀錄消失。

## Provenance與CLI

共用manifest保存configPath/SHA/configId/sourcePath/SHA/sourceSheet/header rows/data boundaries、輸出file SHA/9headers/rowCount/source row mapping、排除完整原列與理由、formula cache audit。config/output/manifest/原件及artifact paths不同、no symlink、new outputs only。

校17CLI接受共用school manifest，認證上述檔案雜湊與mapping、9欄輸出與source row mapping；保留原manifest bytecopy的舊行為。使用原始path維持HEDB/TVEDB判斷。維持既有year/semester/university/period/count/ratio parser、append雙表原子transaction。正常化排除不代表正式參照已確認。

## Gates

A契約/Expected hash鎖定；B新Python與.NET assertion RED、solution build/discovery exit0；C所有既有tests+new GREEN以及true Roslyn；D新loopback14384精確render SHA覆核；E每profile原件→flatten→CLI JSON→SQL逐欄、連續repeat不reset、雙表late failure rollback+retry+identity gaps。核准排除原列/其他class行完整對帳，不用worker自生Expected取代root oracle。原件SHA不變。

## JSON contract fields

`projection.sourceColumns` 使用實體1-based索引，`outputColumns`、`rowSelection.column`、`requiredNumericColumns`、`ratioChecks` 使用選取區塊1-based索引；所有索引嚴格驗證。`expectedPeriods` 為前兩輸出欄的允許值，來源值不改寫。`rowExclusions.key` 與 `expectedValues` 均用區塊欄號及精確字串值，精確排除必須各命中一次。class未選取列完整列入selection排除報告，與核准問題列分開記錄。所有manifest保留完整實體原列及排除原因。

只有明定raw比例欄允許同列四counts比率公式，flat不允許公式；空公式cache、異列/外部/其他算式、不一致cache、未知Excel error、缺numeric及不符期別均拒絕；不依schema或檔名猜來源業務。

新manifest schema仍為`ipweb.school.normalized-sheet.v1`，新增`projectionVersion:1`、`configPath/configSha256`、`sourceRowNumbers`、`excludedRows`、`formulaChecks`、`configMapping`。CLI核對config檔案雜湊、實際mapping與manifest副本一致、校17target/9headers、輸出sheet/count/source row array一致；CLI回傳原始列號供diagnostic，來源path保留供dataSource。existing manifest v1與bare-file模式不變。

七profile每輪596主列、2384明細，兩輪及每profile late failure後retry共1788主列、7152明細加各表sentinel1列；沒有使用正式schema/參照。
