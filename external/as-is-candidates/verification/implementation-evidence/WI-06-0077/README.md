# WI-06-0077 舊表路徑與原型 25 張表的等價對照

## 前輪對帳

- WI-06-0076 的提交為 `9e06ff1e702dacc7f45d6c08a3267d3a790078bb`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `802d5ce3a`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 交付

`src/verification/contracts/legacy-equivalence-matrix.md` 是之後的驗收基準。內容依據：

- 原型 migration 001–018 全文；
- 隔離庫 `VerificationLegacyConsolidated` 的實際欄位；
- 37 個 API 端點的 DI 接線；
- 舊表路徑的測試清單。

文件裡引用的每個測試名稱，都已用腳本確認存在於測試專案中。

## 結論

- **端點**：37 個中，13 個等價、1 個部分、23 個未搬。
- **舊表路徑只新增 4 張表**：FORM_UNIVERSITY、STAGE_WINDOW、SIGNATURE_ATTEMPT、SIGNATURE_ATTEMPT_LOG。
- **原型 25 張表**中，有 11 張的職責完全未搬：適用性 3 張中的 2 張加上變更紀錄、名單 3 張、解鎖、來源變更 2 張、批次 2 張、提醒 2 張。
- **能力差異待裁定 4 項**：
  - D1 檔名；
  - D2 意見長度的計算方式；
  - D3 資料版本長度；
  - D4 表冊建立時的目錄版本沒有保存。
- **尚未有先封存再降級腳本的增強功能 7 項**。

## 驗證

- 本輪只有文件與證據，沒有程式變更。
- Verification.slnx 建置與 API 測試：PASS（unit-tests.log）。
- 我寫初稿時，把原型的檔名上限寫成「255 字」。查證程式後發現原型沒有長度上限，已在提交前改正。

## 未宣稱

- 不宣稱舊表路徑已與原型等價。
- 不宣稱 WI-06 或 WI-11 已驗收。
