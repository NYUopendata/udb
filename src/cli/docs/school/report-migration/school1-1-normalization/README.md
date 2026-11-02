# 校1-1 固定正規化入口驗收

限定 114 年高教與技專兩份核准原件，JSON mapping → 共用 Python → 固定格式 CLI → 隔離 SQL 已通過；正式結構與參照未驗，root 覆核通過，實作提交 `28a9869690039b02566b3d456dff3712ef1eb8f1`。[機器摘要](acceptance-summary.json)。

| 原件 | 原列 | 每次目標列 | 重複／隔離 |
| --- | ---: | ---: | ---: |
| 高教 | 1846 | 1846 | 0／0 |
| 技專 | 1173 | 1173 | 0／0 |

兩原件共 3019 列全部逐列對帳。獨立 openpyxl 原件 reader 與參照快照產生 expected，逐格核 Python 產物，逐欄核 JSON 及 SQL；費用範圍文字原樣保留。root 另以獨立腳本直接讀原件，比對 2 JSON、4 次 SQL 及 2 次重試，未 import normalizer 或驗收 oracle。

隔離庫沿用既存 9058 列與 SEQ 9057，不清空／重設。兩 profile 各兩輪成功及一次失敗回滾後重試，共新增 9057 列，最後 18115 列／SEQ 18114。兩次真正 CHECK bulk failure 的全部既存列及序號均不變；JSON 操作零寫入。identity 空號不回補。

固定入口驗證 manifest schema、原件／mapping／產物雜湊、mapping 原物件、profile、路徑、工作表、固定表頭及列數。拒絕公式、合併儲存格、增欄、換序、重複儲存格、列號缺口與空白截斷。共用 Python 平面 mapping 同樣產生 mapping 追溯資訊；業務聚合、查表及寫入仍在 CLI。

Behavior RED 為 19 個 C# 拒絕案例、4 個 Python provenance 案例及 1 個原列 ledger 案例，另 4 個控制通過。schema 首次測試因 jsonschema 版本不符而失敗，不算 RED；修復依賴後在 pre-fill 隔離快照取得缺四個必要欄位的 assertion，僅記為 remediation RED。來源快照、精確命令、完整 log、TRX／XML 及 hash 分別保留。

最終 solution build 通過；.NET 2999 passed／1 既有 skip；Python 538 passed＋28 subtests passed。[架構覆核](architecture-review.json)：fresh Roslyn 3 projects／0 compilation errors、七角色 binding 正確；Effect／Pure annotation 另核 source，scanner 限制明列，未以圖譜代替資料驗收。

保留 0.6 的 NBSP 與既有 CP950 兩相容字儲存投影，不宣稱 SQL Unicode 逐碼位保真。舊初期 historical_sequence_gap 保留；本次未存取正式資料庫、未發布。
