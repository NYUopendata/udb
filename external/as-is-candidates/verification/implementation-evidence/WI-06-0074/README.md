# WI-06-0074 舊表路徑補驗 WI-11-A01 與 A02

## 前輪對帳

- WI-06-0073 的提交為 `250128113d69274b48f65d3095ed3d5d5241c87a`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `9a2d523a7`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 交付（測試，HTTP + 真實 DI + 本機檔案儲存）

### WI-11-A01：第二個檔案持久化失敗

測試以包裝過的檔案儲存（`FailingSecondSave`）讓第二個檔案存檔時拋出 IOException，第一個檔案照常存下。

- **失敗時**：
  - 回 503 SIGNATURE_FILES_UNAVAILABLE。
  - SIGNATURE_LOG 沒有任何提交。
  - SIGNATURE 完全不變：serial 1、HAVE_FILE=N、沒有目前提交、需求版本 1。
  - 只有一筆 attempt；最新的儲存觀察記錄為 `Unavailable`，失敗檔案指向 manifest 中的第二個檔案。已存下的第一個檔案，可以由 attempt 的 manifest 追蹤清理。
- **改用正常儲存、以同一 requestId 重試**：
  - 回 200，只有一筆提交，SYS_B_FILE 兩列。
  - 仍然只有一筆 attempt，沒有重複預約。

### WI-11-A02：撤回與上傳的先後

- **先撤回**：撤回後學校變成未完成，再用撤回前取得的總表上傳，回 400，不寫入任何提交。
- **先上傳**：上傳後撤回會成功。學校需求版本由 1 變 2；已提交的那一組簽署版本為 1，所以失效。

不論哪一個先提交，都不會出現「舊核章」與「新檢核」同時有效。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| 舊表路徑 SQL/HTTP（guarded runner，97 例，新增 4 例） | PASS | consolidated-sql.log |
| 帶資料的三層降級與還原（22 筆 attempt） | PASS | downgrade-rehearsal.json |
| 本輪觸及的測試檔 CTR | 0 項 | sql-test-analyzers.log |

首次執行時有 1 例失敗：我把故障情境的 SIGNATURE serial 預期寫成 2。實際值是測試資料原本的 1，代表完全沒有被修改，這正是要驗證的結果。修正預期值後全部通過（consolidated-sql-first.log）。

本輪只新增測試與測試資料，沒有改動產品程式。

## 未宣稱

- 不宣稱 WI-11 已驗收：
  - 單檔刪除、歷史與附件讀取尚未搬移。
  - 實體清理的自動重試，在舊表路徑尚未驗證。
- 不宣稱 WI-06 已驗收。
