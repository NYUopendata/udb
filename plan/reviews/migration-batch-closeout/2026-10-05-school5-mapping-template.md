# 校5功能對照

| Legacy | CLI | 狀態 |
| --- | --- | --- |
| FrmStatUniversityLibeary首sheet/header/physical cells | ReadSource、Validate | 114完整23項來源通過；其他來源未驗 |
| 23項header→MIDEA、Int32、PadLeft4 | Rules、slice query | 保留順序、負數、無current/dedup；key query不加active/nonold |
| Execute逐school/item展開 | ShapeTarget、PrepareWrite | 每列year、每item audit、13欄/defaults |
| GetsysKey及BulkInsert | SQL Commit | SEQ與bulk改同transaction；identity僅離線overlay |
| swallowed exceptions | structured failure | 明示核准差異；缺格/空批次/異質項目先拒絕 |
| 沒有CLI JSON preview | JSON Commit | source/copy保護、零DB寫入、無SEQ |

限定114來源，正式schema/identity/reference與發布未完成；原件唯讀。UI選檔與WinForms顯示非CLI遷移範圍。沒有分頁、快取、跨表衍生功能。新版SOP之校17補驗仍留待後续。
