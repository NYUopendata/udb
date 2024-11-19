using ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Primitive
{
    public class ExchangeCategory_Spec
    {
        public ExchangeCategory_Spec()
        {

        }

        [Fact]
        [Trait("exchange_category","new")]
        public void Test_new_exchange_category()
        {
            string categoryId = "001";
            var category = ExchangeCategory.FromString(categoryId);
            var errorCount = category.Validate().Count();

            Assert.NotNull(category);
            Assert.Equal(0, errorCount);
            Assert.Equal(categoryId, category.Id);
        }

        [Fact]
        [Trait("exchange_category","no_category")]
        public void Test_no_exchange_category()
        {
            var category = ExchangeCategory.NoCategory();

            Assert.NotNull(category);
            Assert.Null(category.Id);
            Assert.Null(category.Name);
        }

        [Theory]
        [Trait("exchange_category","transfer")]
        [InlineData("001","001", "就讀一學年(含)以上(修讀學分者)")]
        [InlineData("002","002", "就讀一學年(含)以上(未修讀學分者)")]
        [InlineData("003","003", "就讀一學期(含)以上未滿一學年(修讀學分者)")]
        [InlineData("004","004", "就讀一學期(含)以上未滿一學年(未修讀學分者)")]
        [InlineData("005","005", "交流期間超過2個月(含)以上，但未滿一學期(修讀學分者)")]
        [InlineData("006","006", "交流期間超過2個月(含)以上，但未滿一學期(未修讀學分者)")]
        [InlineData("007","007", "校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包括寒暑假)")]
        [InlineData("008","008", "校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包括寒暑假)")]
        [InlineData("009","009", "個人身份選讀生")]
        [InlineData("010","010", "其他")]
        [InlineData("就讀一學年(含)以上(修讀學分者)", "001", "就讀一學年(含)以上(修讀學分者)")]
        [InlineData("就讀一學年(含)以上(未修讀學分者)", "002", "就讀一學年(含)以上(未修讀學分者)")]
        [InlineData("就讀一學期(含)以上未滿一學年(修讀學分者)", "003", "就讀一學期(含)以上未滿一學年(修讀學分者)")]
        [InlineData("就讀一學期(含)以上未滿一學年(未修讀學分者)", "004", "就讀一學期(含)以上未滿一學年(未修讀學分者)")]
        [InlineData("交流期間超過2個月(含)以上，但未滿一學期(修讀學分者)", "005", "交流期間超過2個月(含)以上，但未滿一學期(修讀學分者)")]
        [InlineData("交流期間超過2個月(含)以上，但未滿一學期(未修讀學分者)", "006", "交流期間超過2個月(含)以上，但未滿一學期(未修讀學分者)")]
        [InlineData("校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包括寒暑假)", "007", "校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包括寒暑假)")]
        [InlineData("校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包括寒暑假)", "008", "校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包括寒暑假)")]
        [InlineData("個人身份選讀生", "009", "個人身份選讀生")]
        [InlineData("其他", "010", "其他")]
        public void Test_transfer_when_different_category_format(string value ,string expectedId,string expectedName)
        {
            var category = ExchangeCategory.FromString(value);

            Assert.Equal(expectedId, category.Id);
            Assert.Equal(expectedName, category.Name);
        }

        [Fact]
        [Trait("exchange_category", "validate")]
        public void Test_validate_when_category_error()
        {
            string errorId = "011";
            var category = ExchangeCategory.FromString(errorId);
            var errors = category.Validate();

            Assert.True(errors.Count()>0);
            Assert.Contains(errors, x => x.Description == "進修、交流期間為必填欄位");
        }
    }
}
