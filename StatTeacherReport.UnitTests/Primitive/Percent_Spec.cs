using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace StatTeacherReport.UnitTests.Primitive
{
    public class Percent_Spec
    {


        [Theory]
        [InlineData("0.98","98.00")]
        [InlineData("1","100")]
        public void tset_have_to_times_100_when_number_is_begin_zero_or_one(string number,string expected)
        {
            var percent = Percent.Parse(number);

            Assert.Equal(Percent.Parse(expected).Value, percent.Value);
        }

        [Theory]
        [InlineData("98.98")]
        [InlineData("0.00")]
        public void test_do_not_times_100_should_be_correct(string number)
        {
            var percent = Percent.Parse(number);

            Assert.Equal(number, percent.Value.ToString());
        }
    }
}
