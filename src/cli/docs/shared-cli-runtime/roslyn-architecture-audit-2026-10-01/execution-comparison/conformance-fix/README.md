# 七階段職責與查詢邊界修正

Version: 1.0.0；2026-10-01；目前工作目錄未提交 source snapshot。

[互動架構比較](comparison.html) 可切換學生 32／主線會計 11 個 importer，點選七角色查看 typed input/output 與來源。主線會計沿用第一次審查 snapshot，學生為本次實作後 source，checksum 見 [conformance-checks.json](conformance-checks.json)。

[逐項架構審查與標記圖](../../../../student/report-migration/stat-foreign-student-statistics/architecture-review.md) 記錄 AR01～03 的修正與歷史差異。互動圖的綠色代表編排符合；角色職責及查詢邊界另由 conformance guards 與回歸證據檢查，不能只用綠色圖宣告全面架構符合。

- Roslyn：0 semantic errors，43／43 executor definition 及七角色轉換相符。
- 架構 guard：移除跨 role helper、Apply 不建立目標列、Shape 擁有展開且不解析 counts、resolver 使用 QueryService 且不直接 SQL；搬移前後 SQL predicate 一致。
- CLI：561／561，build 通過；使用乾淨 source copy 排除私人 local settings，原設定未改。
- 三表 fixture：Apply 3→3、Shape 3→33、單次 Commit。空資料 importer／Seed 均拒絕，未 Commit。
- 已續行 SOP，以真實 workbook 完整重播隔離 MSSQL：488766 筆三方逐列、113 buckets 數值 parity 通過；詳見 slice acceptance-evidence。

[驗證摘要](verification.json)、[空資料 probe](empty-source-probe.json)、[完整接線比較](comparison.json)。可用 reproduce/collect.py、execution-roslyn、execution-compare/compare.py 與 verify-conformance.py 重新收集；主線 snapshot 不因學生修正改寫。
