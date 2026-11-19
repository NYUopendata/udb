# FORM 備註精確保存

前輪 SQL 使用資料庫文字比較判斷變更；abc 改成 ABC 加尾端空白會被當作相同，更新被忽略。NULL 備註不變也會多增 serial。V2 使用二進位內容與 NULL-safe EXCEPT 判斷，更新仍同時遞增既有 serial 並驗 rowversion。未新增欄位或資料表。

舊 SQL 與完整探針保留在前輪路徑及 Git，未覆寫。錯誤特徵為把定序相等當成原文相等，以及 NULL 比較不完整。隔離探針先以舊 SQL 重現修改被忽略，再以 V2 證明原文保存、版本增加及 NULL 無變更不增版本。原並行情境也以 V2 重跑；DDL 與資料全部 rollback。checks.json 保存結果。

正式 HTTP 仍透過 SqlReportConfigRepository、SqlReportConfigUpdateRepository、SqlReportConfigCreationRepository 存取 verification.ReportConfig；沒有既有 FORM 寫入入口可只換 UPDATE 完成接線。接下來必須一起遷移建立、更新、Close、讀取、稽核及冪等交易。此輪是候選 SQL 修復，HTTP 尚未驗收，現行資料庫未寫入，WI-06 保持 PARTIAL。
