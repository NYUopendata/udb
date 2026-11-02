# 校務 CLI 輸入邊界重新審查

唯讀快照：`1dd3ce5dd5eaa750329fc5fb23408a3cba50b9d1`。18 身分逐一審查；最新 SOP 完整完成 0、待補 18。本輪沒有執行測試、重跑 SQL 或連線資料庫。

- 普通按欄名讀值不等於猜表頭；只有實際掃描/多格式分支列為兼容。
- 資料值業務規則與 Excel 格式轉換分開；不改既有使用者裁定。
- 本次缺口不代表舊 CLI/SQL 驗收失敗；歷史結果保留。
- 缺 sourceRowNumbers 不單獨判違規；連續來源列可用明示起訖追溯。

## 校1-1 SchoolFees

判定：`PENDING_MAPPING_PROVENANCE_AND_FLAT_BOUNDARY`；最新 SOP `MIGRATION_PENDING`。

- manifest 必填，但只核 sourcePath/sourceSha256/outputSha256，未核 schema/config mapping hash/manifest outputPath 與 sheet 綁定。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SchoolFeesCommand.cs:40`、`src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesWorksheetReader.cs:20`、`src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesWorksheetReader.cs:26`。
- 直接取第一個實體列為表頭，不要求 RowIndex=1；Decode 未拒公式/merged cells，沒有完整固定 flat 邊界。未發現原始多層表轉置 fallback。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesWorksheetReader.cs:39`、`src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesWorksheetReader.cs:62`。
- 學制代碼/學制名稱二選一仍在 CLI；普通欄名 lookup 不列為猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesPipelineStages.cs:33`、`src/cli/src/IPWeb.AccountingImport.Cli/School/SchoolFeesPipelineStages.cs:68`。

歷史驗收：`src/cli/docs/school/report-migration/school11-acceptance-2026-10-05.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校1-2 MoeTuitionFeeStandard

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/MoeTuitionFeeStandardCommand.cs:59`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionFeeStandardStages.cs:28`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionFeeStandardStages.cs:45`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionFeeStandardStages.cs:42`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionFeeStandardStages.cs:92`。
- 表頭驗證要求學年度、學校代碼及至少一個已知分類；分類欄集合可變。這是既有分類契約，仍須在新 mapping/flat profile 中定義，不將名稱查找稱為猜表頭。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionFeeStandardStages.cs:135`。

歷史驗收：`src/cli/docs/school/report-migration/moe-tuition-fee-standard/acceptance-2026-10-05.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校2 CompulsoryCourseCredits

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/CompulsoryCourseCreditsCommand.cs:59`、`src/cli/src/IPWeb.AccountingImport.Cli/School/CompulsoryCourseCreditsStages.cs:28`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/CompulsoryCourseCreditsStages.cs:45`、`src/cli/src/IPWeb.AccountingImport.Cli/School/CompulsoryCourseCreditsStages.cs:42`、`src/cli/src/IPWeb.AccountingImport.Cli/School/CompulsoryCourseCreditsStages.cs:108`。
- 接受學制名稱或學制代碼二選一，來源欄型別分支仍在 CLI；應由 mapping 固定輸出契約，再保留需要的業務參照。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/CompulsoryCourseCreditsStages.cs:151`。

歷史驗收：`src/cli/docs/school/report-migration/compulsory-course-credits/acceptance-2026-10-05.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校3 GraduateCreditStructure

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/GraduateCreditStructureCommand.cs:59`、`src/cli/src/IPWeb.AccountingImport.Cli/School/GraduateCreditStructureStages.cs:28`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/GraduateCreditStructureStages.cs:45`、`src/cli/src/IPWeb.AccountingImport.Cli/School/GraduateCreditStructureStages.cs:42`、`src/cli/src/IPWeb.AccountingImport.Cli/School/GraduateCreditStructureStages.cs:105`。
- 接受學制名稱或學制代碼二選一；需固定 normalized 契約。正式 YEAR 不相容與 legacy 保留裁定仍是另外限制。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/GraduateCreditStructureStages.cs:152`。

