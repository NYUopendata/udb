using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Primitive
{
    public class Female_Spec
    {
        [Fact]
        [Trait("male", "new")]
        public void Test_new_female()
        {
            string count = "1";
            var expetedValue = int.Parse(count);
            var male = Female.FromString(count);
            var errors = male.Validate();

            Assert.NotNull(male);
            Assert.Equal(expetedValue, male.Count.Value);
            Assert.True(errors.Count() == 0);
        }

        [Fact]
        [Trait("male", "no_female")]
        public void Test_no_male()
        {
            var male = Female.NoNumber();

            Assert.NotNull(male);
            Assert.True(male.Count.Value < 0);
        }

        [Fact]
        [Trait("male", "validate")]
        public void Test_validate_when_count_less_than_0()
        {
            var male = Female.FromString("-10");
            var errors = male.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Description == "數字不可小於0");
        }
    }
}
