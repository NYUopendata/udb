# WI-06-0080 D4：表冊建立時保存目錄版本

## 前輪對帳

- WI-06-0079 的提交為 `eb7f4bf6537e4fb3601bad12086f93fbe82e8137`。
- 它是唯一帶該輪 trailer 的提交。
- 其後只有一個非輪次提交 `e4d06e07e`：2026-12-04 的交接檔，不帶 trailer。
- 本輪 expected_parent 為 `e4d06e07e`。

## 背景與裁定

- 原型的 ReportConfig 會保存建立當下比對過的目錄版本，供內部稽核。
- 舊表路徑原本只比對、不保存。
- 使用者裁定 D4 選 (b)：在 FORM_LOG 保存（2026-11-24）。

## 交付

**Schema：`legacy-form-catalog-revision.sql`，以升版腳本套用，可重複執行**

- FORM_LOG 新增 `CATALOG_REVISION nvarchar(max) NULL`，型別比照原型，不假設格式。
- CHECK 約束：只有 `TRX_MODE='Add'` 的建立紀錄可以有值，而且不能是空字串。既有紀錄維持 NULL，不補值。
- 先封存再降級：
  - 有值的列逐列封存核對後才移除欄位，升版時在同一交易內還原。
  - 升版前提是 form-create-audit 已套用。目前 form-create-audit 本身還沒有降級腳本；日後補寫時，要加入「先降級 form-catalog-revision」的依賴防護。
- `legacy-consolidated.py` 的檢查加入本功能的漂移偵測。

**程式**

- `LegacyFormCreationWriter.CreateAsync` 新增必填參數 `catalogRevision`，寫入 FORM_LOG 的建立紀錄。
- `LegacyConsolidatedCreationRepository` 傳入實際比對過的 `catalog.Revision`。

**測試（修改前已保存原碼，見 original-tests/SHA256SUMS）**

- `Concurrent_identical_creates_commit_once_and_return_the_same_snapshot`：建立紀錄的目錄版本等於建立時讀到的目錄版本。
- `Committed_creation_has_matching_form_and_immutable_audit_snapshot`：寫入值與傳入值一致。
- 另外兩個呼叫端配合新參數。

**降級演練**

- 加入本功能，並比對整張 FORM_LOG：
  - 降級前後，舊欄位完全不變；
  - 降級後欄位確實移除；
  - 升版後所有列完全一致；
  - 封存表已清除。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| 舊表 SQL/HTTP（112 例） | PASS | consolidated-sql.log |
| 降級演練（封存並還原 9 筆目錄版本） | PASS | downgrade-rehearsal.json |
| 升版、重複套用、指紋 | PASS | migration-*.log |
| Verification.slnx 建置與 API 測試（1916 例） | PASS | unit-tests.log |
| 原型直接 SQL 測試 | PASS 642 | prototype-sql.log |
| Infrastructure CSR | PASS | infra-analyzers.log |
| 觸及的測試檔 CTR | 0 項 | sql-test-analyzers.log |
| emoji 掃描（含尚未加入版控的檔案） | hits 0 | emoji-scan.log |

## 過程紀錄

- 機器重開過，scratchpad 被清空。輪次工具 `state_round.py` 與 `commit_group.sh` 是從本工作階段的紀錄檔還原的。
- 還原後做了兩處調整：
  - 提交目標改為直接指向專案目錄；
  - 允許前一輪提交之後夾著不帶 trailer 的非輪次提交，並記錄在對帳依據裡。
- 依「每完成一組就提交」的要求，原定一輪完成的 D1、D3、D4 拆成三輪：本輪 D4，WI-06-0081 做 D3，WI-06-0082 做 D1。等價對照中的輪次編號已跟著更正。

## 未宣稱

- D3、D1 尚未實作。
- 不宣稱 WI-06 或 WI-11 已驗收。
