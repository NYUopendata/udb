using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace StatTeacherReport.UnitTests.Primitive
{
    public class Gender_Spec
    {
        [Theory]
        [InlineData("男","Male")]
        [InlineData("女","Female")]
        public void test_new_gender(string value,string id)
        {
            var gender = Gender.FromValue(value);

            Assert.Equal(id, gender.Id);
        }

        [Fact]
        public void test_error_when_gender_is_empty()
        {
            string fakeGender = string.Empty;
            var gender = Gender.FromValue(fakeGender);

            var errors = gender.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Message == "性別不可為空");
        }

        [Fact]
        public void test_error_when_gender_can_not_transfer_value()
        {
            string fakeGender = "-";
            var gender = Gender.FromValue(fakeGender);

            var errors = gender.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Message == "性別無法轉換為正確代碼");
        }
    }
}
