# 校3 共用 physicalProjection 與固定 CLI

本頁記錄較早的契約0.3.0驗收：核定11410第三次高教5713原列、技專3104原列，當時 SQL 使用 `YEAR` overlay。該批 evidence 保留為歷史資料；依2026-10-07使用者決議，現行 CLI 已把來源 YEAR 字串直接映射至正式 `RPT_MST_KEY`，新映射隔離 SQL 驗收已通過，詳見[最新驗收紀錄](../acceptance-2026-10-07-rptmstkey.md)。正式匯入仍維持舊程式。

```sh
python3 src/cli/tools/excel/normalize_excel.py --source '<原始.xlsx>' --config src/cli/config/school-normalization.headers.json --out '<新目錄>'
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- graduate-credit-structure import --file '<normalized.xlsx>' --manifest '<manifest.json>' --target json --output '<新結果.json>'
```

JSON模式仍需唯讀學校與學制參照。共用Python依JSON格式policy產生21個固定文字欄：原始列號、原始列序、18個值欄與存在欄位順序。原物理格缺席、明空、學制值的物理順序保留；CLI驗證provenance、固定欄、presence與完整原格去向後才執行lookup及業務規則。

原實體row清單包括空row，不以dimension或矩陣間隙補列。AREA預留量為最後實體row號減一；讀入列ordinal按原物理列枚舉，因此NoCenter排除保留原AREA缺口。遇首個全物理空列，該列與其後原列全數進excludedRows及報告；非選取欄位仍留原值及理由。

Python有限數值profile只處理numeric General／@：binary64 G15、有限、絕對值小於1e8、display最多兩位小數；文字學分不改。原格rawValue與display value分列保存。例如高教J1356的154.19999999999999顯示為154.2，這是已核定Excel顯示語意，不宣稱原文字位元不變。CLI不再處理原Excel格式與blank-tail。

原21 CLI＋10 Python有效assertion RED先經root審查。CLI測試fixture後發現延遲LINQ捕捉迴圈變數，outputs與sourceCells改立即ToArray；原RED保留，修正後21案另以舊reader重跑assertion RED，再恢復最終runtime取得GREEN。此補證不宣稱原測試bytes不變。3個原件oracle控制測試另證少列、重複列、總和不變互換仍被拒。

[Expected Graph](expected-graph.json)鎖定0.3契約與原七角色；[Observed](observed-graph.json)由fresh Roslyn產生。[驗收runner](reproduce/run_acceptance.py)獨立讀原OOXML建立expected，逐原格核對ledger與display，對最終JSON及SQL逐欄比對；不以normalized或受驗mapping建立expected。另由root在轉換前獨立openpyxl預讀再次逐欄審查。

最終驗收2JSON、4SQL、兩來源真CHECK回滾／重試全PASS；保留264421既存列，新增264420至528841，SEQ290872→581743。原件8817列完整對帳，高教57130與技專31010個target rows逐欄核對，技專3個NoCenter排除原列與原因保留。全solution build/test 3054 PASS、1既有NotExecuted；Python573 PASS＋28subtests。fresh Roslyn28types／7bindings／479calls、零差異，僅限靜態邊界。

Root獨立openpyxl原件覆核PASS：8817原列→88140target、16業務欄與順序、AREA群組／ordinal／兩段SEQ全部相符。技專排除原Excel520／521／1117列（名稱含中心），原列與原因完整留在review。第二agent review亦PASS，本批已提交 `d6b92af8d69419822c93d7f7dbee133dbf739f2b`；[完成收據](completion-receipt.json)與[持久封存索引](evidence-archive.json)保存完整來源ledger、前後SQL快照、RED／GREEN與reproduce。正式writer欄位契約不變。

completion-receipt 的檔案 hash 對應本批實作提交前封存快照。
