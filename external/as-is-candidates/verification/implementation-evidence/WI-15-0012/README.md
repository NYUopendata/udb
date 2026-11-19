# WI-15-0012：Notification v2 預覽傳輸接合

基線：`e92c3183ba745c6258f57994354ddd894544f582`。本輪只交付 `OpenDataVerificationReminder` 的預覽 client，沒有公開 HTTP 入口或寄送方法。Notification 位置由 `NotificationApi:BaseUri` 注入；預設 Disabled，且預設 credential source 不提供權杖。測試使用 `.invalid` 合成 HTTPS 端與虛構權杖，沒有連線正式 Notification、讀取正式資料庫或寄信。

## 可驗證成果

- 依 Notification v2 契約組成年度、學校、截止日、核章狀態、表冊及收件資料；只呼叫 `/api/v2/Mail/preview`，不轉送學校登入權杖。
- 完整 200 回應才表示預覽成功；4xx 為拒絕，失聯／其他回應為不可用；取消要求繼續上拋。無專用 credential 或非法表冊時，傳輸前拒絕。
- 合成 HTTP 案例核對正確路徑與 payload、無 credential 不發出請求、失聯不宣告成功、供應者拒絕與非法表冊。測試案例數僅用於範圍對帳，不作品質指標。

## 驗證及限制

| 驗證 | 結果 | 判準與限制 |
| --- | --- | --- |
| `dotnet build src/verification/Verification.slnx --no-restore --nologo -v:q` | PASS，0 warnings／errors | 新程式可建置。 |
| `dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-build --nologo --filter FullyQualifiedName~NotificationV2PreviewClientTests -v:q` | PASS | 上述五個合成 HTTP 情境。 |
| API project 全套，預設檔案監看 | 環境失敗 | testhost 同時建立 TestServer，超過此工作站 inotify instance 上限 128；TRX 中 116 個失敗為該 IOException。不能標為產品 FAIL 或 PASS。 |
| `DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-build --nologo -v:q` | PASS | 檔案輪詢下 API project 通過；仍是隔離測試，不等於正式服務驗收。 |
| 正式 Notification／Identity、測試帳號及隔離郵件 sink | NOT_RUN | 未有授權與環境證據；無 send 呼叫。 |
| 獨立複核 | NOT_RUN | WI-15 維持 PARTIAL。 |

外部契約來源：`../notification/src/Notification.API/Applications/Contract/Mail/V2/SendMailRequest.cs` SHA-256 `ea42758f7e66b8fb5cfce4e8ff240d041ad76786b02abfb0d36c38fb56001f3b`；`MailPreviewResponse.cs` SHA-256 `6af0f4dab01fb53a241a8e6eaab2371c1048e605187d1e52e47d69d66d9bc3c9`。

本輪程式與契約 SHA-256：`NotificationApiRoutes.cs` `0c9f06ddf813c8fb01d973c8bddb585a4896aae3d05f593455b9f9e087c4d713`；`NotificationV2PreviewClient.cs` `dc75be7de194540b923e7b3642d87c869f971cd1ffffdc02afb8eaf931423ee9`；`NotificationV2PreviewClientTests.cs` `3228d7d5c7c43d851f8635aee3cd60d5cb80c192c992de76723cf558499862a0`；`external-api-routing.md` `8ab03cb53213177e9bea64739f68d714d7cdd3f18f0e53be369cbc5e826432d0`。

尚缺 Q07 收件及催辦政策、專用測試帳號、隔離 sink、正式 k3s TLS／Identity 接合、持久派送及獨立複核；這些缺口不由合成預覽通過取代。
