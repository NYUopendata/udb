# 核章摘要下載的單一情境修正

本輪只調整 `VerificationSummaryDownloadApiTests` 中兩個既有案例，案例數不變。完整修改前原碼已封存在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/VerificationSummaryDownloadApiTests.cs`，其 SHA-256 `467012cc333371b007f851dd084e0412afc8effbf5f8e44829b9ebdda801d3dc` 與本輪起始 HEAD 版本相同；封存檔未改動。

| 案例 | 問題與修正 | 保留的判準 |
| --- | --- | --- |
| `Download_returns_exact_attachment_bytes_without_cache_or_range_bypass` | 原本在斷言之間讀取 HTTP 內容，被 CTR002 視為第二次動作；先取得下載內容，再集中斷言。 | 位元組完全相同、附件名稱與型別、無快取及無 range/ETag 繞過、傳給文件提供者的摘要內容。 |
| `Http_cancellation_reaches_document_provider_and_next_request_can_succeed` | 原本先做一次無關的成功下載，並在取消斷言後再發出要求。刪除前置下載；觀察取消和後續回復後，集中斷言。 | 取消令文件提供者結束等待；下一次下載回應 200。若第一次要求未被取消，案例明確失敗。 |

以封存基線使用的原版 CSharpTestRule Analyzer 與 Contracts 暫時載入 API 測試專案進行 `dotnet build --no-restore -t:Rebuild -p:UseSharedCompilation=false`：CTR002 從 76 降至 74；CTR005 維持 11；CTR001 為 0。剩餘 85 筆既有診斷令分析器建置退出碼為 1，**正式 analyzer gate 未通過**。暫時的 `Directory.Build.targets` 已移除，未納入正式建置。完整原始輸出在 `probe-logs.tar.gz`。

`DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore` 通過 1806/1806；同專案以 `--filter FullyQualifiedName~VerificationSummaryDownloadApiTests` 執行，通過 20/20。兩者均為一般測試結果，不代表正式 API 驗收或 WI-18 完成。獨立複核、其他 CTR 診斷、正式 CSR/CTR 接入與 E／AC 驗收仍待完成。CSR 效能問題已由其他工作處理，本輪不追查或修補。
