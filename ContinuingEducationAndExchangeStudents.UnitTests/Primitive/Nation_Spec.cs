using ContinuingEducationAndExchangeStudents.UnitTests.Fake;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Primitive
{
    public class Nation_Spec
    {
        private INationQueryService _nationQueryService;
        public Nation_Spec()
        {
            _nationQueryService = new FakeNationQueryService();
        }

        [Fact]
        [Trait("nation","new_nation")]
        public void Test_new_nation()
        {
            string nationId = "1";
            string nationName = "測試國";

            var nation = Nation.FromString(nationId,nationName);

            Assert.NotNull(nation);
            Assert.Equal(nationId, nation.Id);
            Assert.Equal(nationName, nation.Name);
        }

        [Fact]
        [Trait("nation","no_nation")]
        public void Test_no_nation()
        {
            var nation = Nation.NoNation();

            Assert.NotNull(nation);
            Assert.Null(nation.Id);
            Assert.Null(nation.Name);
        }

        [Theory]
        [Trait("nation","validate")]
        [InlineData("1","","國別名稱不可空白")]
        [InlineData("","測試","國別代碼不可空白")]
        public void Test_validate_when_nation_error(string id,string name,string message)
        {
            var nation = Nation.FromString(id, name);
            var error=nation.Validate();
            var actualMessage = error.FirstOrDefault().Message;

            Assert.True(error.Count()>0);
            Assert.Contains(message, actualMessage);
        }
    }

}
