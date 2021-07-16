using ContinuingEducationAndExchangeStudents.UnitTests.Fake;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Primitive
{
    public class Period_Spec
    {

        private IPeriodQueryService fakePeriodQuery;
        public Period_Spec()
        {
            fakePeriodQuery = new FakePeriodQueryService();
        }

        [Theory]
        [Trait("period","new")]
        [InlineData("109","1")]
        [InlineData("109","2")]
        [InlineData("109","上")]
        [InlineData("109","下")]
        public void Test_new_period(string year,string semester)
        {
            var period = Period.FromString(year, semester, fakePeriodQuery);
            var errorCount=period.Validate().Count();

            Assert.NotNull(period.Key);
            Assert.Equal(0, errorCount);
        }

        [Fact]
        [Trait("period","no_period")]
        public void Test_no_period()
        {
            var period = Period.NoPeriod();
            Assert.Null(period.Year);
            Assert.Null(period.Semester);
            Assert.Null(period.Key);
        }

        [Fact]
        [Trait("period", "null_error")]
        public void Test_error_when_null_period()
        {
            var period = Period.NoPeriod();

            var errors = period.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains(errors, x => x.Message == "學年度、學期為必槙選項");
        }

        [Theory]
        [Trait("period","error_semester")]
        [InlineData("109","3")]
        [InlineData("109","上學期" )]
        public void Test_error_when_wrong_format(string year,string semester)
        {
            var period = Period.FromString(year, semester, fakePeriodQuery);

            Action validate = ()=>period.Validate();
            var errors = period.Validate();

            Assert.True(errors.Count() > 0);
            Assert.Contains("無法轉換學期，請確認格式", errors.FirstOrDefault().Message);
        }

        [Fact]
        [Trait("period","not_exists")]
        public void Test_error_when_period_does_not_exists()
        {
            string year = "110";
            string semester = "1";
            var period = Period.FromString(year, semester, fakePeriodQuery);
            var error = period.Validate();

            Assert.True(error.Count()>0);
            Assert.Contains("無此學年度學期選項", error.FirstOrDefault().Message);
        }
    }
}
