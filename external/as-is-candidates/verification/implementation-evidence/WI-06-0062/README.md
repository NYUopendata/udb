# WI-06-0062 學校適用表冊異動的 SQL 存取責任整理

## 前輪對帳

- WI-06-0061 的提交為 `20832fd371a73b6f4acb8f77b635349ba5168735`。
- 分支歷史中唯一帶 `Verification-Round: WI-06-0061` 的提交，其父提交為 `6b00dffc9`，與 state 的 expected_parent 相符。
- 五個提交系列 `ca2d66ed2..20832fd37` 變更的路徑，與 allowed_paths 完全一致。
- 已回填 resolved_commit，並標記為 VERIFIED。

## 本輪變更

`SqlSchoolApplicabilityChangeRepository` 原有 13 項 CSR003，本輪全部移除。業務行為不變。

- 刪除共用的 `Command`、`Identity`、`Put` 輔助方法。學校、期程、操作者與各欄位的參數，改由擁有該 SQL 的命令自行綁定。
- 讀寫方法改為 repository 的 instance 方法，沿用呼叫端交易。涉及的方法包括學校根列鎖定、現行與歷史成員、新增與重新加入檢核、適用集合 manifest、待核章證據、稽核與來源紀錄、回執重送。
- SQL 不可用（逾時、死結、鎖等待、嚴重錯誤）的判斷移到 catch filter。與 WI-06-0061 已採用的寫法相同。
- `Validate` 不再用閉包檢查表冊設定的期別，改為逐項檢查。拒絕條件與訊息都不變。
- 稽核 Reason 原本是匿名物件，改為具名 record `AuditReason`。屬性名稱、大小寫與順序都保持原樣，因為待核章證據的驗證會從稽核 JSON 讀回 `Reason`。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| Infrastructure CSR 分析（opt-in） | 此檔 0 項。全專案從 41 項降到 28 項，仍為 FAIL | infra-analyzers-after-applicability.log、remaining-infrastructure-after-applicability.json |
| Verification.Sql.slnx 建置 | PASS | applicability-build.log |
| 隔離 SQL 容器（guard 核對目標）：檢核命令、初次指派與適用表冊異動（含 HTTP）、核章上傳 journal、適用集合升版 | PASS | applicability-sql-runner.py、applicability-sql.log |
| Verification.slnx 建置與測試 | PASS | applicability-unit-tests.log |

SQL 回歸實際驗證的業務情境：

- 已核章的學校改適用表冊後，原核章失效，可重新檢核。
- 新增一個表冊只改目標學校的適用集合，其他檢核保留。
- 重新加入的表冊回到未開始，原回覆歷史保留。
- 適用集合相同時，不產生新版本，也不寫稽核。
- 來源紀錄寫入失敗時，新的適用集合與稽核一起回滾。
- 上傳與異動競爭學校鎖：先上傳時，舊版異動被拒；先異動時，舊核章提交被拒。
- 產品 HTTP 入口：
  - 同一請求重送回放相同結果。
  - 缺精確管理授權時，在讀來源與寫入前就拒絕。
  - 學校 ETag 過期時拒絕，適用集合不變。

## 已知缺口

`ChangeAsync` 下列拒絕分支，在 SQL 或 HTTP 測試中都沒有直接案例：

- 期程未開始、已截止，包括提交前重查時已截止。
- 來源資料逾期。
- 表冊設定已變動。
- 同一 requestId 改送不同內容。
- 寫入期間權限變為不可用或被撤銷。

本輪只搬移參數綁定，沒有改這些分支的判斷式，但也沒有測試能證明它們的行為。

## 未宣稱

- 不宣稱完整 Infrastructure CSR 通過，仍餘 28 項。
- 不宣稱 SQL 測試的 CTR 通過。
- 不宣稱 WI-06 已驗收。
- 本輪未接正式資料，也未接 IdentityServer。
