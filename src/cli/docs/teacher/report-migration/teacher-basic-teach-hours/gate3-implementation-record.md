# 教19 Gate 3 實作紀錄

狀態：**主 agent 已放行 Gate 4**。本文件記錄 Gate 3 截點；後續隔離 SQL 等價、rollback 與 retry 見 [Gate 4 紀錄](gate4-isolated-replay-record.md)。正式資料庫仍未寫入。

`Program` 公開 `teacher-basic-teach-hours import`。命令要求正規化 XLSX、manifest、JSON mapping、`json|mssql` target 及 UTF-8 問題 CSV 路徑。先寫空問題清單確認可寫，再驗來源原件及產物 SHA、來源與 mapping 身分、表頭、列數、原列號。兩份 mapping 的 SHA 分別鎖為 `cfb3443d6e6f69d16a9758ef368bbc818243916bab1d576d5341cb80336a64b7` 與 `38cbc4f99dba19790bae9cb955f16d37683da2adcf0e323d4759c3f1c370389e`。`TeacherBasicTeachHoursContractBoundary` 驗期間、校碼、四時數 decimal(10,2)、來源重鍵，並依 `Lecturer` 展列；問題 CSV 的 `original_cells_json` 保留全欄。

Gate 3 主審指出原先只比 `manifest.dataChecksum == manifest.expectedDataChecksum`，平面資料格與 metadata 可一起改。修正後兩來源固定核定資料 checksum 分別為技職 `3484e718e7e61d33c5d14045b0eb1922f031398119d70740286c44ef975a0bca`、教育部第二次 `3d9ae43686225f7d54b6972b62b103774c5b4203c13a0d26cd40c50227a8e385`；CLI 同時驗 `sourceDataChecksum`、`dataChecksum`、`expectedDataChecksum` 與從平面真實格子重算值。這是核定原件完整性加強，沒有修改業務值。問題 CSV 的顯示欄若有 `=,+,-,@` 公式前綴，加文字前綴；完整原字面仍在 `original_cells_json`。

`json` 預覽以實際兩份平面檔走公開 CLI，透過程序環境變數提供既有 HEIP 連線作期間／學校唯讀 SELECT；未把憑證存入證據。技職 147→588、教育部第二次 149→596，exit 0、零寫入、`committable=false`，摘要與本機逐列 JSON 雜湊在 [Gate 3 摘要](evidence/gate3-summary.json)。正式庫只做唯讀查詢。

`mssql` 路徑在一個 `SqlAccountingDbContext` 交易中重查期間與唯一現行校參照，讀既存現行與舊校鍵。完整四職級同值保留既存列；`0007` 完整同值舊鍵也保留；缺職級、異值、雙鍵及其他舊鍵拒絕整批。新四列以 `ACTIVE=N`、`Robot`、交易日期 bulk insert，`rpt_seq` 由 identity 產生。例外時沒有 `Commit()`，context dispose 回滾。此路徑的真 SQL 行為尚未經 Gate 4 隔離資料庫驗證。

Gate 3 原先單元測試 43/43 通過，[原 TRX](evidence/teacher19-gate3-unit.trx)。完整性修正新增三個行為案例；填實作前保留 [RED log](evidence/gate3-integrity-red.log)、[RED TRX](evidence/teacher19-gate3-integrity-red.trx)、[來源快照](evidence/gate3-integrity-red-snapshot.json)：3/3 真 assertion failure，build 與 discovery 成功。修正後教19單元測試 **46/46** 通過，[GREEN TRX](evidence/teacher19-gate3-integrity-green.trx)；架構測試 **37/37** 通過，[TRX](evidence/teacher19-gate3-architecture-integrity.trx)。兩者均含成功 build。曾同時啟動兩個共享 CLI 目標的 build，單元測試那次因 `ref/IPWeb.AccountingImport.Cli.dll` 被另一程序佔用而失敗；改為依序重跑後通過，沒有修改功能來掩蓋錯誤。

[篡改產物公開路徑重播](evidence/gate3-integrity-forged-artifact-replay.json)分別複製兩份核定平面 XLSX，改一格時數，重算平面 SHA、三個 manifest checksum 與 report SHA；兩份皆在資料庫連線前 exit 2，原因為核定原件 checksum 不符。可重現腳本為 [replay_gate3_integrity.py](oracle/replay_gate3_integrity.py)。原件與 Gate 2 產物保持不變；重播只使用暫存複本及非連線佔位字串。

[Observed Graph](observed-graph.md) 與 [Expected Graph](expected-graph.md) 對照無待裁定的價值差異。Gate 4 應以獨立原件 oracle 對兩個 JSON 預覽逐列四值，再到隔離 SQL 測同值重匯、`1R04`／`1148`、`0007`、衝突、部分組、SQL 故障 rollback 與 retry。
