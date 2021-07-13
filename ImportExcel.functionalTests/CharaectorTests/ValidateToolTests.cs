using ImportExcel.Tool;
using System;
using Xunit;

namespace ImportExcel.FunctionalTests.CharaectorTests
{
    public class ValidateToolTests
    {

        [Theory]
        [Trait("validateTool","organize_chinese_name")]
        [InlineData("ESSCA高等商業學院",false)]
        [InlineData("Null", false)]
        [InlineData("國家研究委員會－光子與奈米技術研究所",false)]
        [InlineData("索邦大學（原皮耶及瑪麗居禮大學 )",false)]
        [InlineData("紐約州立大學 阿爾伯尼分校",false)]
        [InlineData("2019年全國科學教育大會",true)]
        [InlineData("卡地爾哈斯大學",true)]
        public void Test_cooperation_organize_chinese_name(string name, bool expect)
        {
            var result = new ValidateTool(name)
                .HaveChinese()
                .HaveNumber()
                .HaveBracket()
                .Validate();
            Assert.Equal(result, expect);
        }

        [Theory]
        [Trait("validateTool","organize_english_name")]
        [InlineData("KADIR HAS UNIVERSITY",true)]
        [InlineData("UNIVERSITE LUMIERE LYON 2",true)]
        [InlineData("MOST-DAAD", true)]
        [InlineData("University of Munich （LMU-Munich)",false)]
        [InlineData("Institute of Advanced Studies on Asia、Toyo University",false)]
        public void Test_cooperation_organize_english_name(string name,bool expect)
        {
            var result = new ValidateTool(name)
                .HaveEnglish()
                .HaveLatin()
                .HaveNumber()
                .HaveRomanNumber()
                .HaveSpace()
                .HaveEnglishSymbol()
                .Validate();
            Assert.Equal(result,expect);
        }

        [Theory]
        [Trait("validateTool", "organize_html_charsets")]
        [InlineData("&nbsp;", true)]
        [InlineData("&nbsp", true)]
        [InlineData("&61;", true)]
        [InlineData("&x0041;", true)]
        [InlineData("&x41;", true)]
        [InlineData("\\x41", true)]
        [InlineData("\\u41", true)]
        [InlineData("\\u0041", true)]
        [InlineData("\\u{41}", true)]
        [InlineData("\\u{0041}", true)]
        [InlineData("u{0041}", false)]
        public void Test_html_charsets(string name, bool expect)
        {
            var result = new ValidateTool(name)
                .HaveHtmlCharsets()
                .Validate();
            Assert.Equal(result, expect);
        }

        [Theory]
        [Trait("validateTool", "organize_chinese_symbol")]
        [InlineData("。，、；：？！「」『』─—-…（）（）［］《》〈〉‧", true)]
        public void Test_chinese_symbol(string name, bool expect)
        {
            var result = new ValidateTool(name)
                .HaveChineseSymbol()
                .Validate();
            Assert.Equal(result, expect);
        }

        [Theory]
        [Trait("validateTool", "organize_english_symbol")]
        [InlineData(".,;:?!\"'“”‘’－-…()[]", true)]
        public void Test_english_symbol(string name, bool expect)
        {
            var result = new ValidateTool(name)
                .HaveEnglishSymbol()
                .Validate();
            Assert.Equal(result, expect);
        }

        [Theory]
        [Trait("validateTool", "organize_other_symbol")]
        [InlineData("/&", true)]
        public void Test_other_symbol(string name, bool expect)
        {
            var result = new ValidateTool(name)
                .HaveOtherSymbol()
                .Validate();
            Assert.Equal(result, expect);
        }
    }
}
