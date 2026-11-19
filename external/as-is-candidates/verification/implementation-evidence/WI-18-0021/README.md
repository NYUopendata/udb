# WI-18-0021 身分測試情境與分析器整理

本輪只修改 `src/verification/tests/IP.Verification.Api.Tests/IdentityTests.cs`。修改前完整原碼保留在 `IdentityTests.before.cs.txt`，SHA-256 `5edd42c64f36a35ca72242f96c20776d2961ff87cf20b67366dec4a238ab4401`，與起始 HEAD `0e51d8083caeffcc0fc5f9d7a6f2c9d8f2fdf464` 相同；修改後 SHA-256 `30705ea40a188f8cbf3fd41a13db8b46ff6abbf7b9b3d613a88272c678641992`。原碼快照不可覆寫。

| 原方法與診斷 | 保留的身分安全判準 |
| --- | --- |
| `Valid_signed_token_requires_active_session_and_preserves_subject_and_legacy_key`，CTR002 | 先完成 HTTP 與 JSON 讀取，再連續斷言有效 session、subject、legacy user key、轉送到指定 Identity session 路由以及 token 未落入日誌。 |
| `Revocation_is_observed_on_next_request_without_session_cache`，CTR002 | 同一 client 先成功，再把替身 session 設為撤銷並發第二次請求；最後核對 200→401 及兩次 session 查詢。順序未變。 |
| `Session_transport_disables_redirects_and_shared_cookies`，CTR005 | 將 handler 鏈的遞迴解包移出測試本體；仍檢查正式註冊的 primary `HttpClientHandler` 禁用 redirect 和 cookie。遇非預期 handler 型別直接失敗，不略過檢查。 |

使用 research CSharpTestRule 0.1.0 原版 Analyzer，SHA-256 `36f190e034fec1e8563db764979e54dcb47c08cca3677db870e77f802af150f4`。載入 Analyzer 與 Contracts，以順序 `Rebuild` 並停用 shared compilation。前輪原始掃描中目標檔有 CTR002 兩筆、CTR005 一筆；本輪掃描為 0。API 測試專案仍有其他 25 個不同位置的 CTR 診斷，分析器建置退出碼 1，**整體 gate 尚未通過**。暫時的 `Directory.Build.targets` 已移除；[本輪原始掃描](ctr-scan-log.tar.gz) SHA-256 `24e3fe6fa5829287936ed33ae7e69496176d02f183671cc408ef14af6d9bc64a`。

一般 Verification 方案建置 0 warning／error；Identity 定向情境及 API 專案回歸在 `DOTNET_USE_POLLING_FILE_WATCHER=1` 下通過。本輪只用合成 RSA／JWT 與替身 session HTTP handler，沒有正式 IdentityServer、實際公鑰輪替或資源授權對照驗收；E／AC 全面驗收和獨立複核仍未完成。測試數量僅作執行範圍對帳，不作品質指標。未存取現行資料庫、未 push。
