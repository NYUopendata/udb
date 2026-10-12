# 教17 Gate 3 CLI 實作與架構驗證

狀態：**Gate 3 主 agent 審查通過；後續 Gate 4 隔離 SQL 驗收見[紀錄](gate4-isolated-replay-record.md)**。[鎖定契約](contract-candidate.md)、[Expected Graph](expected-graph.md)與[Observed Graph](observed-graph.md)各自保留；正式 `HEIP_114_PRODUCTION` 只做期間與學校參照 SELECT，零寫入。

## 實作路徑

`Program` 新增 `teacher-academic-research-adjustment import` dispatch。命令只接受 `--file <normalized.xlsx>`、`--manifest`、`--config`、`--target json|mssql`、必填 `--error-output`；先驗問題清單可寫，錯誤整批 exit2 並輸出固定七欄 UTF-8 CSV。`TeacherAcademicResearchAdjustmentImporter` 核對核定來源 SHA、mapping SHA、manifest/report/平面雜湊、工作表、表頭、200 列與原列追溯，查 113 下及 114 上有效期間鍵與 100 校唯一現行鍵。`ContractBoundary` 嚴格驗三個業務欄與旗標一致性、來源重鍵，一來源列生成一 raw 列；「部分完成」精確轉 `partially_finished`。JSON 預覽標示既存衝突未查、不能提交與寫入零筆。

`TeacherAcademicResearchAdjustmentWriteStages` 建立正式目標 11 個非 identity 欄的 DataTable；單一 SQL 交易先查舊校鍵，再按（期間、來源、現行校鍵）查既存。三個業務欄同值則忽略並保持既存 `ACTIVE`／稽核欄；任一異值或既存同業務鍵多列則拒絕；缺列新增 `ACTIVE=N`。交易失敗由 context Dispose rollback。此處僅以 recording gateway/context 做實作層驗證；真 SQL schema／identity／rollback／retry 留 Gate 4。

## 真 CLI JSON 與獨立原件對照

[CLI 命令](evidence/gate3-preview.command.json)在 `--target json` 執行，連線資訊僅以子程序環境變數提供，來源為 `ImportExcel/App.config` 的 `HEIP_Conn`；[連線說明](evidence/gate3-preview-connection-note.txt)不含憑證。正式庫只執行查有效期間與唯一現行校參照的 SELECT。process exit **0**，輸出 JSON 留本機 `/tmp/udb-teacher17-gate3-preview.json`，SHA-256 `7bcd1d52985551f3081f689a161efdfd73c216f5e8e49da79398baea0ea7c212`；git 證據只留摘要與命令，不提交 200 校逐值 JSON。

[獨立原件核對程式](oracle/verify_gate3_preview.py)直接讀核定 Excel，不載入 mapping 或受驗轉換程式；逐來源列比對 JSON 的九個原始欄及九個目標欄，共 **1,800＋1,800 格零差**。113 下 100、114 上 100；唯一「部分完成」寫為 `partially_finished`。JSON `original=200`、`expanded=200`、`written=0`、`existingConflictCheck=not_run`、`committable=false`。核對結果見[evidence/gate3-preview-verify.stdout.json](evidence/gate3-preview-verify.stdout.json)。此預覽不查正式既存衝突，不宣稱可提交。

以實際 CLI 提供多一個換行的 mapping 副本，[篡改負例](evidence/gate3-negative-mapping.command.json) process exit **2**，本機問題 CSV 有固定七欄及一筆來源契約錯誤；檔案層錯誤無可歸屬原列，`source_row` 為空。[摘要](evidence/gate3-negative-mapping.issues-summary.json)不保存逐校原值。來源錯值、同鍵與既存衝突另由目標測試驗證；真 SQL 負例待 Gate 4。

主審複查後修正命令入口：先解析並預檢 `--error-output` 可寫，再驗 `--file`、`--manifest`、`--config`。已提供有效問題清單路徑時，來源檔缺參數、錯副檔名或不存在會產固定七欄 CSV 並 exit **2**。真正命令語法錯誤（未知、重複、未給值的旗標；缺少或無效的 `--error-output`；無效 `--target`）仍 exit **64**。真 CLI [路徑負例摘要](evidence/gate3-path-negatives-summary.json)記錄五案 exit 2 且各一筆 CSV，以及缺少 `--error-output` 一案 exit 64；五案均不需連線資料庫。`ReconcileSources` 在期間或學校參照缺失時仍驗該列可判定的枚舉及旗標，累積問題後整批拒絕。

## Build 與測試

[機器摘要](evidence/gate3-run-summary.json)列各 TRX SHA、程序結果及預覽摘要；完整命令、stdout、stderr、exit 均以 `gate3-*` 同名檔存 `evidence/`。TRX 本機檔受 `evidence/.gitignore` 忽略。

| 執行 | 結果 |
| --- | --- |
| Release solution build | exit 0；**51 warning、0 error**（重新編譯時既有其他測試檔警告） |
| 教17 targeted unit | **49/49** pass，無 skip |
| 全部 unit | **1,710/1,710** pass，無 skip |
| ArchitectureTests | **37/37** pass，無 skip |

教17新增十六個 Gate 3 測試，涵蓋正式 11 欄與新列 N、既存 Y 同值忽略、`part`／`partially_finished` 異值拒絕與既存值清單、舊校鍵衝突、實際插入例外的 recording rollback、公用命令問題 CSV、來源路徑錯誤、缺參照行仍累積業務格錯誤，以及清單不可寫時在 importer 前拒絕。Gate 2 的 33 案全部轉 GREEN。這些測試不替代 Gate 4 的真 SQL 隔離驗收。
