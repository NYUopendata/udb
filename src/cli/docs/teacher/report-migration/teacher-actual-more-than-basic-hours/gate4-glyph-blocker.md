# 教20-1 Gate 4 字形衝突：待裁定

> 最新狀態（2026-11-02）：使用者已裁定保持原字，Unicode隔離raw驗收已通過，正式schema仍待另案。見[最新驗收](gate4-unicode-acceptance-20261102.md)。以下保留2026-10-13歷史阻塞原文。

狀態：**Gate 4 停在隔離 SQL 寫入前；使用者處置裁定待回覆。** [可重播只讀探針](oracle/verify_gate4_glyph_collision.py)與[機器證據](evidence/gate4-glyph-collision.json)均不含憑證或逐校資料，沒有正式或隔離 SQL 寫入。

核定來源技職原始第 4362、4363 列的系名含 `料`（U+F9BE），兩個職級共八個原因候選列；正式既存對應八列的系名為 `料`（U+6599）。正式目標 `department_name` 為 `varchar(150) COLLATE Chinese_Taiwan_Stroke_CI_AS`。在隔離 SQL 容器以 `NCHAR(63934)` 與 `NCHAR(26009)`，各自轉成此 collation 的 `varchar` 後，二者位元組皆為 `0xAEC6`。來源字形不能在該正式欄位以原字儲存；若照目前 C# 字串自然鍵視為不同而新增八列，SQL 會將其轉碼為既存相同鍵並與唯一索引衝突。

已暫停依賴此八列處置的隔離 SQL 寫入；正式資料庫從未授權寫入。後續需明確裁定八列應視為既存同值保留、作轉換後比對、改契約或採其他政策；在裁定前不得自行替字、忽略或將 Gate 4 標記通過。獨立原件→平面→公開 CLI JSON 只讀核對可繼續，其結果另記。
