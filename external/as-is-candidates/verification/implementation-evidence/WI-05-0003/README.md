# WI-05-0003 來源與驗證證據

本輪為來源程式／契約查證，未連線正式服務或資料庫；鄰近 repository 工作樹的非目標變更未納入。

| Repository / source | SHA-256 |
|---|---|
| `account-api/src/Account.API/Http/UserQueryEndpoints.cs` | `22ccc9d8ef3b25f2988fda67053b9bfba8ad99702711f6ff0ff35e13072636a5` |
| `account-api/src/Account.API/Http/GroupQueryEndpoints.cs` | `9ad2b2b0d74d8697e694f67f8fc8a045cbaf9a993decd1df14934a6c4c8e2817` |
| `account-api/src/Account.API/Http/ResourceDetailEndpoints.cs` | `e6bbd6eafeb08dda661825acd2b9687241c61d61eba0d98b64903a677e91c8a0` |
| `account-api/src/Account.Core/Queries/UserQueryModels.cs` | `5516880bd824afd3bc803f824b87016076d9add7872b63117ad6fdc09c83e78c` |
| `account-api/src/Account.Core/Queries/GroupQueryModels.cs` | `11dd9009788ed915e229e27878d6ca51d7c6dccd51f1f4fcac19df57454df71b` |
| `account-api/src/Account.API/Security/AccountSecurity.cs` | `571d3f66b0d7c388396c7e08cbcce04bc2a1b80755ccbdcaae72d029f12f000c` |
| `identity-server/src/IdentityServer/Applications/Services/UdbAuthenticateService.cs` | `b19e99672c199c0ce8c3f2bcf4ed79941c395c0833ce38c5b1db81d764774201` |
| `identity-server/src/IdentityServer/Controllers/AuthController.cs` | `4d7165f7bcf941fb1eef03f9485050d186c444520c35389045cde2e0e15ee717` |
| `identity-server/src/IdentityServer/Infrastructure/Repositories/UdbAuthorizationReader.cs` | `705a42a347b76786f3d4fda27f629371fc9d0176e0b6e0082300155a4ae7c802` |

Account API HEAD `3216cd6657d9cdf8cd5e818b59981197bd616d2f`；IdentityServer HEAD `0a360e774c47b9883c1b8ea95ab3416af8561806`。

## 驗證

- 前輪提交 `0184f47c142a3c8631b41e84ddba51458bc2f14d`：父提交、trailer 與檔案集合均符合 state；12 份規格雜湊相符。
- `dotnet build src/verification/Verification.slnx --no-restore --nologo -v:q`：PASS，最後一次順序執行 0 warning、0 error。
- `dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore --nologo --filter FullyQualifiedName~ResourceAuthorizationTests -v:q`：PASS；範圍為合成資源授權案例，非正式服務接合。
- 首次建置與測試並行時出現同一測試 DLL 複製重試警告；已順序重跑建置，警告消失。
- 正式 IdentityServer／Account API 呼叫、有效 grant 來源、資料庫授權負例、正式驗收及獨立複核：NOT_RUN。

結論：來源契約只能支援目前 fail-closed 的接合準備；尚不能把產品 API 的 `UnconfiguredAccessGrantSource` 換成正式允許來源。
