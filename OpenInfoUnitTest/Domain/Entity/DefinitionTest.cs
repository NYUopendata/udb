using System;
using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OpenInfoUnitTest.Domain.Entity
{
    [TestClass]
    public class DefinitionTest
    {
        [TestMethod]
        public void IfBuildRootNodeRequiredValueIsNull()
        {
            int seq = 0;
            DefinitionNodeType nodetype = DefinitionNodeType.Root;
            string title = "";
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