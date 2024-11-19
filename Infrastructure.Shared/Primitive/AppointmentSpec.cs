using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.UlistInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Infrastructure.Shared.Primitive
{
    public class AppointmentSpec
    {
        [Theory]
        [InlineData("In", "in")]
        [InlineData("Out", "out")]
        [InlineData("編制內", "in")]
        [InlineData("編制外", "out")]
        public void test_new_when_from_value(string value, string expected)
        {
            var organ = Appointment.FromValue(value);

            var errors = organ.Validate();

            Assert.Empty(errors);
            Assert.Equal(expected, organ.Type.ToString().ToLower());
            Assert.Equal(value, organ.Value);
        }

        [Fact]
        public void test_error_when_value_is_empty()
        {
            var organ = Appointment.FromValue("");

            var errors = organ.Validate();

            Assert.NotEmpty(errors);
            Assert.Contains(errors, x => x.Description == "編制內外不可為空");
        }
    }
}