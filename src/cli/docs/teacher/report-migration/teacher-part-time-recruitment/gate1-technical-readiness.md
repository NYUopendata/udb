# 教15 Gate 1 技術就緒盤點

狀態：2026-10-12 唯讀程式盤點，HEAD `e88a4a11b`；盤點當時教15尚待裁定，後續四項已由使用者核定，見[教15決策紀錄](decision-record.md)。本紀錄只說明可參考的既有結構及本表差異；教16的[業務裁定](../teacher-part-time-not-rehire-reasons/decision-record.md)不能移作教15授權。

| 教16 已提交結構 | 教15可參考處 | 必須依教15另行確認的差異 |
| --- | --- | --- |
| `Program.cs` → `TeacherPartTimeNotRehireReasonsCommand.cs` | 獨立 CLI 指令、`json`／`mssql` target、錯誤輸出與明確 exit | 教15需自己的指令、訊息與核定的錯誤清單政策 |
| `TeacherPartTimeNotRehireReasonsContractBoundary.cs` | 核對 normalized 原件／mapping／manifest／報告 SHA，原列追溯、來源到目標 shaping、拒絕原因 | 教15平面是 **11 欄＝5 個識別／描述欄＋6 計數欄**；教16是 24 欄及 18 理由＋總計。教15無總計欄，不可套用其驗算 |
| `TeacherPartTimeNotRehireReasonsImporter.cs` | 分離讀取、驗證、參照、預覽與寫入 | 教15每校展開 **6 筆**，由三種 `situation` × `major_job` 二值組成；教16每校 18 理由筆 |
| `TeacherPartTimeNotRehireReasonsWriteStages.cs` | `IAccountingDbContext` 交易、既存查詢與鎖、bulk insert、`trx_user` 欄位映射、失敗回滾 | 教15正式表 **12 欄**，比教16多 `major_job`；業務唯一鍵為六欄，含 `situation` 與 `major_job`，不是教16的五欄理由鍵。0007 後續已由本表獨立核定使用現行鍵及舊鍵衝突守衛 |
| 教16 Gate 4 隔離庫與 oracle 結構 | 正式 schema 快照與本機隔離 SQL 分別查核、保留資料重匯、rollback/retry | 教15須以自己原件六欄獨立建立 882 筆預期值，不得由教16理由資料或其 mapping 推導 |

教16的 CLI 對 0007 使用現行校鍵，遇同年度同來源舊鍵既存時在寫入準備階段整批拒絕，JSON 預覽標示未查既存衝突。教15後續已獨立核定相同原則；正式 114 教15的 0007 六筆也在舊鍵。僅按校碼比對 882 個計數相等不足以證明可安全重匯，須檢查實際 `university_key` 與雙鍵衝突。