歷史驗收：`src/cli/docs/school/report-migration/graduate-credit-structure/acceptance-2026-10-05.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校4 MoeLectureInfo

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/MoeLectureInfoCommand.cs:59`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeLectureInfoStages.cs:28`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeLectureInfoStages.cs:47`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeLectureInfoStages.cs:44`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeLectureInfoStages.cs:120`。
- 依固定必需欄名驗證；學制班別、科目類別、必選修的值映射屬業務規則，未發現原始多層表兼容。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeLectureInfoStages.cs:162`。

歷史驗收：`src/cli/docs/school/report-migration/moe-lecture-info/acceptance-2026-10-05.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校5 StatUniversityLibeary

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatUniversityLibearyCommand.cs:59`、`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyStages.cs:28`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyStages.cs:47`、`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyStages.cs:44`、`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyStages.cs:102`。
- 學年度、學校代碼加 ItemMappings 必需欄；寬資料轉 target 明細的業務模型處理不等同原始 Excel 格式 fallback。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyStages.cs:144`。

歷史驗收：`src/cli/docs/school/report-migration/stat-university-libeary/acceptance-2026-10-05.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校6 StatUniversityLibearyAvgFee

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatUniversityLibearyAvgFeeCommand.cs:59`、`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyAvgFeeStages.cs:28`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyAvgFeeStages.cs:47`、`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyAvgFeeStages.cs:44`、`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyAvgFeeStages.cs:99`。
- Rules 以資料年度減 2 至 4 動態組合來源表頭再映射到數值槽；這是真正年份嵌入表頭的格式依賴，應轉由 mapping 固定欄位。Validate 僅要求學年度/學校代碼，沒有完整指標欄契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyAvgFeeStages.cs:193`。
- 動態表頭細節與驗證入口。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyAvgFeeStages.cs:141`、`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyAvgFeeStages.cs:195`、`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityLibearyAvgFeeStages.cs:204`。

歷史驗收：`src/cli/docs/school/report-migration/stat-university-libeary-avg-fee/acceptance-2026-10-05.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校7 StatUniversityAreaOfLand

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatUniversityAreaOfLandCommand.cs:59`、`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityAreaOfLandStages.cs:28`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityAreaOfLandStages.cs:47`、`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityAreaOfLandStages.cs:44`、`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityAreaOfLandStages.cs:105`。
- 必需學年度、學校代碼、縣市與各土地欄名；未見非 flat fallback。縣市名稱轉代碼是業務參照。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/StatUniversityAreaOfLandStages.cs:147`。

歷史驗收：`src/cli/docs/school/report-migration/stat-university-area-of-land/acceptance-2026-10-05.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校8 StatAccommodationStatus

判定：`PENDING_REQUIRED_MANIFEST_AND_REMOVE_HEADER_HEURISTIC`；最新 SOP `MIGRATION_PENDING`。

- 命令沒有 manifest 參數；ReadSource 以無 manifest 的 ImportRequest 讀檔，CLI 沒有來源/mapping/output hash 接線。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatAccommodationStatusCommand.cs:26`、`src/cli/src/IPWeb.AccountingImport.Cli/Student/StatAccommodationStatusPipelineStages.cs:19`。
- 共用 reader 掃描第一個至少兩格非空的列當表頭，未找到則退到第一非空列；屬實際 header heuristic。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:36`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:146`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:150`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:156`。
- 僅驗證 11 個必需欄及重複欄，未核 mapping 的固定輸出契約；儲存格讀取未拒公式。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/Student/StatAccommodationStatusPipelineStages.cs:33`、`src/cli/src/IPWeb.AccountingImport.Cli/Student/StatAccommodationStatusPipelineStages.cs:45`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:143`。

歷史驗收：`src/cli/docs/school/report-migration/stat-accommodation-status/acceptance-2026-10-06.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校9 StatAccommodationStatus

判定：`PENDING_REQUIRED_MANIFEST_AND_REMOVE_HEADER_HEURISTIC`；最新 SOP `MIGRATION_PENDING`。

- 命令沒有 manifest 參數；ReadSource 以無 manifest 的 ImportRequest 讀檔，CLI 沒有來源/mapping/output hash 接線。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/StatAccommodationStatusCommand.cs:26`、`src/cli/src/IPWeb.AccountingImport.Cli/Student/StatAccommodationStatusPipelineStages.cs:19`。
- 共用 reader 掃描第一個至少兩格非空的列當表頭，未找到則退到第一非空列；屬實際 header heuristic。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:36`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:146`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:150`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:156`。
- 僅驗證 11 個必需欄及重複欄，未核 mapping 的固定輸出契約；儲存格讀取未拒公式。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/Student/StatAccommodationStatusPipelineStages.cs:33`、`src/cli/src/IPWeb.AccountingImport.Cli/Student/StatAccommodationStatusPipelineStages.cs:45`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:143`。

