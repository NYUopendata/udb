# 校4 共用 physicalProjection 與固定 CLI

契約0.2.0。核定四個11410第二階段平面原件：高教0128修正版113/2（336列）、114/1（337列），技專113/2（513列）、114/1（490列）。高教兩檔綁工作表1，技專分別綁工作表2、工作表3，沒有原表fallback。source-facts的candidate狀態屬初始盤點歷史，核准依既有Gate A review。

```sh
python3 src/cli/tools/excel/normalize_excel.py --source '<原始.xlsx>' --config src/cli/config/school-normalization.headers.json --out '<新目錄>'
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- moe-lecture-info import --file '<normalized.xlsx>' --manifest '<manifest.json>' --target json --output '<新結果.json>'
```

JSON仍需唯讀學校key、current資格、名稱及報期參照。共用Python依JSON產生13欄：原始列號、原始列序、10個原值及presence JSON array。設立別與學校類別保留在完整原格ledger並明示未選取；不做資料庫lookup、分類mapping、預設0、current或dedup。

新generic數值policy僅接受numeric General有限Int32整數，原rawValue與invariant顯示值分開保存；numeric @／小數／溢位拒絕，文字保留給CLI業務驗證。共用physical inventory包含空row與停止後原列，不由dimension或矩陣間隙補列。CLI固定文字欄、source/output/config雜湊、實際mapping內容與工作表、presence順序及完整原格partition全部通過後才lookup；不再讀原件format或blank-tail。

既有業務保留：學校代碼Trim不補零；缺count格0、明空錯誤；先查已接受key去重再current過濾，只有接受列進dedup；key不含period，整批使用首接受列報期。未知學制原文字（含五專(日間部)）、負數、名稱與混報期warning、CP950離線投影均依原契約。

23個CLI assertion RED＋13個Python assertion RED經root gate後fill；原RED測試bytes保留不變。既有unit reader fixture改為新固定輸入，數值display由Python測試承接。另3個控制測試獨立由原Excel建立expected，拒絕丟列／重複列／等總和互換。

[Expected](expected-graph.json)綁0.2契約與七stage邊界；[Observed](observed-graph.json)由fresh Roslyn取得。[驗收runner](reproduce/run_acceptance.py)獨立讀原OOXML，不import normalizer、不用受驗JSON mapping組expected。1676原列逐格對帳，再把每列對帳到保留結果或附完整原值與原因的duplicate／not-current紀錄。最終JSON及SQL逐欄比較，原Excel保持唯讀。

正式schema／identity／collation／reference未驗；既有隔離CP950／identity fixture保留資料後append，不能視為正式匯入或部署完成。最終驗收4JSON、8SQL、四來源真CHECK回滾／重試全PASS。1676原列→1637 target（317／317／513／490）；保留4912既存列，新增4911至9823，SEQ4912→9823。全solution build/test 3077 PASS、1既有NotExecuted；Python589 PASS＋28subtests。fresh Roslyn29types／7bindings／483calls、零差異，僅限靜態邊界。

Root獨立openpyxl原件覆核PASS：1676原列與14業務欄、順序在4JSON／8SQL／4retry全部相等，4真回滾、既存列及SEQ均核實。第二agent review亦PASS，本批已提交 `db810fe947a4a565840f81710729da6080231340`。[完成收據](completion-receipt.json)與[持久封存索引](evidence-archive.json)保存完整ledger、before/after SQL快照、RED／GREEN及reproduce。

completion-receipt 的檔案 hash 對應本批實作提交前封存快照。
