# ERD 文件：HEIP_114_PRODUCTION

> 自動產生於 2026-02-12T18:08:28

## 概覽

| 項目 | 數量 |
|------|------|
| BASE TABLE | 252 |
| VIEW | 232 |
| IN_USE | 146 |
| UNUSED | 106 |
| CODE_ONLY | 0 |

### 統計口徑說明

- **`BASE TABLE` / `VIEW`**：實際存在於資料庫中的資料表與檢視數量。
- **`IN_USE` / `UNUSED` / `CODE_ONLY`**：依據程式碼掃描結果標記的物件狀態，**統計範圍預設僅包含 `BASE TABLE`**（排除 `VIEW` 與 `_LOG` 表）。
  - `IN_USE`：資料庫存在且程式碼有引用
  - `UNUSED`：資料庫存在但程式碼無引用（候選移除）
  - `CODE_ONLY`：程式碼引用但資料庫中無此表
- 若使用 `--include-views` 或 `--include-log` 參數，統計範圍會擴展至對應物件類型。
- 詳細的物件清單與引用情況請參閱 [checklist.md](checklist.md)。

## 文件索引

- [checklist.md](checklist.md) — DBA 審視用清單（IN_USE / UNUSED / CODE_ONLY）
- [tables/](tables/) — BASE TABLE Mermaid Schema + CREATE TABLE DDL
- [views/](views/) — VIEW Mermaid Schema + 欄位定義
