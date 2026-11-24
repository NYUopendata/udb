# WI-06-0078 禁止 emoji（業務規則與程式碼）並記錄等價對照裁定

## 前輪對帳

- WI-06-0077 的提交為 `e80a475ecef5000083c83df7a64b6f4faebfe273`。
- 它是唯一帶該輪 trailer 的提交，父提交為 `9e06ff1e7`，與 expected_parent 相符。
- 變更路徑與 allowed_paths 一致。

## 使用者裁定（2026-11-24）

- **禁止 emoji，兩者都要**：
  - 程式碼與測試資料不得出現 emoji 字元。
  - 學校的檢核意見與上傳的核章檔名含 emoji 時拒絕。
- **D1**：(b) 增設 nvarchar 檔名欄。
- **D2**：(a) 接受。
- **D3**：(a) 放寬為 nvarchar(max)。
- **D4**：(b) 在 FORM_LOG 保存。
- **資料版本**：整期初始化時先填固定的初始版本；產生方式留到 Q02 決定時與精準再檢核一起處理。

D1、D3、D4 的欄位調整在 WI-06-0079 實作，本輪只記錄裁定。

## 交付

**業務規則**

- `EmojiTextPolicy`（應用層）判定方式：
  - 拒絕 `Emoji_Presentation=Yes` 的字元、U+FE0F、U+20E3，以及標籤字元 U+E0020–E007F。
  - 允許 ★☆✓✔©™ 這類一般文字符號，只要後面沒有接 U+FE0F。
- 範圍表 `EmojiTextPolicy.Generated.cs` 由 `tools/generate_emoji_presentation.py` 從 unicode.org 的 `emoji-data.txt` 產生：
  - Emoji 16.0，SHA-256 `f1365a5173eee18e1f98b240cdc492e84a25f1ce7e0c9d1094eb29c41a22696a`，合併後 80 個範圍。
  - 下載時只送出對公開檔案的 GET，沒有送出任何專案資訊。
- 規則只放在新文字進入系統的入口：
  - `PreUploadCheckInput.Normalize`：單筆回覆；批次回覆的每一筆執行時也經過這裡。
  - `SignatureUploadService`：檔名，在預留 attempt 之前就檢查。
  - 讀取已儲存資料的路徑（例如 manifest 解碼）不套用，所以舊資料不會變成讀不出來。
- 被拒絕時回 400 REQUEST_INVALID，不新增錯誤代碼，API 契約形狀不變。

**程式碼與測試資料**

- 原本有 12 個測試檔、22 行用 emoji 當測試資料，用途是驗證補充平面字元與「以字計數」。
- 全部換成 U+20BB7「𠮷」：同樣是補充平面字元、佔 2 個 UTF-16 單位，但不是 emoji，測試意圖不變。
- 替換前已保存原碼與 SHA-256（original-tests/SHA256SUMS）。
- 新增的測試一律用跳脫序列表示 emoji。
- 掃描腳本（scan_emoji.py，用同一份範圍表）確認 src/verification 與 local-db 的版控檔案中，已沒有 emoji 字元（emoji-scan.log：hits 0）。
- 證據目錄裡保存的原碼仍含 emoji，因為那是封存資料，不是程式。

**文件**

- `legacy-equivalence-matrix.md` 的更新：
  - 記錄四項裁定、資料版本的決定與 emoji 規則。
  - 更正「等價」的定義，新增第 4 條：依賴的資料必須能由系統本身產生。
  - 註明檢核、回覆、總表、核章各列目前只用 fixture 寫入的資料證明，整期初始化搬完後才算真正等價。
- `pre-upload-check-commands.md`、`signature-upload-http.md`：寫入 emoji 規則。

## 驗證

| 範圍 | 結果 | 證據 |
|---|---|---|
| Verification.slnx 建置與 API 測試（1912 例，新增 24 例） | PASS | unit-tests.log |
| 舊表 SQL/HTTP（112 例，新增 1 例：emoji 檔名在預留 attempt 前即被拒絕） | PASS | consolidated-sql.log |
| 原型直接 SQL 測試 | PASS 642 | prototype-sql.log |
| Application CSR | PASS | app-analyzers.log |
| 新增測試的 CTR | 0 項 | api-test-analyzers.log、sql-test-analyzers.log |
| 程式碼與測試資料的 emoji 掃描 | hits 0 | emoji-scan.log |

- API 測試專案有 25 項既有的 CTR 診斷，都不在新增的測試裡。
- 只替換字元的 `VerificationSummaryApiTests` 有 1 項既有的結構問題，本輪沒有變更它的結構。

## 過程紀錄

- 第一次保存原碼與替換時，zsh 不會對變數分詞，檔案清單被當成單一路徑，結果沒有複製、也沒有替換任何檔案。改成逐行讀取後重做，並以掃描結果確認。

## 未宣稱

- 其他自由文字欄位尚未納入 emoji 規則，包括表冊關閉原因、解鎖原因、適用性變更原因，需要另行裁定。
- D1、D3、D4 尚未實作。
- 不宣稱 WI-06 或 WI-11 已驗收。
