# 教21-1 Gate 4 Unicode 保存設計變更

使用者在首次隔離 SQL 驗收後再次裁定「字都是保持原字」。原 Gate 1 契約已要求系名只去空白，但正式 `varchar(150)` 實際改變 6 個來源列的相容漢字；本變更將「資料庫讀回 Unicode 碼點完全一致」明列為 raw 驗收條件。舊 [Expected Graph](expected-graph.md) 不改寫，另記本次設計差異：SQL 目標先驗 `department_name nvarchar(150)`，全新 Unicode 隔離庫取代舊 `varchar` 庫作 Gate 4 驗收；正式 schema/部署仍未授權。CLI JSON／平面／manifest 流程不變。

前置契約測試 `T21_CHANGE_01` 驗 SQL 儲存型別 `nvarchar(150)`（`sys.columns.max_length=300`），拒 `varchar(150)` 與縮短 `nvarchar(100)`；`T21_CHANGE_02` 驗 `料 U+F9BE` 在 shape 後原樣保留。先以可編譯 stub 執行，四個 test cases 中 `nvarchar(150)` 期望案例因 assertion 失敗，另三案通過；process exit 1、未 skip/abort，原始 log `/tmp/udb-teacher21-gate3/gate4-unicode-red.log`、TRX `src/cli/tests/IPWeb.AccountingImport.UnitTests/TestResults/teacher21-unicode-change-red.trx`。當時測試檔 SHA `e7a8232652fe541879e802d02b872a904d24774cbc61a77258c7cd163747af0b`、stub 檔 SHA `df62a2f441e4155d10269894598d25702474fbdadf34d4821d13bcba76ea882f`、log SHA `05ec14b8cde0427e200019d9cb6081eb6c67350bac42bc9585e4cfc60eb641cc`、TRX SHA `52210cd93dc7643d8aa7232e802560c4722e9e9c0a4f917d0a0b7fd77f32a45f`。這是 Gate 4 新裁定後的追加 RED，不回填 Gate 2 歷史。

實作後同一 filter 4/4 GREEN、process exit 0，log `/tmp/udb-teacher21-gate3/gate4-unicode-green.log`、TRX `src/cli/tests/IPWeb.AccountingImport.UnitTests/TestResults/teacher21-unicode-change-green.trx`。交易寫入前透過 `sys.columns` 檢查型別；舊正式/隔離 `varchar` schema 不符合，不得靜默寫入改字。此檢查不是正式庫 DDL 授權。

正式庫 SELECT-only 依賴盤點 `/tmp/udb-teacher21-gate3/gate4-unicode-dependencies.json`：兩個 view 直接依賴 raw；系所 view 的 `ISCED_NAME` 現為 `varchar(150)`，會受 Unicode schema 變更影響，校級 view 不輸出系名。正式既存 `varchar` 已失去的原字無法僅靠型別擴充恢復，若未來正式改 schema，需要獨立來源回補/比對方案。原唯一鍵的 `department_name` 佔 150 bytes；改 `nvarchar(150)` 為最多 300 bytes，索引鍵其他欄仍須在隔離庫以真資料驗證碰撞與限制。本輪僅做全新隔離庫試驗；正式庫持續 SELECT-only。
