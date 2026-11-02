# 校5獨立審查結果

PASS（含架構 scope 與停止機制補驗）。school_normalization 實作，root 獨立審查。

- RED 證據已獨立核實 23 個 C# assertion failure；Python 3 controls PASS，未冒稱 RED。
- CLI 固定 28 文字欄，座標採 base26 支援 Z/AA/AB；數值格式由共用 Python + JSON 處理，缺項拒絕、不補 0，空白報錯。完整原格分配、順序與 manifest 綁定在 lookup 前驗證。
- Root 以 openpyxl 直接重讀原始 Excel，比對實作前預讀相同。147 原列各 23 指標，共 3381 筆；10 業務欄及順序對 JSON、兩輪 SQL、retry 全數相符；23 指標總和與 source facts 相符。獨立腳本未匯入 normalizer 或實作者 oracle。
- 真 SQL CHECK failure 的 before/after 與 sequence 相同；既存 10144 列未變，最終 20287 列。所有 receipt artifact SHA 核實。
- 直接解析 TRX：3100 passed、1 既有未執行；Python XML 623 testcase（含 subtests）零 failure/error。build、test、collect、Roslyn exit 全 0，scanner diagnostics 為 0。

完成範圍限核准 STAT114 原件及隔離資料庫。正式 schema/reference 尚未驗證；未連正式資料庫、未 push。校3正式 Issue327 仍 pending。下一張校6。

架構 scope selector 將校6 AvgFee 誤納，type_drift gate 失敗；串接 shell 缺 fail-fast 導致 SQL 驗收先執行。必須保留原失敗、修 selector 並補 scope regression 與 fail-fast；修後 gate PASS 且 runtime/assembly SHA 與既有驗收相同才准沿用 SQL 證據。Expected 不得更改。

補驗：root 核實 scope remediation 的 2 assertion RED＋1 control PASS 與全部 SHA；修後 3/3 GREEN，校5同source檔新helper及新slice檔仍觸發drift、校6正確排除。Observed 30 types／7 bindings／461 calls，errors 0，Expected 未改。待 fail-fast 與 runtime/assembly 同一性 receipt 完成才封存。

最終補驗：root 獨立核實 completion receipt 所有檔案 SHA，重新執行 verify-only exit 0，確認 runtime/assembly 未變；6 scope/fail-fast regression 零 failure/error。准沿用先前隔離 SQL 證據，順序偏差明示保留，不宣稱當時已有 fail-fast 保護。closeout gate 已通過。
