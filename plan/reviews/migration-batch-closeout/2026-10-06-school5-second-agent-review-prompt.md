# 校5獨立審查範圍

由實作者 school_normalization 提供 RED、固定格式實作、完整測試及隔離 SQL 證據，root 獨立檢查。直接從原始 Excel 推導 147 列各 23 指標，核對 JSON 及 SQL 全欄位與順序、既有資料保留、兩輪匯入和失敗回滾。不得以 normalized 或實作者 oracle 產生 expected。確認缺項拒絕、跨 Z/AA/AB 座標、原 query 無 active/nonold 篩選及 manifest 完整性。
