# WI-06-0070 學校核章總表讀取搬到舊表路徑

## 前輪對帳

- WI-06-0069 的提交為 `97448f05bd757c522ec6fc7314e954b837dcd188`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `7e91b014f`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 為何先做總表

核章上傳必須帶總表 ETag（`summary-v1.<sha256>`）並在提交時重新比對；總表下載資格也來自同一投影。所以總表讀取是核章上傳與提交的前提。

## 交付

**讀取：`LegacySummarySnapshotReader`（借用交易）與 `LegacyConsolidatedSummaryReadRepository`，已接上單一路徑的 DI**

- **鎖定順序**：期別 → FORM → SIGNATURE（日後提交時為 XLOCK）→ FORM_UNIVERSITY → RESULT_LOG。
- **成員**：適用的 FORM_UNIVERSITY 列。預期筆數取自 SIGNATURE 的分派證據。
  - 證據未知時，Checks 為 null，fail closed。
- **回覆**：取自 RESULT_LOG 中目前版本的 RESPONDED 列，包含備註、資料版本、操作者與時間。
- 投影、ETag 與資格判斷沿用 Application 的 `VerificationSummaryReadService`，規則與原型相同。

**原型對應程式的處置（依使用者裁定方案 1）**

- 刪除原型總表的 11 個 SQL 測試方法。原碼、SHA-256，以及與舊表測試的對照，保存於 `test-problem-sources/WI-06-0070/manifest.json`。
- 原型總表讀取元件與共用測試輔助程式，仍被原型的核章提交使用，保留至核章搬移輪再刪除。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| 舊表路徑 SQL/HTTP（guarded runner，74 例） | PASS | consolidated-sql.log |
| 帶資料的降級與還原演練（11 筆） | PASS | downgrade-rehearsal.json |
| Infrastructure CSR | PASS | infra-analyzers.log |
| 觸及的測試檔 CTR | 0 項 | sql-test-analyzers.log |
| Verification.slnx 建置與 API 測試 | PASS | unit-tests.log |
| 原型直接 SQL 測試（不經 API；675 例扣除刪除的 27 個總表案例） | PASS 648 | prototype-sql-runner.py、prototype-sql.log |

### 實際驗到的業務情境（HTTP，真實 DI）

- 表冊全部完成的學校：總表列出舊表的結果與當時備註，帶出需求版本與 ETag。
- 有未完成表冊：回 400 CHECKS_INCOMPLETE。
- 分派證據預期的表冊多於實際：回 503，fail closed。
- 修改回覆後：總表 ETag 改變，需求版本由 1 變 2，備註更新。

## 尚未移植的原型情境（舊表路徑待補）

這些情境的原碼都已保存，之後須在舊表上重建：

- 等候學校原子更新，並觀察提交或回滾。
- 等候後重新驗權；取消時釋放交易。
- 逾時後釋放單一連線池，重試時讀到新的快照。
- 學校已知不存在，與學校存在但分派未知的區分。
- 已知的空集合與已關閉的唯讀狀態。
- 非學校名稱在進入資料庫防護前就被拒絕；防護失敗不被隱藏；取消前已取消的 token。
- 學校版本鎖定持有到最後一筆歷史讀完。
- 撤回後總表失效，重新完成後產生新版本。

## 未宣稱

- 總表下載文件（document provider）尚未設定。
- 核章上傳與提交尚未搬移。
- 不宣稱 WI-06 已驗收。
