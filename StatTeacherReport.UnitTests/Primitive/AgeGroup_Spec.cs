using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics;
using System;
using System.Linq;
using Xunit;

namespace StatTeacherReport.UnitTests
{

    public class AgeGroup_Spec
    {
        [Theory]
        [InlineData("未滿25歲", 2500)]
        [InlineData("25歲至未滿30歲", 2530)]
        [InlineData("30歲至未滿35歲", 3035)]
        [InlineData("35歲至未滿40歲", 3540)]
        [InlineData("40歲至未滿45歲", 4045)]
        [InlineData("45歲至未滿50歲", 4550)]
        [InlineData("50歲至未滿55歲", 5055)]
        [InlineData("55歲至未滿60歲", 5560)]
        [InlineData("60歲至未滿65歲", 6065)]
        [InlineData("65歲以上", 6500)]
        public void test_new_agegroup(string value, int id)
        {
            var age = AgeGroup.FromValue(value);

            Assert.Equal(id, age.Id);
        }

        [Fact]
        public void test_error_when_value_is_empty()
        {
            string fakeAge = "";
            var age = AgeGroup.FromValue(fakeAge);

            var errors = age.Validate();
            Assert.True(errors.Count() == 1);
            Assert.Contains(errors, x => x.Description == "年齡組不可為空");
        }

        [Fact]
        public void test_error_when_value_can_not_transfer()
        {
            string fakeAge= "無此年齡";
            var age = AgeGroup.FromValue(fakeAge);

            var errors = age.Validate();
            Assert.True(errors.Count() ==1);
            Assert.Contains(errors, x => x.Description == "年齡組無法轉換為正確代碼");
        }
    }
}
