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
        [Trait("validateTool", "chinese_symbol")]
        [InlineData("。，、；：？！「」『』─—-…（）（）［］《》〈〉‧", true)]
        [InlineData("自小養成節儉的習慣，似乎並不曾加強我對財富的觀念。", true)]
        [InlineData("一天比一天、一年比一年的少了",true)]
        [InlineData("你好嗎？", true)]
        [InlineData("「勝固欣然，敗亦可喜。」正是重要的運動精神之一，否則就要變成「悻悻然」的小人了！",true)]
        [InlineData("〈內文〉",true)]
        [InlineData("海倫‧凱勒",true)]
        [InlineData("《浮生六記》", true)]
        [InlineData("鹹─甜─脆─",true)]
        [InlineData("這個，這個……",true)]
        [InlineData("『時間就是金錢』",true)]
        public void Test_chinese_symbol(string name, bool expect)
        {
            var result = new ValidateTool(name)
                .HaveChinese()
                .HaveChineseSymbol()
                .Validate();
            Assert.Equal(result, expect);
        }

        [Theory]
        [Trait("validateTool", "english_symbol")]
        [InlineData("it is a test .",true)]
        [InlineData("He said to me, \"Hello World\". How are you?",true)]
        [InlineData("The words Ivan spoke were very kind: “Mary, I made this dinner especially for you, dear.”",true)]
        [InlineData("Bible verses and chapters(Matthew 2:24)",true)]
        [InlineData("Hmm … sounds interesting.",true)]
        [InlineData("Amy asked, “When’s dinner?”",true)]
        [InlineData("And then, he said, “She yelled at me and exclaimed, ‘This is ridiculous!’”",true)]
        [InlineData("Mandy works very hard; she doesn’t want to fail the exam.",true)]
        [InlineData("ex-girlfriend, well-known, fast-moving",true)]
        public void Test_english_symbol(string name, bool expect)
        {
            var result = new ValidateTool(name)
                .HaveEnglish()
                .HaveEnglishSymbol()
                .HaveNumber()
                .HaveSpace()
                .Validate();
            Assert.Equal(result, expect);
        }

        [Theory]
        [Trait("validateTool", "other_symbol")]
        [InlineData("Half/All",true)]
        [InlineData("black&white",true)]
        public void Test_other_symbol(string name, bool expect)
        {
            var result = new ValidateTool(name)
                .HaveEnglish()
                .HaveOtherSymbol()
                .Validate();
            Assert.Equal(result, expect);
        }
    }
}
