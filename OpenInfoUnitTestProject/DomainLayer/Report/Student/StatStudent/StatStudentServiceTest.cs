using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.System;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using IP_Web.Service.System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using OpenData.Models.ComBoBoxList;
using IP_Web.Domain.Student.OpenData.Interface;

namespace OpenInfoUnitTestProject.DomainLayer.Report.Student.StatStudent
{
    [TestClass]
    public class StatStudentServiceTest
    {
        private string[] YearList => new string[] { "106", "105" };

        [DataTestMethod]
        public void AddYearCondiftionIsWork()
        {
            //Arrang
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("Test");
            StatStudentService student = new StatStudentService();
            IEnumerable<StatStudentViewModel> FilterResult;
            //string[] YearList = { "106", "105" };

            //Act
            FilterResult = student.AddCondition(x => x.ACTIVE.Equals("Y"));
            FilterResult = student.AddCondition(x => YearList.Contains(x.YEAR.ToString()));
            var Except = FilterResult.Select(x => new { x.YEAR }).Distinct();
            var YearIsExist = false;
            if (Except.Any(x => YearList.Contains(x.YEAR.ToString())))
                YearIsExist = true;

            //Assert
            Assert.AreNotEqual(0, FilterResult.Count());
            Assert.IsFalse(FilterResult.Any(x => x.ACTIVE.Equals("N")));
            Assert.IsTrue(YearIsExist);
        }

        [TestMethod]
        public void AddUniversityConditionIsWork()
        {
            //Arrang
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("Test");
            StatStudentService student = new StatStudentService();
            IEnumerable<StatStudentViewModel> FilterResult;
            string[] UniversityIdList = { "0001", "0002" };

            //Act
            FilterResult = student.AddCondition(x => x.ACTIVE.Equals("Y"));
            FilterResult = student.AddCondition(x => UniversityIdList.Contains(x.UNIVERSITY_ID));
            var Except = FilterResult.Select(x => new { x.UNIVERSITY_ID }).Distinct();

            //Assert
            Assert.AreNotEqual(0, FilterResult.Count());
            Assert.IsFalse(FilterResult.Any(x => x.ACTIVE.Equals("N")));
            Assert.AreEqual(UniversityIdList.Length, Except.Count());
        }

        [DataTestMethod]
        [DataRow("00001476A5D4")]
        [DataRow("000012CE619D")]
        public void TourCardisCombine(string UniversityKey)
        {
            //Arrang
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("Test");
            StatStudentService student = new StatStudentService();
            UniversityMtlService University = new UniversityMtlService(new UniversityMtl(), new UniversityMtlLog());
            StudentParameterRequest Param = new StudentParameterRequest();

            //Act
            bool IsMergeredUniversity = University.GetAll(x => x.UNIVERSITY_STATE.Equals("Mergered")).Any(x => x.UNIVERSITY_GROUP_KEY.Equals(UniversityKey));
            Param.UniversityKey = UniversityKey;
            string Parameter = JsonConvert.SerializeObject(Param);
            bool CardInfoIsCombine = student.GetTourCard(string.Empty, Parameter).IsCombine;

            //Assert
            switch (IsMergeredUniversity)
            {
                case true:
                    Assert.IsFalse(CardInfoIsCombine);
                    break;

                case false:
                    Assert.IsTrue(CardInfoIsCombine);
                    break;
            }
        }
    }
}