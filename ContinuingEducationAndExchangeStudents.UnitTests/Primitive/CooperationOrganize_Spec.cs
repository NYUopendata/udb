using ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Primitive
{
    public class CooperationOrganize_Spec
    {
        public CooperationOrganize_Spec()
        {

        }

        [Fact]
        [Trait("cooperation_organize","new")]
        public void Test_new_cooperation_organize()
        {
            string chineseName = "大學";
            string englishName = "university";
            string combineName = $"{chineseName}-{englishName}";

            var organize = CooperationOrganize.FromString(chineseName, englishName);
            var errors=organize.Validate();

            Assert.NotNull(organize);
            Assert.Equal(chineseName, organize.ChineseName);
            Assert.Equal(englishName, organize.EnglishName);
            Assert.Equal(combineName,organize.Name);
            Assert.True(errors.Count() == 0);
        }

        [Fact]
        [Trait("cooperation_organize","no_organize")]
        public void Test_no_cooperation_organize()
        {
            var organize = CooperationOrganize.NoOrganize();

            Assert.NotNull(organize);
            Assert.Null(organize.ChineseName);
            Assert.Null(organize.EnglishName);
        }

        [Theory]
        [Trait("cooperation_organize","validate")]
        [InlineData("","university", "對方學校(機構)中文名稱不可空白")]
        [InlineData("大學","", "對方學校(機構)英文名稱不可空白")]
        [InlineData("abc大學","abc university", "對方學校(機構)中文名稱含有非法字元")]
        [InlineData("大學","大學", "對方學校(機構)英文名稱含有非法字元")]
        public void Test_validate_when_cooperation_organize_error(string chinese,string english,string message)
        {
            var organzie = CooperationOrganize.FromString(chinese, english);
            var error = organzie.Validate();

            Assert.True(error.Count()>0);
            Assert.Contains(error, x => x.Description == message);
        }
    }
}
