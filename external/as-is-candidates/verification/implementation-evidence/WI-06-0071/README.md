# WI-06-0071 記錄期初切換裁定

## 前輪對帳

- WI-06-0070 的提交為 `a5a55a076a166e2fb2f4b96ed54d66b61544a7d0`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `97448f05b`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 使用者裁定（2026-11-24）

使用者澄清：舊系統的核章是歷年核章。對「新系統從新的一期開始使用（期初切換）：本期不會出現舊系統上傳的核章，這題不必決定。程式碼裡的 fail closed 只是用來防範資料異常」表示確認。

- **歷年核章**（舊系統 HAVE_FILE=Y、無版本）：
  - 屬過去期別，唯讀保留，不受本期修改檢核影響。
  - 原始資料與附件保留，不猜歸屬，不刪除。
  - 歷年查詢另做唯讀讀取路徑。
- **本期**：只接受新系統的整組提交，提交帶有簽署的需求版本。修改檢核時依需求版本失效。
- **本期出現只有 HAVE_FILE 的核章**：視為資料異常，fail closed。這不再是待決的業務規則。

## 變更

- 撤除 WI-06-0069 列出的待決事項「舊系統核章遷移規則」。
- `LegacyConsolidatedPreUploadCheckRepository` 的註解、`contracts/legacy-consolidated-runtime.md`，改寫為上述裁定。
- 對應測試更名為 `Old_system_signature_in_current_period_is_data_anomaly_and_fails_closed`，斷言不變。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| 舊表路徑 SQL/HTTP（guarded runner，74 例） | PASS | consolidated-sql.log |

本輪只改註解、文件與測試名稱，沒有改行為。
