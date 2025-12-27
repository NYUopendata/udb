using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExportExcel.Stage
{
    public static class SingleCheck
    {
        private static IPEntities IPContext = new IPEntities();
        private static WriteLog writeLog = new WriteLog();
        public static List<string> ReportList()
        {
            //匯出清單表冊
            List<string> ReportList = new List<string>()
            {
                "StatUniversityRegularTeacherYearRatio","SirdUniversityFullTeacherLvUpAndRate"

                //"SirdUniversityPaymentOfAcademic",

                //"SirdProlongedStudyStudent","SirdJointDualDegreeCase108","SirdJointDualDegreeStudent108","SirdJointDualTransnationalDegree108","SirdUniversityParticipation",

                //"SirdUniversityTeacherStudentRatio","SirdUniversityRegularTeacherYearRatio","SirdUniversityFullTeacherLvUpAndRate",  "SirdPatentAndAuthorizedCountRatio","SirdIntellectualPropertyUse","SirdRegularTeacherSurveyProjectFunds",

                //"SirdSchoolFeesChargesStandards","SirdTuitionTollCollege_New",  "SirdRequiredElectiveSubjectEarn",  "SirdGraduateEarn",   "SirdCoursesAndRatio",

                //"StatLibary", "StatLibaryBookInforMationFunding",  "StatSchoolBuildingsAndArea",  "SirdAssistancesForStudent",   "MoeTuitionsFeesWavier",  "SirdDirectorAndSupervisorList", "SirdIRWebsiteList",   "SirdSchoolEstablishForeighnLanguageTeaching"
                //"AccountingPrivateCashFlowsStatement",
                //"AccountingPrivateTuitionsFeesIncome",
                //"AccountingPrivateBalanceSheet",

                //"SirdUniversityOutsideTeacherAndRate_New",
                // "StatUniversitySuspendStudent_New",
                // "StatUniversityDropOutStudent_New",
                //  "StatDropOutStudent_New",
               
                 // "StatSuspendStudent_New",
                 //"StatOutlandStudent",
                 //"SirdTuitionTollCollege_New",
                
                 //"StatGraduateStudent",
                 //"StatUniversityGraduateStudent"

                 //"StatUniversityDropOutStudent",
                 //"StatUniversitySuspendStudent",           
                 //"StatSuspendStudent",
                 //"StatUniversityRegularTeacher"

                 //"SirdUniversityOutsideTeacherAndRate",
             
                //"StatDropOutStudent", //資料太龐大只能單匯
                //"StatForeignStudentGroupByIdentity"
            };

            //ReportList= SeccondReport();

            return ReportList;
        }


       
        public static List<string> SeccondReport()
        {
            List<string> ReportList = new List<string>()
            {
                //"SirdUniversityPaymentOfAcademic",

                "SirdProlongedStudyStudent","SirdJointDualDegreeCase108","SirdJointDualDegreeStudent108","SirdJointDualTransnationalDegree108","SirdUniversityParticipation",

                "SirdUniversityTeacherStudentRatio","SirdUniversityRegularTeacherYearRatio","SirdUniversityFullTeacherLvUpAndRate",  "SirdPatentAndAuthorizedCountRatio","SirdIntellectualPropertyUse","SirdRegularTeacherSurveyProjectFunds",
                  "StatUniversityRegularTeacherYearRatio",
                "SirdSchoolFeesChargesStandards","SirdTuitionTollCollege_New",  "SirdRequiredElectiveSubjectEarn",  "SirdGraduateEarn",   "SirdCoursesAndRatio",

                "StatLibary", "StatLibaryBookInforMationFunding",  "StatSchoolBuildingsAndArea",  "SirdAssistancesForStudent",   "MoeTuitionsFeesWavier",  "SirdDirectorAndSupervisorList", "SirdIRWebsiteList",   "SirdSchoolEstablishForeighnLanguageTeaching", 
            };
                return ReportList;
        }



        public static List<string> UniversityList()
        {
            var university_id = ConfigurationSettings.AppSettings["university_id"];
            var Universitylist = IPContext.SBRD_UNIVERSITY_MTL.Where(x => x.UNIVERSITY_STATE.Equals("Current")).ToList();

            //匯出單一學校
            List<string> Universitys = new List<string>();
            if (university_id != "")
            {
                Universitys.Add(university_id);            
            }
            else
            {
                var QueryUniversitys = Universitylist.Select(x => x.STAT_UNIVERSITY_ID).ToList();
                //foreach (var item in Universitys)
                //    writeLog.Log(item);
                Universitys = QueryUniversitys;
            }

            return Universitys;
        }
    }
}
