# ERD 文件：HEIP_114_PRODUCTION

> 自動產生於 2026-02-12T10:33:05

## 概覽

| 項目 | 數量 |
|------|------|
| BASE TABLE | 252 |
| VIEW | 232 |
| ERD 聚類 | 99 |
| IN_USE | 292 |
| UNUSED | 199 |
| CODE_ONLY | 0 |

## 文件索引

- [checklist.md](checklist.md) — DBA 審視用清單（IN_USE / UNUSED / CODE_ONLY）
- [tables/](tables/) — BASE TABLE Mermaid Schema + CREATE TABLE DDL
- [views/](views/) — VIEW Mermaid Schema + 欄位定義
- [erd/](erd/) — ERD 聚類圖（依 UK 關聯自動分組）
  - [erd/README.md](erd/README.md) — 聚類索引

## 關聯推斷說明

本 ERD 的關聯**並非來自正式 FK 約束**，而是透過欄位命名慣例（`_KEY` 後綴）推斷：

1. 掃描所有表的 PK 欄位，建立 `{PK_COLUMN} → TABLE` 登記簿
2. 若子表的非 PK 欄位名稱匹配登記簿中的 PK 欄位名 → 推斷為隱式關聯
3. 排除共用審計欄位（`TRX_USER_KEY`、`TRX_USER_SERIAL_KEY`）
4. `_LOG` 表預設排除（可透過 `--include-log` 開啟）

關聯類型標記：
- `||--o{` 正式 FK
- `}o--||` 推斷 UK（欄位命名慣例）
- `||..o{` 審計 LOG 關聯
