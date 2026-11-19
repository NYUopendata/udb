# WI-18-0024：核章儲存計畫與隔離 SQL 升級情境

起始提交 `7eb4014a9b65858a5492f133e238f9358d4607bc` 的完整原碼分別保存為 `SignatureGroupStorageService.before.cs.txt`（SHA-256 `a16fef018b6b8cc34ce859032c10f41ec5ecd51f8c6e2be058a7ee4c7af209a0`）、`SignatureUploadJournal.before.cs.txt`（`7af1d4e99dab552caa1128fa3be9d167875783445a329cda259e0274c22b642d`）、`SignatureUploadJournalTests.before.cs.txt`（`21aa2503de444cac2a7577f2ae75cf253b54b0dfeebdc5f924c55ae0b7b3b4e7`）。三份均與該 HEAD 的完整檔案相同，供後續分析問題案例，不覆寫。

儲存協調服務改用逐檔比對已保留紀錄：仍核對版本、學校、操作者、UTC 時間、檔數、非空且唯一的檔案 ID、按原順序相等的 metadata，拒絕不可信的 journal 結果。上傳計畫正規化改用明確逐檔副本；文字驗證改為檢查 UTF-16 配對，保留有效補充字元、拒絕不成對 surrogate。新測試只驗這兩個文字邊界，沒有增加無關輸入排列。

第一次擴大執行核章 SQL 測試時，`SignatureUploadJournalTests.V9_upgrade_failure...` 漏刪 v18 新增的 `SchoolApplicabilityChange`，測試退回 v9 後留下該表，`SchemaMigrator` 正確拒絕 schema drift，後續測試連鎖失敗。先查證隔離容器 migration 版號為 9、該表 0 列，再取得 migration 排他鎖並只刪除該空表；測試重新套用至 v18 後，清理由首次失敗留下且精確對帳的兩筆 `upload-47defd7fdb314147b0bb0d26be428476` fixture 學校列。最終核對見 `container-final.txt`：版本 18、學校列 0、適用異動列 0、故障 trigger 0。這些操作只在 `VerificationMigration` 隔離容器執行，沒有寫入現行資料庫。

測試已修正 v9 重建清單，並把該情境的故障、回復及資料庫觀察先取得，再集中斷言，保留原有原子性、舊 ledger 不變與重試成功判準。修改前該方法有 CTR002；修改後沒有。完整 SQL 測試檔尚有其他原有 CTR002／CTR005；測試專案整體 analyzer gate 仍未通過。`Directory.Build.targets` 的候選 CTR 入口現在涵蓋 API 與 SQL 兩個測試專案；本輪 SQL 掃描約 17 秒完成，沒有載入錯誤或逾時，原始診斷供後續逐案整理，診斷數目不作品質指標。

新版 CSR 對兩個修改的產品檔無診斷，新 API 測試檔也無 CTR 診斷；其餘既有位置仍使 opt-in 掃描退出碼為 1。一般 API 方案回歸通過；修正後的隔離 SQL 核章上傳與 journal 情境通過。`verification-logs.tar.gz`（SHA-256 `9f1bf3f013943884d0c00e77444bd64717acb49d6f3f9ed390216b34e203e5cf`）保存首次 SQL 失敗、修復後重跑與分析器原始輸出。沒有正式 IdentityServer、正式資料或完整 E／AC 驗收；獨立複核未執行，未 push。

本地 `SchemaMigrator` 目前有 18 版 migration、25 張 `verification` 表；v10～v18 新增 9 張，其中 v18 只新增 `SchoolApplicabilityChange`。`src/verification/contracts/persistence.md` 的早期 v6 表數描述尚待另輪對帳更新，不能用它代表目前 schema。
