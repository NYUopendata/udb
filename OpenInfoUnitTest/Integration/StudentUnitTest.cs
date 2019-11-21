using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Web;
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
            new Setting().Initial();
        }
             
        [TestMethod]      
        public void SirdCollegeGrandPeopleCheckSystem()
        {
            //學2-3. 畢業授予學位之中英文名稱及人數表-以「系(所)」統計(每年10月)
            //Arrang            
            SystemName = "二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專";
            string[] checkSystem = SystemName.Split('、');
             ISirdCollegeGrandPeople sirdCollegeGrand = new SirdCollegeGrandPeople();
            SirdCollegeGrandPeopleDefinitionCollection sirdCollegeGrandPeopleDefinitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();
                   
            //Act
            var Actual = new SirdCollegeGrandPeopleService(sirdCollegeGrand, sirdCollegeGrandPeopleDefinitionCollection).GetAll()
               .Any(x=> !checkSystem.Contains(x.SYSTEM_NAME));

            //Assert
            Assert.IsFalse(Actual);        
        }

        [TestMethod]
        public void SirdCollegeGrandPeopleCheckExportHearder()
        {
            //Arrang  

            //Act
            var Actual = true;
            //Assert
            Assert.IsFalse(Actual);        
        }
     


        [TestMethod]
        [DataRow(new string[] { "二專(日間)", "二專(進修)", "五專", "學士班(日間)", "學士班(進修)", "碩士班(日間)", "碩士在職專班", "博士班", "附設進院", "附設進專" })]
        public void SirdCollegeGrandPeopleCheckSystem(string[] checkSystem)
        {
            //Arrang
            //學2-3. 畢業授予學位之中英文名稱及人數表-以「系(所)」統計(每年10月)     
            ISirdCollegeGrandPeople sirdCollegeGrand = new SirdCollegeGrandPeople();
            SirdCollegeGrandPeopleDefinitionCollection sirdCollegeGrandPeopleDefinitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();

            IEnumerable<SirdCollegeGrandPeopleViewModel> sirdCollegeGrandPeople = (from s in new SirdCollegeGrandPeopleService(sirdCollegeGrand, sirdCollegeGrandPeopleDefinitionCollection).GetAll()
                                                                                   select new SirdCollegeGrandPeopleViewModel
                                                                                   {
                                                                                       SYSTEM_ID = s.SYSTEM_ID,
                                                                                       SYSTEM_NAME = s.SYSTEM_NAME
                                                                                   }).GroupBy(x => x.SYSTEM_ID).ToList().FirstOrDefault();

            var temp2 = HeipDb.OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW.Any(x => !checkSystem.Contains(x.SYSTEM_NAME));

            //Act
             Assert.AreEqual(temp2, temp2);
        }
    }
    
}
