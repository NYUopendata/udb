# JSON Files Comparison Analysis

## Database Status Summary

From the database query, here are the `DISPLAY_ON_OPENDATA` status counts:
- NULL: 164
- close: 1 
- **Current: 118**
- HISTORY: 41
- Temp: 24
- **test: 4**

## REPORT_IDs in test/Current status (from database)

### Current (118 reports)
- AccountingBalanceSheet
- AccountingCashFlowsStatement
- AccountingFinanceUrl
- AccountingPrivateBalanceOfPayments
- AccountingPrivateBalanceSheet
- AccountingPrivateCapitalExpenditures
- AccountingPrivateCashFlowsStatement
- AccountingPrivateCurrentExpenditure
- AccountingPrivateFinanceRatioAndMonitoringIndicator
- AccountingPrivateFinanceUrl
- AccountingPrivateFinancialStatusFollowUp
- AccountingPrivateIncome
- AccountingPrivateTuitionsFeesIncome
- AccountingPublicFinanceRatio
- AccountingPublicFinancialStatusFollowUp
- AccountingTuitionsFeesIncome
- InstitutionalEvaluationCycle1
- InstitutionalEvaluationCycle2
- InstitutionalEvaluationCycle3
- InstitutionalEvaluationCycleTech1
- InstitutionalEvaluationCycleTech2
- MoePrivateUniversityInsideRegularTeacherPayAndRate
- MoeTuitionsFeesWavier
- MoeUniversityOutsideRegularTeacherPayAndRate
- SirdActualTeachingMoreThanBasicTeachHours
- SirdAssistancesForStudent
- SirdAssistancesForStudentResource
- SirdCollegeGrandPeople
- SirdContinuingEducationAndExchangeStudent108
- SirdCoursesAndRatio
- SirdDerivatives
- SirdDirectorAndSupervisorList
- SirdEmplotmentCounselor
- SirdGraduateEarn
- SirdGraudatedMasterAndDoctorateThesis
- SirdIndustryCooperativeResearchProject
- SirdIndustryCooperativeResearchProjectRatio
- SirdIntellectualPropertyUse
- SirdInternshipRightsProtection
- SirdInternshipSituation
- SirdIRWebsiteList
- SirdJointDualDegreeCase108
- SirdJointDualDegreeStudent108
- SirdJointDualTransnationalDegree108
- SirdMemberOfTheBoardRelativesByBlood
- SirdPatentAndAuthorizedCountRatio
- SirdPrivateUniversityBackPay
- SirdProlongedStudyStudent
- SirdReduceTeachingHours
- SirdRegularAdjunctTeacherRatio
- SirdRegularTeacherClassHour
- SirdRegularTeacherSurveyProjectFunds
- SirdRequiredElectiveSubjectEarn
- SirdSchoolEstablishForeighnLanguageTeaching
- SirdSchoolFeesChargesStandards
- SirdSpinOutAndCooperativeEmployees
- SirdStudySituationDoubleMajor
- SirdStudySituationInterscholastic
- SirdStudySituationMinor
- SirdTuitionTollCollege
- SirdTuitionTollCollege_New
- SirdUniversityActualTeachingMoreThanBasicTeachHours
- SirdUniversityAdjunctAssistant
- SirdUniversityAdjunctAssistantPaymentAmount
- SirdUniversityBasicTeachHours
- SirdUniversityFullTeacherLvUpAndRate
- SirdUniversityGraudatedMasterAndDoctorateThesis
- SirdUniversityOutsideTeacherAndRate
- SirdUniversityOutsideTeacherAndRate_New
- SirdUniversityParticipation
- SirdUniversityPartTimeStipendSituation
- SirdUniversityPartTimeTeacherEmploymentSituation
- SirdUniversityPartTimeTeacherNotRehireReasons
- SirdUniversityPaymentOfAcademic
- SirdUniversityReduceTeachingHours
- SirdUniversityRegularTeacherClassHour
- SirdUniversityRetirePrivateSchool
- SirdUniversityUnqualifiedAcadDirector
- StatAccommodationStatus
- StatDepartmentRegistrationRate
- StatDropOutStudent
- StatDropOutStudent_New
- StatForeignGraduateStudent108
- StatForeignStudent
- StatForeignStudentGroupByIdentity
- StatForeignTeacher
- StatForeignTeacherUniversity
- StatGraduateStudent
- StatLibary
- StatLibaryBookInforMationFunding
- StatOutlandStudent
- StatPartTimeTeacher
- StatRegularTeacher
- StatSchoolBuildingsAndArea
- StatStudent
- StatStudentChina
- StatStudentDormitory
- StatStudentOverseasHK
- StatSuspendStudent
- StatSuspendStudent_New
- StatSystemRegistrationRate
- StatUniversityDropOutStudent
- StatUniversityDropOutStudent_New
- StatUniversityForeignGraduateStudent108
- StatUniversityGraduateStudent
- StatUniversityPartTimeTeacher
- StatUniversityPartTimeTeacherHourlyFee
- StatUniversityRegistrationRate
- StatUniversityRegularTeacher
- StatUniversityRegularTeacherPreparedByAge
- StatUniversityRegularTeacherPreparedByDegree
- StatUniversityRegularTeacherPreparedByTotal
- StatUniversityRegularTeacherYearRatio
- StatUniversityStudent
- StatUniversitySuspendStudent
- StatUniversitySuspendStudent_New
- StatUniversityTeacherStudentRatio
- StudbUniversityStudentSchoolAttendanceRate

