# WI-18-0020 批次執行測試情境整理

本輪只修改 `src/verification/tests/IP.Verification.Api.Tests/BatchExecutionServiceTests.cs`。修改前完整原碼保留為 `BatchExecutionServiceTests.before.cs.txt`，SHA-256 `fdd6249c8f2e49b236346342ae1aec22cd2485c6446eaa7256cf2293297ed11b`，與起始 HEAD `fb64a276f21a235543e0e5c5b74eb3711e49323c` 的檔案相同；修改後 SHA-256 `d1f0a11eff3aa500eaebb88576bbecc4e917d216e8f20d7f397b3de62ff3ed43`。原始快照不可覆寫。

| 原方法與診斷 | 保留的業務情境與整理方式 |
| --- | --- |
| `Different_subject_cannot_run_original_request_and_legacy_remapping_keeps_original_author`，CTR002 | 保留同一作業先以不同 subject 遭拒，再以相同 subject／更新 legacy 對應成功的順序；動作後才統一斷言拒絕時無項目執行、成功與原請求作者不變。沒有加入「拒絕前不得讀 journal」這項原契約不支持的要求。 |
| `Cancellation_before_work_and_after_read_never_executes`，CTR002 | 保留讀取後取消，再用同一已取消權杖呼叫的順序；先擷取兩次例外與第一次授權呼叫數，最後斷言兩次皆取消、無項目執行且第二次未增加存取。另以獨立情境驗證一開始已取消即不讀 journal。 |
| `Dependency_outages_and_unexpected_execution_faults_do_not_become_rollback_or_retry`，CTR002 | 依可觀察的故障邊界分開：journal 失聯不執行項目、runner 失聯保留 OutcomeUnknown 與一次嘗試、非預期 runner 例外上拋且不重試。原始故障與期望結果均保留；未增加參數排列。 |

使用 research CSharpTestRule 0.1.0 的原版 Analyzer（SHA-256 `36f190e034fec1e8563db764979e54dcb47c08cca3677db870e77f802af150f4`）及 Contracts 暫時載入，順序 `Rebuild` 且停用 shared compilation。目標檔起始有 3 筆 CTR002，修改後 0 筆；整個 API 測試專案仍有其他 28 個不同位置的 CTR 診斷，分析器建置退出碼 1，**不能稱整體 analyzer gate 通過**。暫時的 `Directory.Build.targets` 已移除；[原始掃描輸出](ctr-scan-logs.tar.gz) SHA-256 `f1cf7473c07d7e220f1b3e1ccb387d78d5bf0d34d845281b3a2b7e35d62ac533`。

正常 Verification 方案建置 0 warning／error。定向批次執行情境及 API 專案回歸在 `DOTNET_USE_POLLING_FILE_WATCHER=1` 下通過；輪詢設定避開本機 inotify instance 上限，沒有改動產品設定。這些測試使用替身授權與 journal，不能取代實際 SQL、正式 IdentityServer、完整 E／AC、業務驗收或獨立複核。測試數量僅用來核對執行範圍，不作為品質指標。未連線現行資料庫，未 push。
