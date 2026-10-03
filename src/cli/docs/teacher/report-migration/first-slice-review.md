# 教1-2 首張範圍及 QA 提案

狀態：DRAFT，尚未授權 runtime fill。

## 候選 scope

先逆向 `FrmStatTeacherIntegation`、`StatTeacherAppService`、其 domain value mappings 與 `STAT_TEACHER_INTEGATION_STATISTICS` DDL。以統計處 flat 整合來源為候選 import SSOT，以 PART1 `1-2` 為候選 verification-only 報表。校級舊入口 `FrmStatUniversityTeacherStatistics` 僅作歷史對照，不在證據不足時另建平行匯入器。

## 已確認與待決

- Legacy 整合來源 17 欄對應校／系／專兼任／國籍／編制／年齡／學歷／教師類別／聘書職級／性別／人數；`StatTeacherAppService` 使用 Period 與 University QueryService，學期固定字串 1。
- Legacy 寫 22 欄 DataTable，首欄名 `RptSeq`，不是直接假定通用 `RPT_SEQ`。需依 DDL／mapping 四方核對。
- 語法/第一階段.sql 證實多個編號共用整合表的歷史操作，但不單憑啟用 SQL 推定每張聚合／排除條件。
- 已找到消費 view `OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW`，110年後分支讀整合表並要求 REGULAR='Full'，排除 UNIVERSITY_TYPE='Air'，join SYS_RPT_MST 與 OPENDATA_B_SBRD_UNIVERSITY_MTL；依school/year/semester/ACTIVE聚合，非Current校的輸出key採group key。此為報表消費語意，不能挪成匯入filter。
- 四份 XLS profile 已以隔離 LibreOffice 轉至 `/tmp/teacher-xls-preview-cmCwI0` 後讀取；原始 XLS hash保留，conversion僅preview，非正式normalization。

## Contract 草案方向

使用既有 Seed 七階段；ReadSource readonly DTO，Validate 結構，Rules 負責 legacy value mappings 與 QueryService，Shape 決定 target grain，Prepare 技術 write plan，Commit provider boundary。資料讀寫、metadata/序號與 JSON artifact 分離；不得改 legacy unknown school、period、列停止及 default 語意。

## QA 規劃

1. 有效整合列的 target 全欄、各代碼 mapping、COUNT 精確值與順序。
2. 分別鎖定缺 header、錯誤 numeric、未知列舉、period／school missing/duplicate 的實際legacy行為；不可一律預設fail／零寫入，以下列逆向事實為基準。
3. 空列停止及字串 trimming 與 legacy 等價，原 Excel 唯讀 checksum 保持。
4. Normalization 僅核准 presentation transform；source17欄不任意值更動。
5. JSON與MSSQL同一業務投影；schema type/length/nullability/order，identity 與 SYS_SEQ 分別驗證。
6. 隔離 SQL 實際兩輪不 reset，既有列完整保持；失敗 Bulk 導致 target／business sequence共同 rollback。formal reference 未提供須獨立標記。
7. 若教1-2為 derived view，以獨立 source-to-target aggregation oracle 驗證，不把該表冊當第二份持久化來源。

高風險守則：materialized-header 對 flat source 可候選 skip、PART1 comparison apply；totals／same-pipeline summary apply（需先核實）；identifier parity apply；bootstrap override apply。這些是候選審查項，不是已通過的 gate。

## 逆向補充與未解邊界

