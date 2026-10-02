# 學生 stage 審查板

26 pipeline／182 bindings；Role／Helper已完成26，尚待0。Effect宣告已全核；下面Role／Helper是本轮重審狀態，與既有CLI_DONE來源遷移狀態分開。

| Pipeline | Effect | Role／helper本輪 | 驗收／批次歷史 |
|---|---|---|---|
| MoePartTimeStudentAssistantAvgSalary | PASS | PASS：來源粒度／Shape／private parser／完整驗收及final review | 六來源兩輪DB588／1470／40608；commit97897847b；下一SIRD |
| MoePartTimeStudentAssistantImplementation | PASS | PASS：來源粒度／Shape／private parser／完整驗收及final review | 六來源兩輪DB588／1470／40608；commit97897847b；下一SIRD |
| MoePartTimeStudentAssistant | PASS | PASS：來源粒度／Shape／private parser／完整驗收及final review | 六來源兩輪DB588／1470／40608；commit97897847b；下一SIRD |
| SirdAssistancesForStudent | PASS | PASS：Rules期間／原Shape與query／checked序號／全驗收finalreview | 同303源two-run1212全16欄／7actualnegative；commit261525888；下一住宿 |
| SirdCollegeGrandPeopleStatisticsAndDegreeInfo | PASS | PASS：合法1:1／三name NFKC／private parser／QueryDTO／完整驗收及finalreview | two-run DB6872／17648／18202全欄與rollback；commit9c28cd398 |
| SirdContinuingEducationAndExchangeStudentsStatistics | PASS | PASS：原來源粒度／Shape、private parser／QueryDTO、schema及全驗收finalreview | two-run448312全欄／16negative完整回滾；commitf10f9a836；下一registration |
| SirdDelayGraduationStatistics | PASS | PASS：原來源粒度／Shape、private parser／QueryDTO、schema及全驗收finalreview | two-run448312全欄／16negative完整回滾；commitf10f9a836；下一registration |
| SirdGraudatedMasterAndDoctorateThesis | PASS | PASS：Rules13metrics／Shape1+13／private parser／QueryDTO／完整驗收及final review | two-run主9232／明細120016／SEQ129248；actual第二Bulk共同回滾；commit2efed104a |
| SirdInternationalUniversityCooperation | PASS | PASS：來源粒度／Shape4／private parser／QueryDTO／完整驗收及finalreview | two-run DB6872／17648／18202全欄與rollback；commit9c28cd398 |
| SirdJointDualDegreeStudentsStatistics | PASS | PASS：原來源粒度／Shape、private parser／QueryDTO、schema及全驗收finalreview | two-run448312全欄／16negative完整回滾；commitf10f9a836；下一registration |
| SirdParticipationStatistics | PASS | PASS：來源粒度／Shape4／private parser／QueryDTO／完整驗收及finalreview | two-run DB6872／17648／18202全欄與rollback；commit9c28cd398 |
| SirdStudySituationStatistics | PASS | PASS：原來源粒度／Shape、private parser／QueryDTO、schema及全驗收finalreview | two-run448312全欄／16negative完整回滾；commitf10f9a836；下一registration |
| StatAccommodationStatus | PASS | PASS：Rules期間／Shape百分比容量／Prepare技術／checked序號／全驗收finalreview | 同329源two-run658全21欄／8actualnegative；commit8ca4b59f6；下一境外生 |
| StatDepartmentRegistrationRateStatistics | PASS | PASS：合法1:1／private parser／QueryDTO／容量及PK／完整驗收finalreview | two-run17742全欄／9negative rollback；commit39b829983；下一助學 |
| StatDropOutStudentStatistics | PASS | PASS：角色／helper／query／完整驗收及finalreview | two-run DB 1091792／全欄／secondBulk rollback；commit 097a2ca1a；下一MOE三份 |
| StatForeignStudentStatistics | PASS | PASS：private sourceparser／Shape15-8-10與容量／Prepare技術／原TOP1／checked序號／全驗收finalreview | 同45378源two-run977532全25欄／8actualnegative；commitd4264e80c；下一STUDB退學 |
| StatStudentRetentionRateStatistics | PASS | PASS：角色／helper／query／完整驗收及finalreview | source147→301／DB602／17欄／rollback；commit 19881dafe；下一STAT休退學 |
| StatStudentStatistics | PASS | PASS：contract1.2.2，Shape2／6／privateparser／QueryDTO／PK及schema修正 | 完整SOP與finalreview PASS；commit e0e051437 |
| StatSuspendStudentStatistics | PASS | PASS：角色／helper／query／完整驗收及finalreview | two-run DB 696184／全欄／secondBulk rollback；commit 097a2ca1a；下一MOE三份 |
| StatSystemRegistrationRateStatistics | PASS | PASS：合法1:1／private parser／QueryDTO／容量及PK／完整驗收finalreview | two-run17742全欄／9negative rollback；commit39b829983；下一助學 |
| StatUniversityRegistrationRateStatistics | PASS | PASS：合法1:1／private parser／QueryDTO／容量及PK／完整驗收finalreview | two-run17742全欄／9negative rollback；commit39b829983；下一助學 |
| StudbDropout | PASS | PASS：Rules year／Shape真1:1八counts與12字容量／原sharedHEIP／checked序號／全驗收finalreview | 同633源two-run1266全17欄／7actualnegative；commita6377a653；下一在學生統計 |
| StudbStudentStatistics | PASS | PASS：Rules sourceheaders／Shape fixedcodes+8rows/caps／原numeric/readonlyschool／checked序號／全驗收finalreview | 同147源two-run2352全13欄／7actualnegative；commit022ff3481；下一休學 |
| StudbSuspension | PASS | PASS：Rules year／Shape真1:1八counts/caps／原sharedHEIP／checked序號／全驗收finalreview | 同631源two-run1262全17欄／7actualnegative；commit2f2e44c73；本輪全部結案 |
| StudentInternshipInstitution | PASS | PASS：來源具名metrics／Shape flat ParentIndex／private parser／QueryDTO／完整驗收及finalreview | two-run五DB13362／106896／5922／59220／29610；actual第二第三Bulk共同rollback；commitb79782099 |
| StudentInternshipSituation | PASS | PASS：來源具名metrics／Shape flat ParentIndex／private parser／QueryDTO／完整驗收及finalreview | two-run五DB13362／106896／5922／59220／29610；actual第二第三Bulk共同rollback；commitb79782099 |
