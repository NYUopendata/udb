# 教16 Gate 3 實作、架構與唯讀預覽

狀態：**Gate 3 候選，待主 agent 審查**；尚未進 Gate 4 隔離 SQL 驗收。契約見[鎖定契約](contract-candidate.md)，依賴對照見[Observed Graph](observed-graph.md)。教15未追蹤文件未修改。

## 實作

CLI 新增 `teacher-part-time-not-rehire-reasons import`，接收核定共用 Python normalized XLSX、manifest、mapping、`--target json|mssql` 及必填本機 `--error-output`。讀入時核四種 SHA、報告、24 表頭、147 列與原列映射；按校碼查唯一現行參照，逐列嚴驗 19 個數值及總計，展開 18 理由並保留零。錯誤清單為 UTF-8 CSV，欄位 `source_row,university_id,column_name,raw_value,reason`，每問題一列，穩定排序；有問題整批拒絕。CLI 在進入匯入委派前先寫入空表頭以驗證錯誤清單路徑可寫，若路徑不可寫即拒絕；後續驗證錯誤可覆寫成完整清單。SQL 準備階段同交易先查同校碼舊鍵既存列，明列 old/current key 與筆數，再判同鍵同值忽略／異值拒絕；正式 10 個非 identity 欄明確映射，新增 `ACTIVE=N`。未寫入正式庫。

Gate 3 新增持久化替身與 CSV 測試，不回填 Gate 2 的 RED 歷史。一次開發中遇到 `InvalidDataException` 是 sealed type 的編譯錯誤，已改為 `InvalidDataException.Data` 附結構化 issues，並重跑 final build／tests；此錯誤不是 Gate 2 RED。主 agent 第一次 Gate 3 放行後，另補錯誤清單路徑的**交易前預檢**與一個拒絕測試，並重新執行全部 final gates；原放行版本已變更，待 Gate 4 審查先複核補丁。更新後 solution build process exit **0**、0 error，見 `evidence/gate3-build.*`；目標 unit **41／41**、全套 unit **1,622／1,622**、architecture **37／37**，所有 runner process exit **0**、無失敗／跳過／中止。確切命令、完整 stdout／stderr、exit 與本機 TRX 的 hash 見[機器摘要](evidence/gate3-run-summary.json)。TRX 由局部 `.gitignore` 忽略，不納入 git。

## 真 CLI 唯讀 JSON 預覽與原件對帳

`--target json` 透過正式 `HEIP_114_PRODUCTION` 的 `SYS_B_UNIVERSITY` 只做現行校鍵 SELECT，不接觸正式目標寫入。第一次缺本機 CLI 連線參數回傳 exit 2；第二次用舊連線字串遇 SQL pre-login TLS handshake exit 2；兩次失敗輸出曾覆寫同一個本機預覽檔，最終完整成功輸出及 exit 已保存，失敗的命令形態與原因在本紀錄揭露，無將其當資料 RED。最終命令以單次子程序環境讀 `ImportExcel/App.config` 的 `HEIP_Conn` 並附 `Encrypt=False;TrustServerCertificate=True`，未將密碼寫入命令、證據或版控；連線說明見 `evidence/gate3-preview-connection-note.txt`。

最終真 CLI preview exit **0**，147 校展開 **2,646** 理由列，理由人數合計 **9,480**，`0007` 目標現行鍵 `00001820B2E6`。JSON 明示 `existingConflictCheck=not_run`、`committable=false`、`written=0`；正式教16 114 既存 `0007` 舊鍵 18 筆由 Gate 1 唯讀證實，此預覽**不代表可寫入**。完整 preview 含逐校原值，留在本機忽略的 `evidence/gate3-preview.stdout.json`，SHA-256 `d0c9ebecf26539c70a4624e08500cbb09f851353ae8d66f0cb1d3d3c19bf085b`；版控只存[摘要](evidence/gate3-preview-summary.json)與[獨立原件查核程式](oracle/verify_gate3_preview.py)。

獨立查核直接讀原始 Excel，不重用受驗 mapping 或 CLI 程式：147×24＝**3,528 個唯一來源格**、2,646 個理由計數、全部來源列／理由鍵及固定欄位逐一比對，零缺漏、零重複、零異值。預覽中原值每筆展開列各檢查一次，計 63,504 次欄位檢查；此為同 3,528 原格的 18 次重複，不冒稱額外原件格。錯誤 CSV 在成功預覽時只有表頭，不含問題列。

## 限制與下關

SQL PrepareWrite、bulk insert、舊鍵拒絕、既存重匯、真資料庫 rollback／retry 目前只有單元替身測試，尚未執行 Gate 4 的隔離 SQL 驗收。正式 114 既存舊鍵使正式匯入在契約上須拒絕；正式資料更正另案，本批不執行。Gate 4 須分別以**無舊鍵**隔離情境驗首次匯入，及**預置舊鍵**情境驗整批拒絕與 CSV，另驗同值、異值、部分補列、真 SQL 故障回滾及重試。主 agent Gate 3 審查放行前，不進 Gate 4。
