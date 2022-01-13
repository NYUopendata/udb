using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Primitive
{
    public class Male_Spec
    {
        [Fact]
        [Trait("male","new")]
        public void Test_new_male()
        {
            int count = 1;
            var male = Male.Create(count);
            var errors=male.Validate();

            Assert.NotNull(male);
            Assert.Equal(count, male.Value);
            Assert.True(errors.Count() == 0);
        }

        [Fact]
        [Trait("male","no_male")]
        public void Test_no_male()
        {
            var male = Male.NoNumber();

            Assert.NotNull(male);
            Assert.True(male.Value < 0);
        }

        [Fact]
        [Trait("male","validate")]
        public void Test_validate_when_count_less_than_0()
        {
            var male = Male.Create(-10);
            var errors = male.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Message == "數字不可小於0");
        }
    }
}
