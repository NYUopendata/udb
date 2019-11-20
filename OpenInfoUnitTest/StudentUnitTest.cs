using System;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenData.Controllers.Report.Student;

namespace OpenInfoUnitTest
{
    [TestClass]
    public class StudentUnitTest
    {
        private readonly ISirdCollegeGrandPeople sirdCollegeGrand;
        private readonly SirdCollegeGrandPeopleDefinitionCollection sirdCollegeGrandPeopleDefinitionCollection;
        public StudentUnitTest()
        {

        }
        [TestMethod]
        public void TestMethod1()
        {
          
          var temp = new SirdCollegeGrandPeopleService(studentSirdCollegeGrand,).GetAll(); 
            Assert.AreEqual(actual1, actual2);
        }
    }
}
