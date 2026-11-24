# WI-06-0079 管理者原因欄位禁止 emoji，並修正上一輪測試檔殘留的 emoji 字元

## 前輪對帳

- WI-06-0078 的提交為 `41fc28cc4a74ba943ac785e17136f361ce6bd53c`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `e80a475ec`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 更正上一輪

WI-06-0078 說「掃描確認版控檔案中已沒有 emoji 字元（hits 0）」，這句話不正確：

- 上一輪提交的 `EmojiTextPolicyTests.cs` 含有 U+231A、U+2705、U+FE0F、U+20E3 等字元。
- 原因一：我用 shell heredoc 寫檔時，4 位數的 `\uXXXX` 被轉成了真正的字元；8 位數的 `\UXXXXXXXX` 則沒有被轉。
- 原因二：掃描腳本只用 `git ls-files` 掃已加入版控的檔案，當時這個新檔還沒加入，所以沒有被掃到。

修正方式：

- 掃描腳本改為同時掃描尚未加入版控、但沒有被忽略的檔案。
- 這兩個檔的所有非 ASCII 字元都轉回 C# 跳脫序列：
  - `EmojiTextPolicyTests.cs`，18 個字元；上一輪提交的版本已保存，見 original-tests/SHA256SUMS。
  - 本輪新增的 `UnlockGrantReasonTests.cs`，6 個字元。
- 轉換後兩個檔都只剩 ASCII，測試的意義不變。

## 使用者裁定

管理者填的表冊關閉原因、解鎖原因、適用性變更原因，也一併禁止 emoji（2026-11-24）。

## 交付

- 三個入口都加上 `EmojiTextPolicy` 檢查，含 emoji 時回 InvalidRequest（HTTP 400 REQUEST_INVALID），不寫入：
  - `ReportConfigurationService`：表冊關閉。
  - `UnlockGrantCreationService`：建立解鎖。在授權檢查之前就驗證。
  - `SchoolApplicabilityChangeService`：適用性變更。
- 新增測試，emoji 一律以跳脫序列表示：
  - 關閉原因：HTTP 回 400，且 repository 未被呼叫。
  - 適用性變更原因：未進入 repository。
  - 解鎖原因：2 例，都在授權檢查之前就被拒絕。
- 文件：
  - `admin-unlock-create.md`、`close-api.md`、`school-applicability-change-http.md` 加上這條規則。
  - 等價對照第 6 節補上這次裁定。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| Verification.slnx 建置與 API 測試（1916 例，新增 4 例） | PASS | unit-tests.log |
| 舊表 SQL/HTTP | PASS 112 | consolidated-sql.log |
| 原型直接 SQL 測試 | PASS 642 | prototype-sql.log |
| Application CSR | PASS | app-analyzers.log |
| 觸及的測試檔 CTR | 0 項 | api-test-analyzers.log |
| emoji 掃描（含尚未加入版控的檔案） | hits 0 | emoji-scan.log |

## 未宣稱

- D1、D3、D4 的欄位調整尚未實作，順延到 WI-06-0080。
- 不宣稱 WI-06 或 WI-11 已驗收。
