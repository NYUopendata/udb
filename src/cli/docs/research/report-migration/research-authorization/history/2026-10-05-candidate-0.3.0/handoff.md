# 研3交接

工作目錄：`/home/cys/core/projects/udb-research`；分支：`refactor/research`；本輪起始 HEAD：`13776dfb4`。

## 目前狀態

第一階段已有歷史來源／legacy／DDL盤點；Contract 0.3.0候選尚未鎖版。2026-10-05使用者決定研3先以115年新版為主（D01），但尚未定位該檔案，亦待核對交付年度與資料年度。舊17份來源僅保留歷史證據，不代替新版驗收。D02已核准無效件數整批拒絕，回報檔案／列／欄／原值，合法0保留；D03隔離schema與模擬參照仍待決。接續入口為 [review.md](review.md)。

## 下一步

1. 取得115年新版來源路徑，重新核對來源hash、欄位、年度及範圍；收斂D03後修訂候選、narrative與BDD，完成Contract／QA審查並鎖版。
2. 建立研3CLI骨架與測試專案；可建置且行為測試有效RED後，審查鎖定Expected Graph，再開始填充。
3. 完成Observed semantic graph與架構比對後，執行相關GREEN。
4. 依核准schema／參照建立新隔離庫，執行來源正規化、逐欄／筆數／七項合計、兩輪不重設、失敗rollback及重試；正式與模擬證據分開。
5. 更新research active checklist及共同worklog／handoff；只在本表達到gate後升格完成狀態。

## 保留事項

- 研2既有dirty及未決事項完整保留；本輪只新增 `research-authorization/` 文件，未覆蓋共同handoff。
- 原始Excel唯讀；正式DB未連線，既存container未操作，沒有commit／push。
- Legacy學校全表查詢沒有ACTIVE／IS_OLD／CURRENT條件，不可直接使用目前共用QueryService。
- 目標DDL未記identity／collation；不得直接把其他表的離線核准或memory中的RPT_SEQ配法搬到研3。
- 目前盤點的是17份獨立表冊，不包括其他combined workbook profile。
- 文件一致性檢查PASS不代表RED、GREEN或source-to-DB驗收。
