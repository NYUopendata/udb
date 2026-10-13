# 教21-1 Gate 3 實作驗證紀錄

狀態：**Gate 3 候選，待主 agent 審查**。只完成實作及公開 CLI 的 JSON 預覽；正式庫未寫入，隔離 SQL 真交易與獨立原件 oracle 尚未執行。

## 實作

- 共用 Python 修正來源 18 欄投影至輸出 15 欄時的寬度判定；技職／教育部 mapping 各產平面、manifest、report。report `sourceDataRows` 留完整原列，SHA 由 manifest 綁定。
- CLI 核定來源/mapping SHA、表頭、資料數、完整原列 checksum、列號、投影、技職小計；原件不作為 CLI 執行依賴。正式唯一鍵語意下拒絕來源重鍵。
- SQL 寫入階段在交易內重驗期間和學校參照，按現行/舊校鍵八原因組處理同值忽略、缺組新增、異值拒絕；實際隔離 SQL 行為待 Gate 4。

## Gate 3 本機驗證

| 驗證 | 結果 | 證據 |
| --- | --- | --- |
| Python 來源前處理 | TVEDB 4,208 筆；MOE 7,404 筆 | `/tmp/udb-teacher21-gate3/{tvedb,moe}/` |
| Python 契約測試 | 2/2 pass | `pytest src/cli/tests/python/test_teacher21_normalization.py -q` |
| C# 教21 單元測試 | 21/21 pass | `/tmp/udb-teacher21-gate3/teacher21-tests.log` |
| 教師架構測試 | 1/1 pass | `/tmp/udb-teacher21-gate3/teacher-architecture-tests.log` |
| 全 CLI 架構測試 | 37/37 pass，0 warning，0 error | `/tmp/udb-teacher21-gate3/architecture-tests.log` |
| 公開 CLI JSON 預覽 | TVEDB 4,208→33,664；MOE 7,404→59,232，皆 exit 0、written 0、committable false | `/tmp/udb-teacher21-gate3/{tvedb,moe}/cli.stdout.json` |

兩個 CLI 預覽命令均使用 `teacher-reducing-teaching-hours import --file <normalized.xlsx> --manifest <manifest.json> --config <normalization-*.json> --target json --error-output <issues.csv>`；參照連線為正式資料庫的唯讀查詢路徑，未選用 `mssql` 目標。預覽完整 JSON 保存在 `/tmp`，輸出未置入 repository。

產物 SHA：TVEDB manifest `43c773546dfa3199b56182b41239cb339c12430a175b62502fbdb468b5cb0062`、report `d0cf07688259cf305f1dddbb6658519669c5964632325583bfdc5047b53bcc10`、CLI JSON `da8c3911817da1b01f7f67089eff06410654a1b0ce286afee5b385ad01e4ac7b`；MOE manifest `9239ad00ef02cef0c20f4236e75235bd8e1c38eadf6580906fcff3f39193c6e0`、report `1ed3660167460c186a667405483feb4857bcb91b6ceec82c17a6acbb7d29d2e6`、CLI JSON `d5211aefdf41180e2fa3de806cdc2c275314c04894e7ca276845a4d77c554cbf`。

對照見 [Observed Graph](observed-graph.md)。