- `FrmStatTeacherIntegation.StudentImport` → `StatTeacherAppService.AddStatTeacherIntegation` → `CreateNew`，沒有呼叫 `Validate()`；不能因 model 存在 Validate 就當原路徑會拒絕值。
- COUNT 使用 int.TryParse，解析錯誤／溢位為0，負數仍保留；未知年齡0、未知學歷與職級及教師類別空字串；未知專兼任原文保留；未知編制SystemType.None。是否加嚴必須另作行為變更審查。
- UniversityInfo 用 `Find(paddedId, false)`，只按id取first；不應套上 current/is_old篩選。缺school回空ValueObject；Period按year及固定semester1 first，缺reference為null key。兩者未在本入口Validate；落庫失敗時legacy bulk吞exception，CLI需清楚錯誤回傳但不得無聲改skip策略。
- `Agent_Conn.ExecuteSqlBulkInsert` 未加 ColumnMappings，按ordinal，KeepNulls且未KeepIdentity；故來源DataTable `RptSeq` 與DDL `RPT_SEQ`名稱不一致不代表legacy本身映射失敗。正式identity metadata未核，離線假設須分列。
- Importer職級副教授/助理教授輸出 `Associate Prof`／`Assistant Prof`；消費view條件為 `AP`／`Asst Prof`。原 `語法/統計處/統計處教職類.sql` 有ACTIVE=n限定的後處理UPDATE轉碼。這是既有多步流程，不能當新migration缺陷後直接改成view值。

待review決策：本slice保持純importer等價，將後處理／發布步驟列明示後續；或明確核准把上述轉碼收斂進新流程（需另定contract與等價測試）。在決策前不fill runtime，不把全部report sign-off列DONE。

## 後處理範圍決策

證據位置：`/home/cys/external/plan-work/語法/統計處/統計處教職類.sql` 第38–48行，三個ACTIVE=n限定UPDATE依次將Lecturer→Instructor、Assistant Prof→Asst Prof、Associate Prof→AP。SQL沒有年度、來源或批次條件。檔案存在只能證明歷史處理語法，未找到自動caller或逐批執行紀錄，不能斷言每批必經。

`OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW.md` 第241–246行只對AP／Asst Prof／Instructor計數。現在統計處整合來源58,098資料列的rank全為中文，副教授12,908列、助理教授18,570列，legacy講師本來輸出Instructor，因此Lecturer修正對本候選來源不觸發。`語法/第一階段.sql` 第247–250行另外做ACTIVE=N→Y，屬發布，不是轉碼。

| 選项 | 範圍與影響 |
| --- | --- |
| A：保持純importer等價 | 新CLI維持Associate Prof／Assistant Prof；來源→raw table可獨立驗收，但不能宣稱發布view已對齊。既有後處理及ACTIVE發布保持外部步驟並在handoff明列。 |
| B：核准將職級轉碼納入新batch | Rules直接輸出AP／Asst Prof／Instructor，只影響本次新資料，不執行無批次限制的全表UPDATE；屬明示行為改變，contract記錄before/after，來源oracle需依核准canonical mapping驗證。ACTIVE發布仍排除。 |

未選定前維持draft；不以review建議冒充業務核准。

## Source profiling（不是 acceptance）

114整合來源共58,098資料列：專任31,339列、兼任26,759列。以學校代碼（包含1R02等字母數字代碼）彙整專任人數，與PART1／1-2每校68個數值欄總計比較，147校key集合相同、147校總計全等，雙邊總數41,649。這僅佐證共享來源關係，未取代逐欄／view／DB驗收，亦未核定發布前職級轉碼。

## 新 CLI 全 target 反查

不以 command prefix 判斷。從 `ImportExcel/OpenData/Teacher` 與 `OpenDataInputModel/Teacher` 的完整符號引用交集ERD表名得到25個target/table線索，對全部 `src/cli/src/**/*.cs`（排除bin/obj）做大小寫不敏感完整identifier匹配，無命中。包含STAT_TEACHER_INTEGATION_STATISTICS、STAT_TEACHER_STATISTICS、STAT_UNIVERSITY_TEACHER_STATISTICS、STAT_UNIVERSITY_TEACHER_STUDENT_RATIO、SIRD_EMPLOYMENT_COUNSELOR及其餘legacy教職表。此為靜態字面引用範圍，未推論動態反射/外部資料表。
