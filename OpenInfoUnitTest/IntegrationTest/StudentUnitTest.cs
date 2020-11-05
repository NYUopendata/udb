using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Web;
using Infrastructure.File.Interface;
using Infrastructure.FileReader;
using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using IP_Web.Domain.Repository.Interface;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenData.Controllers.Report.Student;
using OpenInfoUnitTest.Infrastructure;


namespace Integration.OpenInfoUnitTest
{
    [TestClass]
    public class StudentUnitTest
    {
        private HEIPEntities HeipDb = new HEIPEntities();
        private string SystemName { get; set; }

        public StudentUnitTest()
        {
            new Initial().VirtualContext();
            //new Initial().Service();     
        }

        /// <summary>
        /// 學制檢查
        /// </summary>
        [TestMethod]
        public void SirdCollegeGrandPeopleCheckSystem()
        {
            //學2-3. 畢業授予學位之中英文名稱及人數表-以「系(所)」統計(每年10月)
            //Arrang            
            SystemName = "二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專";
            string[] checkSystem = SystemName.Split('、');
            ISirdCollegeGrandPeople sirdCollegeGrand = new SirdCollegeGrandPeople();
            SirdCollegeGrandPeopleDefinitionCollection sirdCollegeGrandPeopleDefinitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();

            var temp = new SirdCollegeGrandPeopleService(sirdCollegeGrand, sirdCollegeGrandPeopleDefinitionCollection).GetAll();
            //Act
            var Actual = new SirdCollegeGrandPeopleService(sirdCollegeGrand, sirdCollegeGrandPeopleDefinitionCollection).GetAll()
               .Any(x => !checkSystem.Contains(x.SYSTEM_NAME));
            //Assert
            Assert.IsFalse(Actual);

        }

        /// <summary>
        /// 匯出表頭檢查
        /// </summary>
        /// <param name="checktheader"></param>
        [TestMethod]
        [DataRow(new string[]{"","學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","學院名稱","系所代碼","系所名稱","學制班別",
                "學籍分組",
                "畢業授予學位-中文名稱","畢業授予學位-英文名稱-全稱","畢業授予學位-英文名稱-簡稱",
                "畢業總人數-小計",  "畢業總人數-男",  "畢業總人數-女"})]
        public void SirdCollegeGrandPeopleCheckExportHearder(string[] checkdata)
        {
            //Arrang  
            ISirdCollegeGrandPeople sirdCollegeGrand = new SirdCollegeGrandPeople();
            SirdCollegeGrandPeopleDefinitionCollection sirdCollegeGrandPeopleDefinitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();

            //Act
            var Actual = new SirdCollegeGrandPeopleService(sirdCollegeGrand, sirdCollegeGrandPeopleDefinitionCollection).ExportSheetHeader("",true);

            //Assert       
            for (int i = 0; i < checkdata.Count(); i++)
                Assert.AreEqual(checkdata[i], Actual[i]);
        }

        [TestMethod]
        [DataRow(new string[]{"YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","COLLEGE_NAME","ISCED_ID","ISCED_NAME","SYSTEM_NAME",
                "DEPARTMENT_GROUP","DEGREE_CHINESE_NAME","DEGREE_ENGLISH_NAME","DEGREE_ENGLISH_SHORT_NAME","GRADUATION_TOTAL_COUNT","GRADUATION_MALE_COUNT","GRADUATION_FEMALE_COUNT"})]
        public void SirdCollegeGrandPeopleCheckExportColumn(string[] checkdata)
        {
            //Arrang  
            ISirdCollegeGrandPeople sirdCollegeGrand = new SirdCollegeGrandPeople();
            SirdCollegeGrandPeopleDefinitionCollection sirdCollegeGrandPeopleDefinitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();

            //Act
            var Actual = new SirdCollegeGrandPeopleService(sirdCollegeGrand, sirdCollegeGrandPeopleDefinitionCollection).ExportSheetColumn(true);

            //Assert       
            for (int i = 0; i < checkdata.Count(); i++)
                Assert.AreEqual(checkdata[i], Actual[i]);
        }

        public class StatGraduateStudentViewModel
        {
            public int Year { get; set; }
            public int Semester { get; set; }
            public string Status{ get; set; }
            public string Gender { get; set; }
            public int Count { get; set; }
        }

        public List<StatGraduateStudentViewModel> StatGraduateStudentReaderDBCount()
        {
            IReportReader report = new ReportReader();
            string sql = @"SELECT RM.YEAR,RM.SEMESTER,DATA.STATUS,GENDER ,SUM(COUNT) AS COUNT 
            FROM STAT_STUDENT_STATISTICS DATA
            LEFT JOIN SYS_RPT_MST RM ON DATA.RPT_MST_KEY=RM.RPT_MST_KEY
            WHERE DATA.ACTIVE='N' AND DATA_SOURCE='HEDB' AND STATUS IN ('Graduate','MinorGraduate','DoubleMajorGraduate')
            GROUP BY RM.YEAR,RM.SEMESTER,DATA.STATUS,GENDER 
            ORDER BY  DATA.STATUS,GENDER desc";    

            var result = HeipDb.Database.SqlQuery<StatGraduateStudentViewModel>(sql).ToList();

            return result;
        }

