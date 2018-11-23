using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Service.Student.OpenData;
using IP_Web.Service.Student.OpenData.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OpenInfoUnitTestProject.ServiceLayer.FilterService
{
    [TestClass]
    public class FilterServiceTest
    {
        [TestMethod]
        public void AddConditionIsWork()
        {
            //Arrang
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("Test");
            StatStudentService student = new StatStudentService(new StatStudent());
            string[] UniversityIdList = { "0001", "0002"};

            //Act
            student.AddCondition(x => x.ACTIVE.Equals("Y"));
            student.AddCondition(x => UniversityIdList.Contains(x.UNIVERSITY_ID));
            var Except = student.FilterResult.Select(x => new { UNIVERSITY_ID = x.UNIVERSITY_ID }).Distinct();

            //Assert
            Assert.AreNotEqual(0,student.FilterResult.Count());
            Assert.IsFalse(student.FilterResult.Any(x => x.ACTIVE.Equals("N")));
            Assert.AreEqual(UniversityIdList.Length, Except.Count());
        }
    }
}
