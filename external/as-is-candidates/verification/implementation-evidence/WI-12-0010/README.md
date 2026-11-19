# WI-12-0010 截止前重傳與管理解鎖驗收判準修正

來源裁定：[核章檔截止前重傳與刪除](../../review/decisions-signature-replacement.md)，以及[管理解鎖](../../review/decisions-admin-unlock.md)。本輪修正 WI-12-A01/A02 與 API／接合契約中沿用的「上傳即鎖定」判準，並新增兩個具體隔離 SQL 情境。這些情境不代表完整 WI-12 或正式服務驗收。

## 測試原碼保存與編譯修正

- 初稿完整原碼：`PostSignatureReupload.before-import-fix.cs.txt`；SHA-256 `3483c2247726abef16cfaebd4e53cec40a9041dd03e43d555d846bbd17729784`。該初稿的第二個情境在第 41 行使用 `PreUploadCheckWriteStatus`，缺少 `IP.Verification.Application.Persistence` namespace，首次 SQL 專案編譯出現 CS0103，退出碼 1。
- 修正後檔案：`src/verification/tests/IP.Verification.Sql.Tests/PreUploadCheckCommandTests.PostSignatureReupload.cs`；SHA-256 `bc307c046346845a40d91f8e2513747787d0356223c9a5006a00dcef12a580e2`。只加入必要 using，案例與斷言未刪除。修正後 SQL 專案建置 0 warning／0 error。
- 第一次以 `FullyQualifiedName~PostSignatureReupload` 過濾時沒有執行任何測試；退出碼 0 **不算 PASS**。改以 `FullyQualifiedName~Signed_school_can_` 後，測試輸出明列兩個方法均通過。

## 可支持的結果

1. `Signed_school_can_replace_current_signature_before_deadline_without_unlock`：第一組核章成功後，學校在仍開放期程提交不同內容的完整新檔組。持久化出現第二筆提交、目前證據指向新提交、進度完成；解鎖紀錄為零。
2. `Signed_school_can_edit_after_reupload_and_current_signature_becomes_invalid`：重傳後有權學校修改檢核。寫入成功，進度轉進行中且核章待補；解鎖紀錄為零。
3. `dotnet build src/verification/Verification.slnx --no-restore --nologo -v:q` 及 `dotnet build src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj --no-restore --nologo -v:q`：通過。後者是新 SQL 測試所在專案。
4. 規格輸入檔 JSON 解析、WI-12 兩份 work item 文本對帳、規格雜湊與前輪提交核對：本輪 state 更新後檢查。現行資料庫、正式 IdentityServer／儲存、完整 WI-12 案例、獨立複核：NOT_RUN。

測試數量僅表示本輪執行範圍，不用作功能品質指標。SQL 執行只連接受控本機 VerificationMigration 容器；未輸出密碼。原碼保存旨在後續分析編譯與案例結構問題，不將首次失敗掩蓋為已通過。
