using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Infrastructure.File.Interface;
using Infrastructure.FileReader;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenInfoUnitTest.Infrastructure;

namespace OpenInfoIntegrationTest
{
    [TestClass]
    public class StudentUnitTest
    {
        private string SystemName { get; set; }
        private readonly ISirdCollegeGrandPeople _sirdCollegeGrand;
        private readonly SirdCollegeGrandPeopleDefinitionCollection _sirdCollegeGrandPeopleDefinitionCollection;
        private readonly IReportDisplayFormService _reportDisplayFormService;

        public StudentUnitTest()
        {
            new Initial().VirtualContext();
            ISirdCollegeGrandPeople _sirdCollegeGrand = new SirdCollegeGrandPeople();
            _sirdCollegeGrandPeopleDefinitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();
            _reportDisplayFormService = new ReportDisplayFormService();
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

            //Act
            var Actual = new SirdCollegeGrandPeopleService(
                _sirdCollegeGrand,
                _reportDisplayFormService,
                _sirdCollegeGrandPeopleDefinitionCollection)
                .GetAll()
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
            var Actual = new SirdCollegeGrandPeopleService(
                _sirdCollegeGrand,
                _reportDisplayFormService,
                _sirdCollegeGrandPeopleDefinitionCollection)
                .ExportSheetHeader("", true);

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
            var Actual = new SirdCollegeGrandPeopleService(
                _sirdCollegeGrand,
                _reportDisplayFormService,
                _sirdCollegeGrandPeopleDefinitionCollection)
                .ExportSheetColumn(true);

            //Assert
            for (int i = 0; i < checkdata.Count(); i++)
                Assert.AreEqual(checkdata[i], Actual[i]);
        }

        [TestMethod]
        [DataRow(new int[] { 0, 0, 0, 0, 0, 0, 149911, 69142, 80769, 412, 131, 281, 212, 74, 138 })]
        public void StatGraduateStudentReaderCsv(int[] countArray)
        {
            IReportReader report = new ReportReader();

            string filePath = @"C:\01_Code\IP_Web.Git\OpenInfoUnitTest\FileDirectory\";
            filePath = Path.Combine(filePath + "Stu2-1.csv");
            string[] sourceHeader = File
                .ReadAllLines(filePath)
                .First()
                .Split(',');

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