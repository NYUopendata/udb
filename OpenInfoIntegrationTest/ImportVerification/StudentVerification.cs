using System;
using System.Collections.Generic;
using System.Linq;
using Infrastructure.File.Interface;
using Infrastructure.FileReader;
using IP_Web.DataAccess.Heip;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenInfoIntegrationTest.ImportVerification.ViewModel;

namespace OpenInfoIntegrationTest
{
    [TestClass]
    public class StudentVerification
    {
        private HEIPEntities HeipDb = new HEIPEntities();
        /// <summary>
        /// 學2-1.畢業生-以「系(所)」統計 技專
        /// </summary>
        /// <returns></returns>
        public List<ImportStatGraduateStudentViewModel> StatGraduateStudentImportData()
        {
            IReportReader report = new ReportReader();
            string sql = @"SELECT RM.YEAR,RM.SEMESTER,DATA.STATUS,GENDER ,SUM(COUNT) AS COUNT 
            FROM STAT_STUDENT_STATISTICS DATA
            LEFT JOIN SYS_RPT_MST RM ON DATA.RPT_MST_KEY=RM.RPT_MST_KEY
            WHERE DATA.ACTIVE='N' AND DATA_SOURCE='TVEDB' AND STATUS IN ('Graduate','MinorGraduate','DoubleMajorGraduate')
            GROUP BY RM.YEAR,RM.SEMESTER,DATA.STATUS,GENDER 
            ORDER BY  DATA.STATUS,GENDER desc";
            var result = HeipDb.Database.SqlQuery<ImportStatGraduateStudentViewModel>(sql).ToList();

            return result;
        }

        [TestMethod]
        //[DynamicData(nameof(StatGraduateStudentImportData))]
        public void StatGraduateStudentImportDataCheck()
        {
            IReportReader report = new ReportReader();
            string file = "TVEDB_Stu2-1.csv";
            string filePath = @"C:\01_Code\IP_Web.Git\OpenInfoIntegrationTest\FileDirectory\" + file;
            var selectHeader = new string[] {
                "畢業生數-男","畢業生數-女",
                "畢業生取得輔系資格人數-男","畢業生取得輔系資格人數-女",
                "畢業生取得雙主修資格人數-男","畢業生取得雙主修資格人數-女"
                };
            var ColumnsCountList = report.GetColumnSum(selectHeader, filePath);

            int GradeMale = StatGraduateStudentImportData()
                .Where(x => x.Status.Equals("Graduate") && x.Gender.Equals("Male")).Select(x => x.Count).FirstOrDefault();
            int GradeFemale = StatGraduateStudentImportData()
                .Where(x => x.Status.Equals("Graduate") && x.Gender.Equals("Female")).Select(x => x.Count).FirstOrDefault();
            int MinorGraduateMale = StatGraduateStudentImportData()
                .Where(x => x.Status.Equals("MinorGraduate") && x.Gender.Equals("Male")).Select(x => x.Count).FirstOrDefault();
            int MinorGraduateFemale = StatGraduateStudentImportData()
                .Where(x => x.Status.Equals("MinorGraduate") && x.Gender.Equals("Female")).Select(x => x.Count).FirstOrDefault();
            int DoubleMajorGraduateMale = StatGraduateStudentImportData()
                .Where(x => x.Status.Equals("DoubleMajorGraduate") && x.Gender.Equals("Male")).Select(x => x.Count).FirstOrDefault();
            int DoubleMajorGraduateFemale = StatGraduateStudentImportData()
                .Where(x => x.Status.Equals("DoubleMajorGraduate") && x.Gender.Equals("Female")).Select(x => x.Count).FirstOrDefault();
            
           // int sourceGradeMale= ColumnsCountList.Where(x => x.ColumnName.Equals("Graduate") && x..Equals("Male")).Select(x => x.Count).FirstOrDefault();

            Assert.AreEqual(GradeMale, ColumnsCountList[0].ColumnCount);
            Assert.AreEqual(GradeFemale, ColumnsCountList[1].ColumnCount);
            Assert.AreEqual(MinorGraduateMale, ColumnsCountList[2].ColumnCount);
            Assert.AreEqual(MinorGraduateFemale, ColumnsCountList[3].ColumnCount);
            Assert.AreEqual(DoubleMajorGraduateMale, ColumnsCountList[4].ColumnCount);
            Assert.AreEqual(DoubleMajorGraduateFemale, ColumnsCountList[5].ColumnCount);
        }

      
        /// <summary>
        /// 學3-7.境外學位生數(依身份類別呈現)- 以「校(含學制班別)」統計 高教
        /// </summary>
        /// <returns></returns>        
        public List<ImportStatForeignStudentGroupByIdentityViewModel> StatForeignStudentGroupByIdentityImportData()
        {
            IReportReader report = new ReportReader();
            string sql = @"select ADMISSION,GENDER,sum(COUNT)as COUNT from STAT_FOREIGN_STUDENT_STATISTICS data
LEFT JOIN SYS_RPT_MST RM ON DATA.RPT_MST_KEY=RM.RPT_MST_KEY
where data.ACTIVE='N' AND DATA_SOURCE='HEDB' and GRADE ='-' and ADMISSION='-'
group by ADMISSION,GENDER
";
            var result = HeipDb.Database.SqlQuery<ImportStatForeignStudentGroupByIdentityViewModel>(sql).ToList();

            return result;
        }

        [TestMethod]
        public void StatForeignStudentGroupByIdentityImportDataCheck()
        {
            IReportReader report = new ReportReader();
            string file = "HEDB_Stu3-7.csv";
            string filePath = @"C:\01_Code\IP_Web.Git\OpenInfoIntegrationTest\FileDirectory\" + file;
            var selectHeader = new string[] {
                "男","女"               
                };
            var ColumnsCountList = report.GetColumnSum(selectHeader, filePath);

            int Male = StatForeignStudentGroupByIdentityImportData()
                .Where(x => x.GENDER.Equals("Male")).Select(x => x.Count).FirstOrDefault();
            int Female = StatForeignStudentGroupByIdentityImportData()
                .Where(x => x.GENDER.Equals("Female")).Select(x => x.Count).FirstOrDefault();
      
            Assert.AreEqual(Male, ColumnsCountList[0].ColumnCount);
            Assert.AreEqual(Female, ColumnsCountList[1].ColumnCount);       
        }

    }
}
