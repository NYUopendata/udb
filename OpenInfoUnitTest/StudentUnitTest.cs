using System;
using System.IO;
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

namespace OpenInfoUnitTest
{
    [TestClass]
    public class StudentUnitTest
    {
        private HEIPEntities HEIPDB = new HEIPEntities();

        public StudentUnitTest()
        {
           

        }
        [TestMethod]
        public void TestMethod1()
        {
            int seq = 0;
            DefinitionNodeType nodetype = DefinitionNodeType.Root;
            string title = "統計說明";
            string comment = "";
            IStatDefinition item = new OpenDataDefinition();
            try
            {
                item = new OpenDataDefinition().BuildRootNode(seq, nodetype, title, comment);
                Assert.Fail();
            }
            catch (ArgumentException exception)
            {
                Assert.IsNotNull(exception);
            }
            //HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");
            //ISirdCollegeGrandPeople sirdCollegeGrand = new SirdCollegeGrandPeople();
            //SirdCollegeGrandPeopleDefinitionCollection sirdCollegeGrandPeopleDefinitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();

            //    var temp = new SirdCollegeGrandPeopleService(sirdCollegeGrand, sirdCollegeGrandPeopleDefinitionCollection).FilterExecuting(null,true); 
            //Assert.AreEqual(temp, temp);
        }
    }


    public static partial class FakeHttpContextManager
    {
        public static HttpContext CreateHttpContext()
        {
            var request = new HttpRequest("", "http://google.com", "");
            var response = new HttpResponse(new StringWriter());
            HttpContext context = new HttpContext(request, response);

            return context;
        }

        public static HttpContext SetIdentity(this HttpContext httpContext, string name, bool isAuthenticated = true)
        {
            httpContext.User = new GenericPrincipal(new GenericIdentity(name), new string[0]);

            return httpContext;
        }
    }
}
