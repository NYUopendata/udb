# 校1-2 共用前處理與固定 CLI 驗收

契約 0.2.0，限已鎖定的 114 高教、技職司兩份原件。JSON 定義原表欄位與純結構 unpivot；Python 輸出 `原始列號、學年度、學校代碼、來源分類欄名、費用` 五欄。CLI 只接受固定文字欄、共用 manifest 與完整原列原格 ledger；分類代碼、學校參照、費用業務規則保留於 CLI。

```sh
python3 src/cli/tools/excel/normalize_excel.py --source '<原始.xlsx>' --config src/cli/config/school-normalization.headers.json --out '<新產物目錄>'
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- moe-tuition-fee-standard import --file '<normalized.xlsx>' --manifest '<manifest.json>' --target json --output '<新結果.json>'
```

JSON 模式仍需唯讀學校參照；連線設定不放命令列。SQL 模式須先核准目標環境。舊 `normalize_moe_tuition_fee_standard.py` 僅保留歷史重現，其 byte-copy manifest 不再受新 CLI 接受。

| 原件 profile | 原始列 | 實體費用格／每次目標列 |
| --- | ---: | ---: |
| 技職司 MOE | 73 | 285 |
| 高教 HEDB | 74 | 1184 |

缺席格不輸出，明確空白格保空字串；零分類原列保留於 inventory。原件格式 3 整數顯示、舊空白尾端停止語意由明定 JSON policy 處理；公式、合併格與未核准數值格式拒絕。Ledger 保原座標、raw 值、型別、format 與 display；每格恰好對應 output 或明示 omission，不能少列後只改 count/hash 就通過。

驗收直接以原件 OOXML 建 expected，未使用 normalized 或共用 mapping 產生 expected。147 原列全數對帳，獨立 root openpyxl 在轉換前預讀的 expected 另核 2 JSON、4 SQL 與 2 retry 的每筆五業務欄和順序。SQL runner 同時核 13 target 欄、型別、日期、SEQ、identity 及既存列；原件 SHA 未變。隔離 `127.0.0.1:14365 / IPWEB_SCHOOL12_20261005` 保留既存 4408 列，雙輪加兩次重試新增 4407 至 8815；兩來源 CHECK 真失敗均完整回滾，無 reset/reseed。正式資料庫未連線；正式 schema/identity/reference 未驗，既有 simulated reference 與 identity overlay 限制保留。

23 個有效 assertion RED（13 CLI＋9 Python＋1 cell partition）經 root 審查後 fill。Python explicit-blank 測試 helper 曾把尾端空欄 trim 掉，修正為先驗每列五個實體格再 pad 解碼結果；舊 RED 原碼快照保留，不宣稱測試完全未改。完整 solution build/test：3013 PASS、1 既有 NotExecuted；Python 547 PASS＋28 subtests。Fresh Roslyn 27 types、7 bindings、395 calls，Observed/Expected 零差異；僅證明已宣告靜態邊界，資料等價由原件驗收證明。

[Expected](expected-graph.json)、[Observed](observed-graph.json)、[驗收 runner](reproduce/run_acceptance.py)、[root 獨立覆核](reproduce/root_original_review.py)、[封存索引](evidence-archive.json)。封存含有效 RED 原碼／命令／完整 logs、normalized manifest/report、原件 ledger、SQL snapshots、全套 TRX/XML 與 fresh Roslyn；排除所有 appsettings 與憑證。執行命令與當時工作目錄在各 process.json／run.sh，絕對路徑保留作當時證據；重現須使用自己的隔離設定且先驗容器及資料庫 guard。

本批已通過 root 覆核並提交 `4ab221a4bd1394e6bc4fc258d9304fd562add61c`；下一表校2。completion-receipt 的檔案 hash 對應此實作提交前的封存快照。
