# 校務評鑑認可結果資料庫作業

本目錄保存可執行的資料庫作業資產；業務規則的正式來源為
[`../../../design/specs/institutional-evaluation-audit/README.md`](../../../design/specs/institutional-evaluation-audit/README.md)。

| 檔案 | 用途 | 執行狀態 |
| --- | --- | --- |
| `20260714_sird_institutional_evaluation_activate.sql` | 建立具原子稽核能力的啟用預存程序 | 建立／更新定義，不直接更新資料 |
| `20260714_sird_institutional_evaluation_deactivation_audit_backfill.sql` | 補登 2026-07-14 已完成之 20 筆停用的異動前快照 | 僅供核准後執行 |

## 作業邊界

- 所有寫入均須由呼叫端顯式開啟交易，檢查輸出後才可提交。
- 正常異動使用 `Update` 稽核類型；歷史漏記僅能使用 `Backfill` 稽核類型。
- 本目錄是可執行 SQL 的唯一位置；`core/design/specs/` 不放 SQL 語法。
- 資料庫 View 的部署 DDL 亦屬作業資產，應放在 `core/operations/database/views/`，不放在 repository 的 `view/` 知識投影層。
