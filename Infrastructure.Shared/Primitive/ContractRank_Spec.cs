using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Infrastructure.Shared.Primitive
{
    public class ContractRank_Spec
    {

        [Theory]
        [InlineData("教授", "Prof")]
        [InlineData("副教授", "AP")]
        [InlineData("助理教授", "Asst Prof")]
        [InlineData("講師", "Instructor")]
        [InlineData("教官", "Military Instructor")]
        [InlineData("護理教師", "Nursing Teacher")]
        [InlineData("護理臨床指導教師", "Clinical Preceptors")]
        [InlineData("運動教練", "Coach")]
        [InlineData("助教", "Teaching Assistant")]
        public void test_new_contract_rank(string value,string id)
        {
            var rank = ContractRank.FromValue(value);

            rank.Validate();

            Assert.Equal(id, rank.Id);
            Assert.Equal(value, rank.Value);
        }

        [Fact]
        public void test_error_when_contract_rank_is_emtpy()
        {
            string fakeRank = string.Empty;
            var rank = ContractRank.FromValue(fakeRank);

            var errors = rank.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Message == "聘書職級不可為空");
        }

        [Fact]
        public void test_error_when_contract_rank_can_not_transfer_value()
        {
            string fakeRank = "學生";
            var rank = ContractRank.FromValue(fakeRank);

            var errors = rank.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Message == "聘書職級無法轉換為正確代碼");
        }
    }
}
