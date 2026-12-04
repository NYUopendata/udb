# Verification Qa Opendata Stat Audit Signature Context

## Context

- 此功能處理資訊公開數據核章簽名檔上傳。
- `QaOpendataStatAuditSignatureController` 繼承 `MasterBaseController`，除了主表 CRUD，還提供 `FileUpload()` 上傳流程。
- 上傳成功後會同步建立 `SYS_B_FILE` 檔案紀錄，並把簽章主檔 `HAVE_FILE` 改成 `Y`。

## 責任

- 顯示待處理的核章簽名主表。
- 維護簽章主檔資料。
- 接收並保存簽名檔，上限 5 檔、總容量 4MB。

## 邊界

- controller 只處理檔案落地與 metadata 建立，不處理電子簽章驗證。
- 主表清單只顯示 `ENTITY_STATUS = Processing` 的資料。
- 大學端操作前會先檢查檢核作業是否已完成。

## Outcome

### 成功

- 可維護核章主表並上傳簽名檔。
- 上傳成功後會建立檔案 metadata，並將主表 `HAVE_FILE` 設為 `Y`。

### 失敗

- 同名檔案、超過 5 檔、超過 4MB 會直接回失敗 JSON。
- 寫檔或更新資料失敗時回例外訊息 JSON。

### 例外

- `FILE_MAX_LENGTH - 現有檔案總和 < 0` 的檢查沒有把當前檔案大小加進去，實際總量限制判斷偏弱。
- `ENTITY_STATUS` 在 view model 是欄位不是屬性，資料綁定慣例和其他欄位不同。
- 目錄名稱會把 `Tech` 轉成 `技職`，`Reg/Rel` 轉成 `高教`，屬於硬編碼路徑規則。

## Constraints

- 單檔與總容量上限都以 `4194394` bytes 判定。
- 路徑固定落在 `~/Uploads/{period}/{universityType}/{universityId-universityName}/`。
- 主表清單與可選學校都只處理 `ENTITY_STATUS = Processing`。

*最後更新：2026-07-09*
