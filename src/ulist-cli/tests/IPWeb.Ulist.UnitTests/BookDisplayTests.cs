using IPWeb.Ulist.Domain.Rules;
namespace IPWeb.Ulist.UnitTests;

public sealed class BookDisplayTests
{
    [Theory]
    [InlineData("",false,"無")]
    [InlineData("-",false,"無")]
    [InlineData("2-NULL",false,"無")]
    [InlineData("無分機",false,"無")]
    [InlineData("2-12345678",false,"02-12345678")]
    [InlineData("1",false,"01")]
    [InlineData("02--123-",false,"02-123")]
    [InlineData("02-123轉45",true,"02-123\n轉45")]
    [InlineData("02-123轉45轉67",true,"02-123\n轉45")]
    [InlineData("02-123轉45",false,"02-123轉45")]
    [InlineData("null",false,"null")]
    public void TableContactsFollowOriginalDisplayBranches(string value,bool lineBreak,string expected)
        => Assert.Equal(expected,BookContactDisplay.Apply(value,lineBreak));

    [Theory]
    [InlineData("代理教務長","教務長")]
    [InlineData("代理學務長","學務長")]
    [InlineData("兼任總務長","總務長")]
    [InlineData("代理研發長","研發長")]
    [InlineData("代理主任秘書","主任秘書")]
    [InlineData("代理院長","代理院長")]
    [InlineData("教務長兼學務長","教務長")]
    public void TitlesKeepOriginalReplacementOrderIncludingLostAgentPrefix(string value,string expected)
        => Assert.Equal(expected,BookJobTitleDisplay.Apply(value));

    [Fact]
    public void CampusContactFormattingDoesNotUseTableContactRules()
    {
        Assert.Equal(new BookCampusContact("(2)123#-","(2)456"),BookCampusContactDisplay.Apply("2","123","-","2","456"));
        Assert.Equal(new BookCampusContact("(無)無","無"),BookCampusContactDisplay.Apply("無","無","無分機","無","456"));
        Assert.Equal(new BookCampusContact("()","()"),BookCampusContactDisplay.Apply("","","","",""));
    }
}
