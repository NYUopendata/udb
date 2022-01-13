using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Infrastructure.Shared.Primitive
{
    public class Regular_Spec
    {
        [Theory]
        [InlineData("專任","Full")]
        [InlineData("兼任","Part")]
        [InlineData("Full", "Full")]
        [InlineData("Part", "Part")]
        public void test_new_when_from_string(string value,string expected)
        {
            var regular = EmploymentType.FromString(value);
            var errors=regular.Validate();
            Assert.Empty(errors);
            Assert.Equal(expected, regular.Id);
            Assert.Equal(value, regular.Value);
        }

        [Theory]
        [InlineData("0")]
        [InlineData("")]
        public void test_error_when_wrong_format(string value)
        {
            var regular = EmploymentType.FromString(value);
            var errors = regular.Validate();
            Assert.NotEmpty(errors);
        }

        [Fact]
        public void test_null_id_and_value_when_no_regular()
        {
            var regular = EmploymentType.NoRegular();

            Assert.Null(regular.Id);
            Assert.Null(regular.Value);
        }
    }
}
