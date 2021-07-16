using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Primitive
{
    public class YesOrNo_Spec
    {
        public YesOrNo_Spec()
        {

        }

        [Theory]
        [Trait("yn","new")]
        [InlineData("y")]
        [InlineData("n")]
        [InlineData("Y")]
        [InlineData("N")]
        public void Test_new_yn(string value)
        {
            var yn = YesOrNo.FromString(value);
            var errors=yn.Validate();

            Assert.NotNull(yn);
            Assert.True(errors.Count() == 0);
            Assert.Equal(value, yn.Value);
        }

        [Fact]
        [Trait("yn","no_yn")]
        public void Test_no_yn()
        {
            var yn = YesOrNo.NoValue();

            Assert.NotNull(yn);
            Assert.Equal("-", yn.Value);
        }

        [Fact]
        [Trait("yn","validate")]
        public void Test_validate_when_yn_error()
        {
            var yn = YesOrNo.FromString("是");

            var errors = yn.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Message == "預設值為-，或值必須是Y 或 N");
        }
    }
}