歷史驗收：`src/cli/docs/school/report-migration/stat-accommodation-status/acceptance-2026-10-06.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校10 SirdAssistancesForStudent

判定：`PENDING_SHARED_MAPPING_AND_REMOVE_OPTIONAL_OR_HEURISTIC_PATH`；最新 SOP `MIGRATION_PENDING`。

- MSSQL 要求 source profile，profile 路徑要求 v2 manifest 並核來源/產物 SHA；JSON 可同時省略 profile 與 manifest，形成邊界缺口；未核 JSON mapping/config hash。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:24`、`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:31`、`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:39`、`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:49`。
- 讀取仍經共用 FindHeaderIndex：至少兩格非空即當表頭並有非空列 fallback。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:50`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:146`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:150`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:156`。
- 依十個必需 flat 欄名校驗。學系/學制明細加總是使用者核准業務規則，不將加總本身列成原格式兼容。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:81`、`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdAssistancesForStudentCommand.cs:26`。

歷史驗收：`src/cli/docs/school/report-migration/sird-assistances-for-student/correction-acceptance-2026-10-06.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校11 SirdAssistancesForStudent

判定：`PENDING_SHARED_MAPPING_AND_REMOVE_OPTIONAL_OR_HEURISTIC_PATH`；最新 SOP `MIGRATION_PENDING`。

- MSSQL 要求 source profile，profile 路徑要求 v2 manifest 並核來源/產物 SHA；JSON 可同時省略 profile 與 manifest，形成邊界缺口；未核 JSON mapping/config hash。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:24`、`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:31`、`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:39`、`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:49`。
- 讀取仍經共用 FindHeaderIndex：至少兩格非空即當表頭並有非空列 fallback。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:50`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:146`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:150`、`src/cli/src/IPWeb.AccountingImport.Cli/Accounting/OpenXmlWorksheetReader.cs:156`。
- 依十個必需 flat 欄名校驗。學系/學制明細加總是使用者核准業務規則，不將加總本身列成原格式兼容。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/Student/SirdAssistancesForStudentPipelineStages.cs:81`、`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdAssistancesForStudentCommand.cs:26`。

歷史驗收：`src/cli/docs/school/report-migration/sird-assistances-for-student/correction-acceptance-2026-10-06.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校12 MoeTuitionAndMiscellaneousFeesExemption

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/MoeTuitionAndMiscellaneousFeesExemptionCommand.cs:60`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionAndMiscellaneousFeesExemptionStages.cs:28`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionAndMiscellaneousFeesExemptionStages.cs:47`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionAndMiscellaneousFeesExemptionStages.cs:44`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionAndMiscellaneousFeesExemptionStages.cs:80`。
- 必需學年度、學期、學校代碼及減免欄名；未見非 flat fallback。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/MoeTuitionAndMiscellaneousFeesExemptionStages.cs:123`。

歷史驗收：`src/cli/docs/school/report-migration/tuition-and-miscellaneous-fees-exemption/acceptance-2026-10-06.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校13 SirdDirectorAndSupervisorList

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdDirectorAndSupervisorListCommand.cs:60`、`src/cli/src/IPWeb.AccountingImport.Cli/School/SirdDirectorAndSupervisorListStages.cs:28`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/SirdDirectorAndSupervisorListStages.cs:47`、`src/cli/src/IPWeb.AccountingImport.Cli/School/SirdDirectorAndSupervisorListStages.cs:44`、`src/cli/src/IPWeb.AccountingImport.Cli/School/SirdDirectorAndSupervisorListStages.cs:80`。
- 固定十個必需欄名並驗證實體欄；日期值解析不是表頭猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/SirdDirectorAndSupervisorListStages.cs:124`。

歷史驗收：`src/cli/docs/school/report-migration/sird-director-and-supervisor-list/acceptance-2026-10-06.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校14 SirdOpenDataWebsiteList

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/SirdOpenDataWebsiteListCommand.cs:60`、`src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListStages.cs:28`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListStages.cs:50`、`src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListStages.cs:47`、`src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListStages.cs:83`。
- 明示六個必需欄，另允許採購案件公告網址2；排除其他未知欄。optional URL 是明示契約，不當作未證實原格式 fallback。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/SirdOpenDataWebsiteListStages.cs:127`。

