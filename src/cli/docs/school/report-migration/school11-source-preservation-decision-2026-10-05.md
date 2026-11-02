# 校1-1 來源保留與儲存相容性

## 已定規則

來源內容由資料提供單位負責。CLI 不將可正常解碼的 Unicode 字元視為亂碼。原始 Excel 維持唯讀。

核准的儲存規則納入[契約0.6](../../contracts/school-fees-charges-standards.contract.yaml)：

- NBSP（U+00A0）在 ShapeTarget 明確轉為一般空白（U+0020），位於既有 reader Trim 與 Rules 去重之後、容量檢查之前。
- CLI、JSON 及送入 SQL 的字串保留相容字 U+F9E4（理）、U+F969（數）。資料庫沿用既有 CP950 轉換，分別存為理、數。
- 相容字儲存投影僅供容量計算與 SQL 結果驗證，不改寫 CLI 計畫值。
- 不啟用任意 bestfit、全域 Unicode 正規化或其他問號替換；其他不可編碼字元仍拒絕。
- 原始檔、normalized 檔、manifest、去重 grain、既有 Trim 及 SQL schema 維持原樣。

先前[相容字也由 CLI 改寫的候選](school11-target-encoding-amendment-proposal.md)已由上述決定取代。

## 已確認限制

2026-10-05 在原校務隔離容器重新執行唯讀查核：

| 欄位 | 實際型別 | Collation |
| --- | --- | --- |
| DEPARTMENT_NAME | varchar(100) NOT NULL | Chinese_Taiwan_Stroke_CI_AS |
| REMARK | varchar(450) NULL | Chinese_Taiwan_Stroke_CI_AS |

以 SQL SELECT 執行相同 CP950 型別轉換，得到 U+F9E4 → U+7406、U+F969 → U+6578、U+00A0 → U+003F。這是儲存編碼轉換，不是 Excel 解碼失敗。移除 CLI strict CP950 檢查也無法讓現有欄位無損儲存原碼位。

續跑前兩個原始來源 SHA-256 與既有 manifest 相符。隔離庫完整17欄保護列與序號快照，和首個失敗 attempt 的 before 一致：1列、SEQ_RPT=0。此唯讀預檢未寫入資料庫或更改 schema。後續匯入與驗收結果須另據實際 replay 證據判定；正式 schema 與正式資料庫未查詢。

## 驗收邊界

JSON 逐欄比對保留相容字、NBSP 已轉空白的原始計畫；SQL 逐欄比對同一來源經上述明定 CP950 儲存轉換後的值。不能以 SQL 的理／數回寫 JSON expected，也不能把 NBSP 存成問號視為通過。資料庫逐碼位保留相容字不在本次範圍。

## 證據

- 本次唯讀資料庫、來源雜湊及轉換結果：`src/cli/.local/school11/source-preservation-2026-10-05/summary.json`、`database-live.json`。
- 驗收器既有測試：94 passed；`baseline-test-ready.log`。這只代表驗收器基線，不代表 SQL 雙輪匯入通過。
- 環境前置失敗另保留：系統 Python 缺 pytest；Agent venv 缺 openpyxl。以 Agent venv 加現有使用者套件路徑完成測試，未變更套件安裝。
- 既有失敗 attempt：`src/cli/.local/school11/acceptance-run/00-json-hedb-0/`，未覆寫。
