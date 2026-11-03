# 教11 Gate 3 Observed Graph

狀態：**Gate 3 待主 agent 審查**。對照 [鎖定 Expected Graph](expected-graph.md)；SQL 路徑尚待 Gate 4 隔離庫驗收。

```mermaid
flowchart TD
  A[三份核定原件 219 + 222 + 6] --> N[三份 JSON mapping + 共用 Python]
  N --> F[平面 XLSX + manifest + validation report]
  F --> C[CLI teacher-nonregular-count import]
  C --> V[Validate: 原件 SHA、mapping/平面/report SHA、sheet、13 欄、列號]
  V --> B[ApplyBusinessRules: 1125 覆蓋、1085 新增、1195 排除]
  B --> S[ShapeTarget: 441 候選、MOE、比率二位一般十進位]
  S --> P[來源主檔唯一 key + 自然鍵碰撞]
  P --> J{target}
  J --> Q[JSON preview: 447 原列、零寫入]
  J --> X[SQL transaction: 既存同鍵同值忽略、異值拒絕]
  X --> I[SEQ_RPT + 缺鍵 insert + commit / rollback]
  Q --> R[ProjectResult: 原列、原因、來源摘要、總數]
  I --> R
```

| Expected 節點 | Observed 與證據 | 狀態 |
| --- | --- | --- |
| Python | 三份平面產物各 219／222／6 列；來源與平面 worksheet XML 共 5,811 格字面值零差，二位比率零差 | Gate 2 已驗 |
| Validate | CLI 驗核定來源 SHA、manifest／report、mapping／平面 SHA、sheet、表頭、列號及 13 格；原件逐格核對由 Python 與 Gate 4 獨立 oracle 承擔 | 實作完成 |
| ApplyBusinessRules | 447 原列中 441 ready、1125 主檔 3 superseded、1195 主檔 3 excluded；修正檔 1085 新增 3，1125 覆蓋 3；四位 ASCII 大寫英數校碼原樣保留 | JSON CLI 預覽及合成異常已驗 |
| ShapeTarget | 來源科學記號按十進位值解析；二位 AwayFromZero，寫入一般十進位字串，長度不超過 6；固定 `YEAR=114`、`DATA_SOURCE=MOE` | 單元與先前 CLI 預覽已驗 |
| PrepareWrite | 來源主檔查唯一 `UNIVERSITY_KEY`，來源自然鍵無碰撞；SQL 既存比對在交易內執行，含六整數、比率、serial key 與 HAVE_DATA；異值回報欄位差異 | 來源查詢已用正式唯讀連線預覽；SQL 隔離庫未驗 |
| Commit | 缺鍵才配 `SEQ_RPT`，建 18 欄 DataTable 新增；同值忽略，異值整批拒絕，例外回報 rollback | 僅編譯及單元覆蓋；Gate 4 真 SQL 待驗 |
| ProjectResult | 每列輸出來源、原列號、完整 13 格、狀態、原因；新增來源 SHA／sheet、各來源筆數及 1125 雙向對應原列位置；可定位原列的前置拒絕輸出 `issues` | 最新 JSON CLI 預覽與合成拒絕案例通過 |

實作期間曾將原件逐格回讀放在 CLI `ReadSource`；主 agent 指出不符 SOP 後已移除。CLI 現以平面 XLSX 及追溯 manifest／report 作輸入，只讀原件位元組計算鎖定 SHA；逐格原件對帳仍由 Gate 2 Python XML 證據及 Gate 4 獨立 oracle 負責。Expected Graph 保持原版。

`PrepareWrite` 在 Observed 中分成共用的來源主檔／碰撞驗證與 SQL 專有的交易內既存比對；JSON 預覽不查既存表，因此只能標 `ready`，不能推論 SQL 重匯的 `ignored`／`rejected`。這是對 Expected 圖單一節點的實作拆分，Gate 4 須驗 SQL 路徑。

前置拒絕中可定位原列的來源值、修正鍵、重複鍵、來源主檔缺失或歧義、自然鍵碰撞，會以 `issues` 輸出來源、原列號、完整原格與原因。缺檔、manifest／report 結構錯誤等尚無可信原列的錯誤，只報具體來源與錯誤，不虛構原格。SQL 既存異值在逐列結果保留 13 格與欄位差異。


Gate 3 教11目標測試 30／30、全套 unit 1,504／1,504、architecture 37／37。前置拒絕修補後的真 CLI 預覽 447→441、3 superseded、3 excluded、六個 1125 雙向原列參照、比率無科學記號且長度皆不超過 6，零寫入；摘要見 `evidence/gate3-preview-issues-summary.json`。先前一次重跑遇正式唯讀來源主檔的 SQL pre-login TLS handshake 失敗；在單次唯讀命令的環境連線參數明示 `Encrypt=False;TrustServerCertificate=True` 後通過，未改程式或設定檔。正式庫保持零寫入。SQL 交易及隔離庫資料驗收仍待 Gate 4。
