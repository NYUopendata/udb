# Accounting 離線 schema 驗證契約

版本：1.0.0。範圍：10 個現行 command、13 個已實作來源 profile；不含尚需追蹤名單。

## 授權與證據邊界

使用者指定本次為離線作業。不得連線正式資料庫；先前網路／VPN blocker 不再阻擋離線驗證。
既有 `Docs/ERD/HEIP_114_PRODUCTION/tables` 提供欄位型別、順序、長度、nullability 與 PK。
其 extractor 過去漏掉 identity，因此「DDL 未寫 IDENTITY」不能當成 nonidentity 的證據。
本次不覆寫這些歷史文件，也不把重建 schema 標成正式 catalog capture。

- `ACCOUNTING_WEB_ADDRESS.RPT_SEQ`：`IP_Web.DataAccess.Heip/HEIP.edmx` storage model 明示 Identity。
- CashFlows、TuitionsFeesIncome、BalanceSheet：legacy INSERT 不寫 RPT_SEQ，支持 DB 產生，但不足以單獨證實 identity。
- RelatedRatio、PrivateAllIncomes、PrivateCurrentExpenditure、PrivateCapitalExpenditure、FinancialSituation、BalanceOfPayments：legacy DataTable AutoIncrement 支持本地 placeholder，**不能單獨證明 DB identity**。
- 除網址外的主表 IDENTITY 為依使用者指示與上述證據建立的明示驗證假設。
- 全部 seed/increment 為離線測試設定，不宣稱正式值；主表採 (101,3)，刻意與 SYS_SEQ 及來源 ordinal 不同。
- Financial LOG 未有獨立 identity 證据，建立 nonidentity 與 identity(1001,7) 兩種模式，各自重跑；LOG 的業務快照應相同，identity 模式不要求 RPT_SEQ 等於主表。
- 既有 reference snapshot 僅為當時擷取資料；不宣稱目前正式資料最新。

## 驗收

1. 新 container、新 DB、新產物路徑；保留舊失敗 baseline。建庫使用 core/operations/import-acceptance-db。
2. 13 來源重新 normalization，校驗原始與輸出 hash／checksum，不改原始 Excel。
3. DB catalog 比對重建 schema 的所有欄位與 PK，並核實 identity seed/increment；此為本機 schema 驗證。
4. JSON 驗證仍依來源 ordinal，並確認 DB 完全未變動；SQL RPT_SEQ 與 business key SYS_SEQ 分開比對。
5. 每個 profile 連續匯入兩次，不在兩次之間 reset。Append 舊列全欄保持；financial 第二次更新與 LOG 全欄／日期對照。
6. 比對 row count、ordered values、numeric sums。使用來源獨立 oracle；不得由 DB actual 值回填 expected。
7. 額外驗證公私網址同表連續匯入；SYS_SEQ 與 identity 分別預測。
8. 失敗保留 facts；單表失敗不得阻止其餘 profile。離線通過不能自動恢復正式 schema equivalence 或整體 SOP signoff。

QA review 補充：兩種 LOG 模式各執行 13 profiles 與公私網址共享表情境。
Profile 間僅對本次新建的精確目標表 TRUNCATE，使 identity 回到測試 seed；兩輪之間及公私連續匯入之間不 reset。
失敗回滾只要求已提交 rows／LOG／SYS_SEQ 一致；identity allocator 可消耗號碼，不要求回復。
每個情境自已知 fresh identity 狀態獨立計算 expected，失敗後不再假裝下一輪沒有 gap。
LOG identity 模式須獨立驗證 1001+7*n 及唯一性，nonidentity 模式須保留主表原 RPT_SEQ。

## 本批邊界

本批先驗證現有 CLI，僅新增 task-scoped prepare/replay 與結果文件，不變更 .NET runtime。
四個 expanded writer 的手動 RPT_SEQ 推導、長期 fixture 與 standalone oracle 仍另列修正；不可因本批通過掩蓋技術債。
架構 gate：runtime 未改，既有 Roslyn 證據沿用；新增腳本不得放入長期測試專案。
