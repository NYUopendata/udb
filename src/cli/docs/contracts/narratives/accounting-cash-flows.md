# Contract Narrative: ACCOUNTING_CASH_FLOWS_STATEMENT

此 prototype 將 legacy form 視為業務規則來源，而不是要保留的程式結構。migration 保留有用語意，並把 UI、直接 SQL、空 exception handling、正式 DB side effect 移出第一版驗收迴圈。

已收斂的問題是：給定 normalized 財2-1 驗收 workbook，產生 deterministic dry-run write plan，讓結果可與預期 `ACCOUNTING_CASH_FLOWS_STATEMENT` rows 比對，而不需要正式資料庫存取。

source workbook 保持在 repo 外。Python preprocessor 是驗收邊界的一部分，因為它證明 normalized workbook 保留 source data rows，同時簡化 CLI 的標題判斷。
