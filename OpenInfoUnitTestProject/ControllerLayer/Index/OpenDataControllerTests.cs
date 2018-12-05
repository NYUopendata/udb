using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenData.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace OpenInfoUnitTestProject.ControllerLayer.Index
{
    [TestClass()]
    public class OpenDataControllerTests
    {
        [TestMethod()]
		[DataTestMethod]
		[DataRow("00001476A5D4")]
		[DataRow("000012CE619D")]
		public void Area_SchoolTest()
        {
			//Arrang
			////製作假的HttpContext
			//HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("Test");
			//SirdStudySituationMinorService student = new SirdStudySituationMinorService(new SirdStudySituationMinor());
			//UniversityMtlService University = new UniversityMtlService(new UniversityMtl(), new UniversityMtlLog());
			//SirdStudySituationMinorParameterRequest Param = new SirdStudySituationMinorParameterRequest();
			////Act
			//bool MergeredUniversity = University.GetAll(x => x.UNIVERSITY_STATE.Equals("Mergered")).Any(x => x.UNIVERSITY_GROUP_KEY.Equals(UniversityKey));
			//Param.UniversityKey = UniversityKey;
			//string Parameter = JsonConvert.SerializeObject(Param);
			//bool CardInfoIsCombine = student.GetTourCard(string.Empty, Parameter).IsCombine;
			////Assert
			//switch (MergeredUniversity)
			//{
			//	case true:
			//		Assert.IsFalse(CardInfoIsCombine);
			//		break;

			//	case false:
			//		Assert.IsTrue(CardInfoIsCombine);
			//		break;
			//}
			////Assert.AreEqual(0, student.FilterResult.Count());
			//Assert.Fail();
        }
    }
}