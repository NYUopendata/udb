# 研5 legacy／migration 對照

範圍：`FrmSirdTeacherResearchSponsor.cs` 的raw匯入，不含每師平均呈現或發布。目標命令 `research-teacher-research-sponsor import`；20欄寫入 `SIRD_TEACHER_RESEARCH_SPONSOR`。

| 責任 | Legacy | Migration／判定 |
| --- | --- | --- |
| 16欄來源 | Domain.Research/FileOperation/SirdTeacherResearchSponsor/TeacherResearchSponsorFileMapping.cs | ReadSource核對原檔hash、manifest及欄位，原始Excel唯讀；僅兩指定profile驗收 |
| 九資助者 | Domain/SirdTeacherResearchSponsor/Domain/Sponsor.cs、TeacherResearchSponsor.cs | G1–G6/E/O/S固定順序，一原始列九列，包括0；不按業務欄位去重 |
| 主持人 | TeacherResearchSponsor.cs中文五類→A–E，其他保留 | ApplyBusinessRules同值；金額Int32，invalid→0同舊規則，新增定位警告 |
| 負額 | Form.Execute Console警告但繼續 | 每計畫定位warning、保留負額繼續；不是阻擋匯入 |
| 學校 | Public.GetUniversity全SYS_B，Form任取首筆／missing寫- | **核准差異**：既有GetUniversityKeyByNormalizedId，exact來源碼、ACTIVE=Y、非IS_OLD；不套CURRENT。0或多筆可定位錯誤且整批零寫入；不改共用SQL |
| 正規化 | 舊來源字串查詢 | **核准差異**：trim、純數字補4位、英數碼保留；不把舊校映成新校；0007/1036保留有效來源key |
| 20欄 | Form.Execute及Data | 同ISCED→DEPARTMENT_ID/ISCED_ID，DIRECTOR/PROJECT_ID=-，HAVE_DATA=Y、ACTIVE=N、Robot/1；時間每批單一clock |
| 寫入 | 舊先GetsysKey後bulk、DataColumn.AutoIncrement | **修正**：業務SEQ_RPT與bulk同一transaction；RPT_SEQ由DB identity，不client配號；CHECK真失敗row/seq rollback後retry通過 |
| 預覽 | 舊IsTest會先配號 | **安全差異**：JSON預覽零DB寫入、CreateNew避免覆寫；MSSQL需明示test環境，非正式寫入 |
| 執行入口 | WinForm Execute | 七stage既有TrackedPipelineDefinition/Executor，單一入口；沒有改kernal |

UI路由、分頁、匯出、快取不屬本raw CLI範圍；不虛構WinForms runtime parity。程式靜態對照＋兩真Excel独立oracle/隔離SQL已完成，正式schema/reference未驗證。Identity101,3、CP950、UT參照屬本次核准fixture，不能當正式證據。

原始receipt `src/cli/.local/research5-replay-20261005/receipt.json` SHA256 `0f3d265b642b4ddf067a028428bc55dda5c58cea2439bc2f4e9a614182a28c13`。主agent已review九資助者/20欄、查詢警告差異、同交易bulk、單executor及sharedSQL未改；commit前另看獨立staged snapshot結果。
