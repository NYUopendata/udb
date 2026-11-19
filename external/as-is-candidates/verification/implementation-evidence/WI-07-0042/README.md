# WI-07-0042 核章與適用集合異動並行驗證

本輪以產品隔離 SQL writer 和既有檔案儲存測試替身，固定兩種交易取得校級鎖的順序，驗證同一校的核章提交與管理者變更適用集合不會同時留下兩個有效結果。只驗證已核定的第一階段規則，不觸及正式資料庫。

- 核章先持鎖：管理者異動等待；核章提交後校級 ETag 變更，舊 ETag 異動回 `VersionConflict`，沒有新集合版本，核章維持有效。
- 集合異動先持鎖：核章提交等待；新增表冊先成為 `PENDING`，舊核章提交回 `ChecksIncomplete`，沒有新核章提交紀錄。
- `sql-concurrency-first.log` 與 `sql-concurrency-final.log` 在本機受 guard 的 SQL Server 容器通過；後者另含既有核章／撤回鎖序及已核章集合異動情境。測試數量只供執行範圍對帳，不作為品質指標。
- `ctr-build.log` 的新測試 CTR005 原碼已保存在 `test-problem-sources/development/WI-07-0042/`；抽出等待 helper 後，`ctr-build-after.log` 對新檔沒有診斷。測試專案既存 CTR 診斷仍讓分析器建置失敗。另案處理中的 CSR 長時間掃描依使用者指示略過。

原始 log 均封存在 `verification-logs.tar.gz`。本輪沒有修改產品碼；驗證的是 WI-07-0041 已接合的 SQL 交易和核章提交在並行時的結果。正式可信供數、IdentityServer 部署、業務驗收與獨立複核未完成，WI-07 維持 PARTIAL。下輪查證正式供數與容器配置入口，規劃不寫正式資料庫的 adapter 接合。
