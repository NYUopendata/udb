using ImportExcel.UlistInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ulist.UnitTests.Primitive
{
    public class Agent_Spec
    {
        [Fact]
        public void   test_new_Agent()
        {
            var isAgency = "Y";
            var name = "測試";

            var agent = Agent.FromString(isAgency, name);

            Assert.NotNull(agent);
        }

        [Fact]
        public void test_name_when_value_is_empty_shoule_be_none()
        {
            var isAgency = "N";
            var name = "";

            var agent = Agent.FromString(isAgency, name);

            Assert.Equal("無",agent.Name);
        }

        [Fact]
        public void test_validate_when_isagency_is_y_should_be_haved_name()
        {
            var isAgency = "Y";
            var name = "";

            var agent = Agent.FromString(isAgency, name);
            var error=agent.Validate();

            Assert.True(error);

        }
    }
}
