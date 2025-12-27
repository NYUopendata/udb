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
    public class ContractRank_Spec
    {

        [Theory]
        [InlineData("教授", "Prof")]
        [InlineData("副教授", "Associate Prof")]
        [InlineData("助理教授", "Assistant Prof")]
        [InlineData("講師", "Instructor")]
        [InlineData("教官", "Military Instructor")]
        [InlineData("護理教師", "Nursing Teacher")]
        [InlineData("護理臨床指導教師", "Clinical Preceptors")]
        [InlineData("運動教練", "Coach")]
        [InlineData("助教", "Teaching Assistant")]
        public void test_new_contract_rank(string value,string id)
        {
            var rank = ContractRank.FromValue(value);

            Assert.Equal(id, rank.Id);
        }

        [Fact]
        public void test_error_when_contract_rank_is_emtpy()
        {
            string fakeRank = string.Empty;
            var rank = ContractRank.FromValue(fakeRank);

            var errors = rank.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Description == "聘書職級不可為空");
        }

        [Fact]
        public void test_error_when_contract_rank_can_not_transfer_value()
        {
            string fakeRank = "學生";
            var rank = ContractRank.FromValue(fakeRank);

            var errors = rank.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Description == "聘書職級無法轉換為正確代碼");
        }
    }
}
