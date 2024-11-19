using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace StatTeacherReport.UnitTests.Primitive
{
    public class Education_Spec
    {
        [Theory]
        [InlineData("博士","D")]
        [InlineData("碩士", "M")]
        [InlineData("學士", "B")]
        [InlineData("副學士", "B1")]
        [InlineData("其他", "O")]
        public void test_new_education(string value,string id)
        {
            var edu = Education.FromValue(value);

            Assert.Equal(id, edu.Id);
        }

        [Fact]
        public void test_error_when_education_is_emtpy()
        {
            string fakeEducation = string.Empty;
            var edu = Education.FromValue(fakeEducation);

            var errors = edu.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Description == "學歷別不可為空");
        }

        [Fact]
        public void test_error_when_education_can_not_transfer_value()
        {
            string fakeEducation ="無";
            var edu = Education.FromValue(fakeEducation);

            var errors = edu.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Description == "學歷別無法轉換為正確代碼");
        }
    }
}
