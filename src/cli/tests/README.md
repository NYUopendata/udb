# CLI 測試分類

`UnitTests`、`IntegrationTests`、`FunctionalTests` 採相同的 `領域／表冊` 目錄：

- `Accounting/<報表名稱>/`：各財務報表。
- `School/School<編號>_<報表名稱>/`：校務表冊；校8／9、校10／11 各共用一組匯入契約，因此合併歸類。
- `Student/<報表名稱>/`：學生表冊；同一匯入契約涵蓋多張表冊時共用目錄。
- `Evaluation/InstitutionalEvaluation/`：校務評鑑。
- `Shared/`：跨表冊的設定、Excel 讀取、學校查詢與通用 fixture。領域內共用案例放在該領域的 `Shared/`。

表冊專用 fixture 放在所屬表冊的 `Fixtures/`。跨測試專案共用的 fixture 實體放在 `tests/Shared/School/<表冊>/Fixtures/`，透過各專案的 `Compile Link` 顯示在相同表冊目錄。

## 學生表冊對照

| 目錄 | 表冊 |
| --- | --- |
| `StatStudentStatistics` | 學1-1、學2-1、學2-2 |
| `SirdCollegeGrandPeopleStatisticsAndDegreeInfo` | 學2-3 |
| `SirdGraudatedMasterAndDoctorateThesis` | 學2-4 |
| `StatForeignStudentStatistics` | 學3 系列 |
| `SirdDelayGraduationStatistics` | 學4 |
| `SirdContinuingEducationAndExchangeStudentsStatistics` | 學5 |
| `SirdStudySituationStatistics` | 學6～8 |
| `SirdJointDualDegreeStudentsStatistics` | 學9～10 |
| `SirdInternationalUniversityCooperation` | 學11 |
| `StatDepartmentRegistrationRateStatistics` | 學12-1 |
| `StatSystemRegistrationRateStatistics` | 學12-2 |
| `StatUniversityRegistrationRateStatistics` | 學12-3 |
| `StatSuspendStudentStatistics` | 學13-1、學13-2 |
| `StatDropOutStudentStatistics` | 學14-1、學14-2 |
| `SirdParticipationStatistics` | 學15 |
| `StatStudentRetentionRateStatistics` | 學16 |
| `MoePartTimeStudentAssistant` | 學17 |
| `MoePartTimeStudentAssistantImplementation` | 學18 |
| `MoePartTimeStudentAssistantAvgSalary` | 學19 |
| `StudentInternshipSituation` | 學20 |
| `StudentInternshipInstitution` | 學21 |
| `StudbStudentStatistics`、`StudbSuspension`、`StudbDropout` | 學生資料庫來源的學生人數、休學、退學匯入 |

## 測試責任

產品測試驗證資料規則、來源格式、匯入結果、SQL／JSON 寫入契約及錯誤邊界。正式 normalization 程式與來源 manifest 屬於匯入介面，相關案例依表冊保留。

僅驗證型別可見性、依賴介面、stage effect 標記等靜態限制的案例歸 `ArchitectureTests`，並按相同領域／表冊分類。混有實際規則或資料轉換斷言的案例仍屬產品測試。

任務執行紀錄、交接文件、一次性程式產生器與驗收 harness 的自我測試不得放入這三個產品測試專案。批次證據與重播工具沿用各自的 evidence／operations 位置。

目錄分類不改變既有產品測試 namespace 與案例名稱，既有 `FullyQualifiedName` 篩選仍可使用。跨財務表冊的 `PersistenceModelTests` 以 partial class 分檔，各案例放在對應表冊下。
