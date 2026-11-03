# 教20-1 Unicode Gate 3 GREEN

狀態：**主 agent已放行追加RED，Unicode runtime已填充；GREEN候選待主審。** 原[RED紀錄](unicode-red-record-20261102.md)與原始snapshot保持不變。

`TeacherActualMoreThanBasicHoursTableGateway`新增交易內 sys.columns/sys.types 唯讀metadata查詢，精確要求 `nvarchar`／300bytes／`Chinese_Taiwan_Stroke_CI_AS`。Commit建立交易後先執行此guard，再核參照與既存；全部ignored也要查，錯schema丟出明確錯誤，未bulk、未commit，由Dispose回滾。無schema修改、無既存字形修復、無校碼或業務數值變更。

同一20個Unicode案例20/20 GREEN、build/discovery/tests皆exit0；測試expected及測試檔SHA與RED完全一致。既有persistence mock只補合法metadata setup，未改原斷言。完整教20測試70/70通過，架構測試37/37通過，均0skip/error/abort。證據：[Unicode逐案](evidence/unicode-green-20261102/summary.json)、[教20／架構](evidence/unicode-gate3-20261102/summary.json)，同目錄有完整命令、exit、log/TRX。

設計差異限[既定schema前置條件](unicode-design-change-20261102.md)；Expected／Observed原圖保留，現行圖可表為「WriteTransaction建立context→Unicode schema guard→原參照／既存／四原因分類→bulk→commit」。原件、mapping、CLI公開參數、JSON預覽及四原因語意不變。

本輪正式SELECT-only快照已重新取得，schema/index/period/schools/56792既存等10項hash／計數與10月13日摘要完全一致；完整資料放 `src/cli/.local/teacher20-unicode-20261102/formal-snapshot.json`，repo只留[摘要](evidence/formal-readonly-recapture-20261102.json)。兩個依賴view的定義與32欄metadata亦已取回，首次字串讀取DB-Lib20047保留[失敗摘要](evidence/formal-view-readonly-first-attempt-20261102.json)，改用varbinary取定義再以UTF16LE解碼成功，見[結果](evidence/formal-view-dependencies-20261102.json)。正式零寫入。尚未建立任何新教20隔離庫，Gate4 DDL/DML等待主審放行。
