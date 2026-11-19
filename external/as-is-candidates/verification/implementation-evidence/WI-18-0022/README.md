# WI-18-0022：重新套用 research 新版分析器候選

使用者表示 research 已修正 CSharpRule 與 CSharpTestRule 的逾時原因，要求重新套用。本輪使用 research 工作樹目前的 Release 組件，逐檔複製並以 [`analyzer-binaries.json`](analyzer-binaries.json) 固定 SHA-256。來源工作樹有未提交變更，兩套新組件尚未發布為正式套件；這是**受測候選快照**，不能冒稱為發行版或把 research 原 600 秒消費端 issue 標為正式結案。此輪未修改 research 原始碼或現行資料庫。

`src/verification/Directory.Build.targets` 提供明確掃描入口，不含工作站絕對路徑：

```sh
dotnet build src/verification/src/IP.Verification.Api/IP.Verification.Api.csproj --no-restore -t:Rebuild -m:1 -p:UseSharedCompilation=false -p:VerificationAnalyzerKind=csr
dotnet build src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore -t:Rebuild -m:1 -p:UseSharedCompilation=false -p:VerificationAnalyzerKind=ctr
```

每個命令有 120 秒外部時限。第一次由 research 路徑載入：CSR 4.17 秒、CTR 10.9 秒；改從固定組件重跑：CSR 4.24 秒、CTR 11.2 秒。均無載入例外、沒有逾時。CSR 對 API 相依專案得到 32 個不同位置：CSR001 8、CSR003 24；CTR 對 API 測試專案得到 50 個不同位置：CTR002 42、CTR005 8。掃描退出碼均為 1，原因是規則診斷，**正式 analyzer gate 尚未通過**。數目只供定位與前後對帳，不能作為品質或完成率指標。

一般 `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1` 通過，0 warning／error。`DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test src/verification/Verification.slnx --no-restore --nologo` 通過、無失敗；數量僅記錄執行範圍。`dotnet test` 單一 API 專案搭配 `--no-build` 曾因當時測試 DLL 未建出而立即失敗，隨後改用方案正式入口並通過；原始失敗命令輸出未列入封存，不作測試失敗推論。

[`scan-logs.tar.gz`](scan-logs.tar.gz) 保留兩輪掃描、一般建置與正式 API 測試原始輸出。現階段以 opt-in 載入候選，讓一般建置維持既有可用狀態；待既有診斷修正及 research 發布／來源對帳後，才可升為預設必經 gate。沒有停用、豁免或降級分析規則。正式 IdentityServer、SQL、全部驗收與獨立複核尚未因本輪掃描而完成。未 push。
