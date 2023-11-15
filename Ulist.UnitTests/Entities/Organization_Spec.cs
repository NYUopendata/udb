using ImportExcel.UlistInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Entities
{
    public class Organization_Spec
    {
        [Fact]
        public void test_new_organization()
        {
            string externalId = "0001";
            string name = "測試";

            var organization = Organization.CreateNew(externalId, name);

            Assert.Equal(externalId, organization.CUSTOMIEZ_UNIVERSITY_ID);
            Assert.Equal(name, organization.Univerty_Name);
        }
    }
}