### Test (4 reports)
- SirdFullTeacherArrears
- SirdUniversityOutsideTechnicianPayAndRate
- StudbChineseDegreeDropOutStatus
- StudbChineseDegreeSuspensionStatus

## Total in test/Current: 122 reports

## JSON Files that exist in file system (122 files)

All the JSON files listed above exist in the file system.

## JSON Files that should be DELETED (Not in test or Current)

Based on comparing the file system with the database, here are the JSON files that exist in the file system but are NOT marked as "test" or "Current" in the database:

### Files to DELETE:
- **SirdFreshmanSource.json** - Not found in test/Current list
- **SirdJointDualDegreeCase.json** - Not found in test/Current list (note: SirdJointDualDegreeCase108.json is in Current)
- **SirdJointDualDegreeStudent.json** - Not found in test/Current list (note: SirdJointDualDegreeStudent108.json is in Current)  
- **SirdJointDualTransnationalDegree.json** - Not found in test/Current list (note: SirdJointDualTransnationalDegree108.json is in Current)
- **SirdParticipation.json** - Not found in test/Current list (note: SirdUniversityParticipation.json is in Current)
- **SirdStudentOutsideSchoolTraining.json** - Not found in test/Current list
- **SirdUniversityAdjunctTeacherAppointedReasons.json** - Not found in test/Current list
- **SirdUniversityAdjunctTeacherNotRenewingReasons.json** - Not found in test/Current list
- **SirdUniversityNonRegularOutsideTeacherAndRate.json** - Not found in test/Current list
- **SirdUniversityNotReEmploymentReason.json** - Not found in test/Current list
- **SirdUniversityResearchBonusesAndTeacherSalaries.json** - Not found in test/Current list
- **StatForeignGraduateStudent.json** - Not found in test/Current list (note: StatForeignGraduateStudent108.json is in Current)
- **StatUniversityForeignGraduateStudent.json** - Not found in test/Current list (note: StatUniversityForeignGraduateStudent108.json is in Current)

## Summary

**Total files to delete: 13**

These 13 JSON files exist in the file system but their corresponding REPORT_IDs are not marked as "test" or "Current" in the `SBR_REPORT_DISPLAY` table, so they should be deleted according to your requirements.