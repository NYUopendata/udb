using System;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenData.Controllers.Report.Student;

namespace OpenInfoUnitTest
{
    [TestClass]
    public class StudentUnitTest
    {
        private readonly ISirdCollegeGrandPeopleService _sirdFreshmanSourceService;

        public StudentUnitTest(
             ISirdCollegeGrandPeopleService sirdFreshmanSourceService
            )
        {
            _sirdFreshmanSourceService = sirdFreshmanSourceService;
        }

        [TestMethod]
        public void TestMethod1()
        {
            var actual1 = _sirdFreshmanSourceService.FilterExecuting(null, true);
            var actual2 = _sirdFreshmanSourceService.FilterExecuting(null, true);

            Assert.AreEqual(actual1, actual2);
        }
    }
}
