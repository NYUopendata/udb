# 教18 Gate 3 實作與驗證紀錄

狀態：完成 Gate 3 實作與證據收集，待主 agent 審核；未進 Gate 4、未寫正式庫。

## 實作

公開 CLI `teacher-private-university-back-pay import` 只接收核定來源的正規化平面檔、manifest 與 JSON mapping。先核對原件及 mapping SHA、平面產物 SHA、來源格 checksum、工作表／表頭／列號／報告及 manifest，再驗證學年度、校碼、旗標、四個字面值與 CP950 `varchar` 位元組長度。學校鍵只用正式參照查得唯一現行鍵。JSON 預覽標示既存衝突尚未查核，因此不能提交。

SQL gateway 在單一交易內查同校舊鍵與既存業務鍵；同值忽略並保留既存 `ACTIVE`，異值或舊鍵衝突整批拒絕，缺列才新增 `ACTIVE=N`；插入例外 rollback。真 SQL 行為留 Gate 4 隔離庫驗收。拒絕時輸出實際 `.xlsx` 問題資料列，含原列號、十個原值與問題資訊；無特定來源列的結構問題原始欄留空。

## 執行結果

證據命令、stdout/stderr、exit code、TRX 存於 [`evidence`](evidence)。本次最新程式重跑：Release solution build exit 0、0 error、64 個既有 warning；教18 targeted 48/48、full unit 1761/1761、architecture 37/37，均 0 failed/skip。`git diff --check` exit 0。

真實公開 CLI JSON 預覽連接正式 HEIP 查學校參照，輸出 100 筆、written 0、`committable=false`。獨立 oracle 重新讀核定原件與正式參照，只執行 SELECT，對原件 1,000 格及目標 1,100 欄值皆零差異；正式既存 114 MOE 為 100 筆。預覽 SHA-256：`b067730e07b22eb1212b2d1bc1a4551598ca52e5d8fa139dea2ac66e021dcad6`。

真實 CLI 錯誤案例：錯 config exit 2，產生可由 openpyxl 讀取的 15 欄問題活頁簿，無來源列的十一個原始欄空白；篡改平面 F2 且同步調整 manifest 產物 SHA 仍因來源格 checksum 不符而 exit 2，問題活頁簿同樣可讀。來源列相關錯誤的十欄原值由 C# 真 XLSX 讀取測試驗證。SQL gateway 的交易案例目前使用 fake context，真隔離 SQL 及 rollback/retry 留 Gate 4。

## 界線

正式庫只作唯讀參照與既存量核對；沒有正式資料寫入。Gate 3 的 fake gateway 通過不取代 Gate 4 真實隔離 SQL 驗收，也不表示整個教18遷移完成。
