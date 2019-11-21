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

namespace Integration.OpenInfoUnitTest
{
    [TestClass]
    public class OpenDataDefinitionUnitTest
    {        
        public OpenDataDefinitionUnitTest()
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
         
        }
    }
    
}