        [TestMethod]
        //[DynamicData(nameof(StatGraduateStudentReaderDBCount))]
        public void StatGraduateStudentCheck()
        {
            IReportReader report = new ReportReader();
            string file = "Stu2-1.csv";
            string filePath = @"C:\01_Code\IP_Web.Git\OpenInfoUnitTest\FileDirectory\"+ file; 
            var selectHeader = new string[] {
                "畢業生數-男","畢業生數-女",
                "畢業生取得輔系資格人數-男","畢業生取得輔系資格人數-女",
                "畢業生取得雙主修資格人數-男","畢業生取得雙主修資格人數-女"
                };
            var ColumnsCountList = report.GetColumnSum(selectHeader, filePath);

            int GradeMale= StatGraduateStudentReaderDBCount()
                .Where(x => x.Status.Equals("Graduate")&&x.Gender.Equals("Male")).Select(x => x.Count).FirstOrDefault();
            int GradeFemale = StatGraduateStudentReaderDBCount()
                .Where(x => x.Status.Equals("Graduate") && x.Gender.Equals("Female")).Select(x => x.Count).FirstOrDefault();
            int MinorGraduateMale = StatGraduateStudentReaderDBCount()
                .Where(x => x.Status.Equals("MinorGraduate") && x.Gender.Equals("Male")).Select(x => x.Count).FirstOrDefault();
            int MinorGraduateFemale = StatGraduateStudentReaderDBCount()
                .Where(x => x.Status.Equals("MinorGraduate") && x.Gender.Equals("Female")).Select(x => x.Count).FirstOrDefault();
            int DoubleMajorGraduateMale = StatGraduateStudentReaderDBCount()
                .Where(x => x.Status.Equals("MinorGraduate") && x.Gender.Equals("Male")).Select(x => x.Count).FirstOrDefault();
            int DoubleMajorGraduateFemale = StatGraduateStudentReaderDBCount()
                .Where(x => x.Status.Equals("MinorGraduate") && x.Gender.Equals("Female")).Select(x => x.Count).FirstOrDefault();


            Assert.AreEqual(GradeMale, ColumnsCountList[0].ColumnCount);
            Assert.AreEqual(GradeFemale, ColumnsCountList[1].ColumnCount);
            Assert.AreEqual(MinorGraduateFemale, ColumnsCountList[2].ColumnCount);
            Assert.AreEqual(MinorGraduateMale, ColumnsCountList[3].ColumnCount);
            Assert.AreEqual(DoubleMajorGraduateMale, ColumnsCountList[4].ColumnCount);
            Assert.AreEqual(DoubleMajorGraduateFemale, ColumnsCountList[5].ColumnCount);

        }



        [TestMethod]
        [DataRow(new int[] { 0, 0, 0, 0, 0, 0, 149911,69142,80769,412,131,281,212,74,138})]
        //[DynamicData(nameof(StatGraduateStudentReaderDBCount))]
        public void StatGraduateStudentReaderCsv(int[] countArray)
        {       
            IReportReader report = new ReportReader();          

            string filePath = @"C:\01_Code\IP_Web.Git\OpenInfoUnitTest\FileDirectory\";
            filePath = Path.Combine(filePath + "Stu2-1.csv");
            string[] sourceHeader = File.ReadAllLines(filePath).First().Split(',');

            var data = File.ReadAllLines(filePath).Skip(1).Select(row => Regex.Split(row, ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)"));
            var selectHeader = new string[] { 
                "畢業生數-男","畢業生數-女",
                "畢業生取得輔系資格人數-男","畢業生取得輔系資格人數-女",
                "畢業生取得雙主修資格人數-男","畢業生取得雙主修資格人數-女"
                };

            var ColumnsCountList = report.GetColumnSum(selectHeader, filePath);


            foreach (var selectColumn in selectHeader)
            {
                var headerArrayNumber = Array.IndexOf(sourceHeader, selectColumn);
                var sumColumn = 0;
                if (headerArrayNumber != -1)
                {
                    foreach (var item in data)
                    {
                        sumColumn += Convert.ToInt32(item[headerArrayNumber]);
                    }
                }
                Assert.AreEqual(countArray[headerArrayNumber], sumColumn);
                // Console.WriteLine(string.Format("{0}(sum)：{1}", selectColumn, sumColumn));
            }

         
        }

    }
    
}