歷史驗收：`src/cli/docs/school/report-migration/sird-opendata-website-list/http-report-acceptance-2026-10-06.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校15 ForeignLanguageTeacherAndStudent

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/ForeignLanguageTeacherAndStudentCommand.cs:60`、`src/cli/src/IPWeb.AccountingImport.Cli/School/ForeignLanguageTeacherAndStudentStages.cs:30`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/ForeignLanguageTeacherAndStudentStages.cs:49`、`src/cli/src/IPWeb.AccountingImport.Cli/School/ForeignLanguageTeacherAndStudentStages.cs:46`、`src/cli/src/IPWeb.AccountingImport.Cli/School/ForeignLanguageTeacherAndStudentStages.cs:84`。
- 明示多種學制欄名及技專可缺師資欄；依表頭分支處理 legacyDefaults。來源差異須搬到明示 mapping/flat 契約，已裁定維持的舊資料語意與 0 預設不可擅改。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/ForeignLanguageTeacherAndStudentStages.cs:129`。

歷史驗收：`src/cli/docs/school/report-migration/foreign-language-teacher-and-student/acceptance-2026-10-06.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校16 MemberOfTheBoardRelativesByBlood

判定：`PENDING_SHARED_MAPPING_MANIFEST_AND_FLAT_CONTRACT`；最新 SOP `MIGRATION_PENDING`。

- 命令要求 manifest；reader 僅接受專用 byte-copy manifest schema，核來源與產物 SHA、路徑並要求原件與產物逐 byte 相同；尚未接收共用 JSON mapping、config hash 與轉換後 flat 的來源契約。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/MemberOfTheBoardRelativesByBloodCommand.cs:60`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MemberOfTheBoardRelativesByBloodStages.cs:28`。
- 讀取首個實體列且要求 RowIndex=1；拒絕 merged cells 與公式。未見掃描猜表頭或原始多層表 fallback。一般以欄名讀值不屬猜測。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/MemberOfTheBoardRelativesByBloodStages.cs:47`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MemberOfTheBoardRelativesByBloodStages.cs:44`、`src/cli/src/IPWeb.AccountingImport.Cli/School/MemberOfTheBoardRelativesByBloodStages.cs:76`。
- 固定學年度/學校代碼/人數，允許三個明示 metadata 欄並拒未知欄；未見非 flat fallback。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/MemberOfTheBoardRelativesByBloodStages.cs:120`。

歷史驗收：`src/cli/docs/school/report-migration/member-of-the-board-relatives-by-blood/acceptance-2026-10-06.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。

## 校17 TeacherTeachingRatio

判定：`PENDING_REMOVE_RAW_AND_OPTIONAL_MANIFEST_PATHS`；最新 SOP `MIGRATION_PENDING`。

- generic projection 路徑核 config hash/schema/headers 並拒非 flat，已有可追溯前置驗收；但 manifest 仍 optional，且接受舊 byte-copy schema。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:49`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:62`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:68`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:96`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:112`。
- 未提供 generic manifest 時仍依序嘗試 flat、原始課程網路多列表頭與 fallback；原始路徑固定位置抽欄，違反最新僅接 normalized flat 要求。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:13`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:44`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:51`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:56`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:172`。
- 即使 generic 路徑，TryReadFlat 仍逐列掃描完整 headers；舊 fallback 選至少兩格非空列。HeaderMapBuilder 保留年度/學年度及學校代碼/統計處代碼等 aliases。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:143`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:146`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:223`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioHeaderMapBuilder.cs:11`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioHeaderMapBuilder.cs:13`。
- generic 實際表頭與 manifest 一致、來源列號還原 guard 是既有強項；不能因此推論整個 CLI 已移除舊入口。 證據：`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:125`、`src/cli/src/IPWeb.AccountingImport.Cli/School/TeacherTeachingRatioWorksheetReader.cs:128`、`src/cli/src/IPWeb.AccountingImport.Cli/CommandLine/TeacherTeachingRatioCommand.cs:26`。

歷史驗收：`src/cli/docs/school/report-migration/teacher-teaching-ratio/flatten-acceptance-2026-10-06.md`。保留歷史結果；修正新邊界後需要對應前置 → CLI → 隔離 SQL 驗收。
