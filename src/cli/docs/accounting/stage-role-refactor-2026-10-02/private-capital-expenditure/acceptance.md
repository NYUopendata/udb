# 財2-8 PrivateCapitalExpenditure 驗收

範圍為新 .NET Accounting CLI 的 SH01 財2-8。基線 `bd19bf1312495aae3655747703a0172728c7e585`；import／persistence 2.0。資料、架構與獨立 closeout review 均 PASS。程式與驗收 commit 參照見同目錄 handoff。

## 來源與環境

本次由115原始 workbook 重新 normalization，102列、十二欄；原始 SHA-256 `4afde92c00242274c0fecb009f433f42ee45aed645855a77e5fa0bc14d831e63` 前後不變。normalized data checksum `5d28e9ffb9d25e7d199f0c18a6a19b717979794fda33ad736a9dd4cff335b4a1`。

驗收固定 `udb-acceptance-accounting-capital`、`127.0.0.1:14340`、`IPWEB_ACCOUNTING_SH01_PRIVATE_CAPITAL_EXPENDITURE`。共用 operation bootstrap 八張表；reference 為既有 formal snapshot，target schema 來自 documented HEIP ERD。沒有重新擷取正式資料或 schema，也沒有寫正式 DB。原始／normalized workbook、SQL、reference rows、local connection、before DLL 皆留 `.local`。

Evidence Tier A：獨立 Python oracle 直接讀取 CLI 消費的 normalized XLSX 並對本機 SQL rows，非僅比對 JSON artifact。

## 結果

- Before：JSON不寫庫；102→714首輪十三欄與兩 sums通過，第二輪失敗，rows／SEQ維持714。
- After：同來源連續兩輪，中間不reset，102→714→1428，SEQ1428。第二輪以兩份來源及正確offset核累積全表，十三欄、RPT_SEQ／NT sums與keys／SEQ一致。
- JSON只排除不同artifactPath後完整相同；年度、TOTAL原值、LIBEARY token、provider flags與固定欄位保留。
- 十四欄SQL name/order/type/length/nullability、NT decimal(15,5)、RPT_SEQ非identity主鍵均符合documented ERD；DataModel／DataTable的CLR順序／NOT NULL與九字串長度另由測試驗證。TRX_DATE每列為可轉換的19字元日期。
- 最終1428列後另執行真實SQL late materialization及late PK collision，各自比較完整ordered rows與SEQ前後相等，兩項通過。
- Full solution：1705 passed、0 failed、1 skipped（既有CurrentUniversityLookupSqlTests未設定正式參照連線）。本張兩項SQL rollback均執行通過。Python242 passed；CLI build通過；fresh Roslyn零errors、七bindings不變。

## 學校參照

102個source codes皆存在既有SYS_B_UNIVERSITY快照。1148、1195、1R04的ACTIVE=Y、IS_OLD=N，但無符合CURRENT的參照；現行lookup因此回空key。每碼首輪七筆、累積十四筆空key均符合原行為，before／after JSON亦相同。未改predicate、未補假seed。這三碼不是reference缺漏，也不宣稱已取得current university key。

新增coverage驗證曾錯把「current key非空」當作「reference存在」而阻擋；獨立review後更正驗收判準並重新完成兩輪，runtime未因此修改。判準、每碼原因與筆數見acceptance-facts.json。

## 語意變更與限制

公共trace改為Rules N→N、Shape N→7N；SQL RPT_SEQ採同交易allocated key減一，是使用者核准的PK修正，刻意偏離legacy每批0起算。JSON維持batch-local index。金額parser未新增捨入，也無百分比／ToEven變更。

Shared allocator既有Int32容量另批處理，本張fake-key邊界測試只證明adapter投影。真實corpus不能代替小數边界測試；正負第五位、零、TOTAL非detail sum及oracle末位差異另有可觀察fixture。架構PASS不代替runtime parity，兩種證據分別保留。

## 重現與參照

- `plan/reviews/migration-batch-closeout/2026-10-02-private-capital-expenditure-sop-review.md`
- `plan/reviews/migration-batch-closeout/2026-10-02-private-capital-expenditure-bootstrap.py`
- `plan/reviews/migration-batch-closeout/2026-10-02-private-capital-expenditure-replay.py --phase after --reset`
- `architecture.md`、`architecture-facts.json`、`dependency-inventory.md`、`acceptance-facts.json`

Replay的reset只作用於固定本張DB，且只允許在整個兩輪流程前執行。不得以after DLL重建before證據。
