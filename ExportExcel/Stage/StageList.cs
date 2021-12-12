using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExportExcel.Stage
{
    public static class StageList
    {
       public static List<string> FirstStage=> FirstStage110List();
        public static List<string> FirstStagePublicReport => FirstStagePublicReportList();
        public static List<string> FirstStagePrivateReport => FirstStagePrivateReportList();


       private static List<string> FirstStage110List()
        {
            List<string> ReportList = new List<string>() {
             //學生
            "StatStudent",
            "StatUniversityStudent",
            "StatGraduateStudent" ,
            "StatUniversityGraduateStudent",
            "SirdCollegeGrandPeople",
            "StatOutlandStudent",
            "StatForeignStudent",
            "StatStudentOverseasHK",
            "StatStudentChina",
            "StatForeignGraduateStudent108",
            "StatUniversityForeignGraduateStudent108",
            "StatForeignStudentGroupByIdentity",
            "SirdContinuingEducationAndExchangeStudent108",
            "SirdStudySituationInterscholastic",
            "SirdStudySituationMinor",
            "SirdStudySituationDoubleMajor",
            "StatDepartmentRegistrationRate",
            "StatSystemRegistrationRate",
            "StatUniversityRegistrationRate",
            "StatSuspendStudent",
            "StatUniversitySuspendStudent",
            "StatDropOutStudent",
            "StatUniversityDropOutStudent",
            "StudbUniversityStudentSchoolAttendanceRate",
            "SirdGraudatedMasterAndDoctorateThesis", //2020 新表
            "SirdUniversityGraudatedMasterAndDoctorateThesis", //2020 新表


            //教職
            "StatRegularTeacher",
            "StatUniversityRegularTeacher",
            "StatPartTimeTeacher",
            "StatUniversityPartTimeTeacher",
            "StatForeignTeacher",
            "StatForeignTeacherUniversity",
            "SirdRegularTeacherClassHour",
            "SirdUniversityRegularTeacherClassHour",
            "SirdEmplotmentCounselor",
            "MoePrivateUniversityInsideRegularTeacherPayAndRate",
            "MoeUniversityOutsideRegularTeacherPayAndRate",
            "SirdUniversityOutsideTeacherAndRate",
            "SirdUniversityUnqualifiedAcadDirector",

            //"StatUniversityRegularTeacherPreparedByAge",
            //"StatUniversityRegularTeacherPreparedByTotal",
            //"StatUniversityRegularTeacherPreparedByDegree",
            //"StatUniversityPartTimeTeacherHourlyFee",

            //研究
            "SirdIndustryCooperativeResearchProjectRatio",
            "SirdIndustryCooperativeResearchProject",

            //財務
            "AccountingCashFlowsStatement",
            "AccountingTuitionsFeesIncome",
            "AccountingBalanceSheet",
            "AccountingPrivateCashFlowsStatement",
            "AccountingPrivateTuitionsFeesIncome",
            "AccountingPrivateBalanceSheet",

            //校務
            "StatStudentDormitory",
            "StatAccommodationStatus",
            "SirdAssistancesForStudentResource",

            };

            return ReportList;
        }
       public static List<string> FirstStagePublicReportList()
        {
            var ReportList = FirstStage;
            ReportList.Remove("MoePrivateUniversityInsideRegularTeacherPayAndRate");
            ReportList.Remove("AccountingPrivateCashFlowsStatement");
            ReportList.Remove("AccountingPrivateTuitionsFeesIncome");
            ReportList.Remove("AccountingPrivateBalanceSheet");
            return ReportList;
        }

        private static List<string> FirstStagePrivateReportList()
        {
            var ReportList = FirstStage;
            ReportList.Remove("AccountingCashFlowsStatement");
            ReportList.Remove("AccountingTuitionsFeesIncome");
            ReportList.Remove("AccountingBalanceSheet");
            return ReportList;
        }
    }
}
