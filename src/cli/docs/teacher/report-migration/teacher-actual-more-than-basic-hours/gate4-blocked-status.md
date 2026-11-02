# 教20-1 Gate 4 目前狀態

> 最新狀態（2026-11-02）：使用者已裁定保持原字，Unicode隔離raw驗收已通過，正式schema仍待另案。見[最新驗收](gate4-unicode-acceptance-20261102.md)。以下保留2026-10-13歷史阻塞原文。

狀態：**等待使用者裁定字形八列；Gate 4 未通過。** 2026-10-13 停在隔離 SQL 寫入前。沒有正式資料庫寫入、沒有隔離資料庫建立或寫入，沒有更新 teacher migration 完成清單，也沒有 commit。

## 已核對

- [字形 blocker](gate4-glyph-blocker.md)與[只讀機器證據](evidence/gate4-glyph-collision.json)：來源第 4362、4363 列的 `料`（U+F9BE）在正式 `department_name varchar(150) COLLATE Chinese_Taiwan_Stroke_CI_AS` 轉為 `0xAEC6`，與正式既存 `料`（U+6599）完全相同；涉及八個原因候選列。此處不可直接沿 C# 字串不同判斷為可插入。
- [獨立原件→平面→公開 CLI JSON oracle](evidence/gate4-original-flat-json-oracle.json)：原件／平面 296,395 格差異 0；CLI 預覽有效原值 296,343 格、目標 624,844 欄值差異 0。技職 5,456 原列中排助教四列，剩 5,452 群／21,808 原因；MOE 20,497 原列聚為 8,749 群／34,996 原因。兩來源皆公開命令 exit 0、`target=json`、written 0。完整 JSON 與問題 CSV 留在 `/tmp/udb-teacher20-1-gate4/`，僅摘要及 SHA 納入 Git。
- [正式 SELECT-only 既存核對](evidence/gate4-formal-existing-readonly.json)：`0007` 102 群／408 原因與 `IS_OLD=Y` 既存逐值相等；`1148` 三群／12 原因於正式同校碼缺列；`1195` 13 群／52 原因於正式同校碼缺列，與正式 `1085` 的 52 原因同邏輯值相等。[正式 schema／參照快照](evidence/gate4-formal-bootstrap-readonly-snapshot.json)為 14 欄、145 個來源校碼、56,792 筆既存 `ACTIVE=Y` 原因列。
- [隔離 SQL bootstrap 腳本](oracle/bootstrap_gate4_isolated.py)已備妥明確 allowlist、正式 schema/collation/唯一索引及既存快照匯入；**未執行**。

## 待決與後續

使用者需裁定上述八個來源字形列在正式 `varchar` 無法保留原碼位時的重匯語意；裁定前不改來源字、不更動契約、不執行隔離 SQL 寫入。裁定後須最小修正、重新取得相關 RED／GREEN 證據，再執行隔離庫首次匯入、同值重匯、`0007` 舊鍵、`1148`／`1195`、部分／異值拒絕、真 SQL 故障 rollback/retry 與 view 可見性，最後由主 agent 逐 Gate 複核。
