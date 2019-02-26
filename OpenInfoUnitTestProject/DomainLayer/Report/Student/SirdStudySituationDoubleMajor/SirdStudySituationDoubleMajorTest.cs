using System;
using System.Linq;
using System.Web;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.System;
using IP_Web.Domain.Student.ServiceLayer;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Service.System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;

namespace OpenInfoUnitTestProject.DomainLayer.Report.Student.SirdStudySituationDoubleMajor
{
    [TestClass]
    public class SirdStudySituationDoubleMajorTest
    {
        [DataTestMethod]
        [DataRow("00001476A5D4")]
        [DataRow("000012CE619D")]
        public void TourCardisCombine(string UniversityKey)
        {
            //Arrang
            //製作假的HttpContext
            HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("Test");
            SirdStudySituationDoubleMajorService student = new SirdStudySituationDoubleMajorService();
            UniversityMtlService University = new UniversityMtlService(new UniversityMtl(), new UniversityMtlLog());
            SirdStudySituationDoubleMajorParameterRequest Param = new SirdStudySituationDoubleMajorParameterRequest();
            //Act
            bool MergeredUniversity = University.GetAll(x => x.UNIVERSITY_STATE.Equals("Mergered")).Any(x => x.UNIVERSITY_GROUP_KEY.Equals(UniversityKey));
            Param.UniversityKey = UniversityKey;
            string Parameter = JsonConvert.SerializeObject(Param);
            bool CardInfoIsCombine = student.GetTourCard(string.Empty, Parameter).IsCombine;
            //Assert
            switch (MergeredUniversity)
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