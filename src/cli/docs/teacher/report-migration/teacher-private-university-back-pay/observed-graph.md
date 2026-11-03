# 教18 Gate 3 Observed Graph

狀態：Gate 3 實作後觀測，待主 agent 審核；隔離 SQL Gate 4 尚未執行。以 [Expected Graph](expected-graph.md) 為比較基準。

```text
核定原始 Excel（唯讀）
  → 教18 JSON mapping
  → 共用 Python 正規化
  → 平面 Excel + 轉換報告 + manifest
  → 公開 CLI teacher-private-university-back-pay import
  → 原件／mapping／平面／manifest／report SHA 與來源格 checksum 驗證
  → 114 年／旗標／欄長／來源重鍵／唯一現行學校參照驗證
  → 一原列對一 raw 模型
  ├→ JSON 預覽：100 列、正式校參照 SELECT、正式目標零寫入
  └→ SQL gateway：交易中查舊校鍵與既存業務鍵，判斷忽略／拒絕／新增
       （目前由 fake gateway 測試；真隔離 SQL 尚未驗收）
拒絕 → XLSX 問題資料列；真 Excel 讀取已驗證
```

| Expected 節點 | Gate 3 Observed | 判定 |
| --- | --- | --- |
| 原件→平面與可追溯 manifest | 共用 Python 100 列、1,000 格與原件相同；hash/lineage 見 Gate 2 證據 | 相符 |
| CLI boundary | 公開 dispatch、必填 `.xlsx` 問題路徑、核定 SHA、source data checksum、header/shape/manifest/report 檢查 | 相符 |
| 業務值與現行鍵 | 100 個正式現行校參照唯一；四個 `-` 原值與 `否→N`；非法、空白、CP950 varchar 位元組過長有拒絕測試 | 相符 |
| 一原列對一目標 | JSON 100 列；與原件 1,000 格及獨立建模的 1,100 目標欄值零差異 | 相符 |
| JSON 不可提交 | `existingConflictCheck=not_run`、`committable=false`、`written=0` | 相符 |
| SQL 交易與重匯 | fake gateway 覆蓋新增、同值忽略、異值／舊鍵拒絕、插入例外 rollback | 程式路徑存在；真 SQL 待 Gate 4 |
| 問題 XLSX | 公開 CLI 錯誤產出實際 XLSX，openpyxl 可讀；row-specific 完整十欄由 C# 真活頁簿測試；無原列問題前十一欄空白 | 相符 |
| 隔離 SQL 逐欄驗收 | 尚未執行 | Gate 4 待辦 |

正式 HEIP 僅以 SELECT 取得學校參照及獨立 oracle 對照既存筆數；此觀測不代表正式資料寫入或隔離 SQL 驗收完成。
