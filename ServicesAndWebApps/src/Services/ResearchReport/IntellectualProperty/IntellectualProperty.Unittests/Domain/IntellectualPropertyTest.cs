using System.Linq;
using System;
using Xunit;
using IntellectualProperty.Domain.AggregatesModel;

namespace IntellectualProperty.Unittests.Domain
{
    public class IntellectualPropertyTest
    {
        public IntellectualPropertyTest()
        {
            
        }
        
        [Trait("IntellectualProperty","CreateNewIntellectualProperty")]
        [Fact]
        public void Create_new_Intellectualproperty_success()
        {
            //Arrange 
            string year="109";
            string universityId ="0001";
            string universityName="國立測試大學";
            string kind = "現金金額";
            //Act
            var fakeitem = IntellectualPropertyOperation.New(year, universityId, universityName, kind);
            //Assert

            Assert.NotNull(fakeitem);
        }

        [Trait("IntellectualProperty","SwitchKindId")]
        [Theory]
        [InlineData("109", "0001", "國立測試大學", "現金金額","Cash")]
        [InlineData("109", "0001", "國立測試大學", "股票股數","Shares")]
        [InlineData("109", "0001", "國立測試大學", "股票-股數","Shares")]
        [InlineData("109", "0001", "國立測試大學", "股票股價","Price of shares")]
        [InlineData("109", "0001", "國立測試大學", "股票-股價","Price of shares")]
        [InlineData("109", "0001", "國立測試大學", "其他項目說明","Other")]
        [InlineData("109", "0001", "國立測試大學", "其他-項目說明","Other")]
        [InlineData("109", "0001", "國立測試大學", "其他合計金額","Other")]
        [InlineData("109", "0001", "國立測試大學", "其他-合計金額","Other")]
        public void Switch_kind_to_kindId_thenSuccess(string year,string universityId,string universityName,string kind,string kindId)
        {
            //Arrange 

            //Act
            var fakeitem = IntellectualPropertyOperation.New(year, universityId, universityName, kind);
            //Assert
            Assert.Equal(kindId, fakeitem.KindId);
        }

        [Trait("IntellectualProperty","SwitchOrganizeId")]
        [Theory]
        [InlineData("科技部","1","A")]
        [InlineData("經濟部","1","B")]
        [InlineData("農委會","1","C")]
        [InlineData("內政部","1","D")]
        [InlineData("衛生福利部","1","E")]
        [InlineData("原子能委員會","1","H")]
        [InlineData("勞動部","1","I")]
        [InlineData("中研院","1","J")]
        [InlineData("故宮博物院","1","K")]
        [InlineData("其他部會","1","L")]
        [InlineData("不須繳交科發基金之金額","0","M")]
        public void Switch_Organize_to_organizeId_thenSuccess(string name,string dollar,string id)
        {
            //Arrange 
            string year="109";
            string universityId ="0001";
            string universityName="國立測試大學";
            string kind = "現金金額";
            //Act
            var fakeDollar = decimal.Parse(dollar);
            var fakeitem = IntellectualPropertyOperation.New(year, universityId, universityName, kind);
            fakeitem.AddOrganize(name, fakeDollar);
            var organize = fakeitem.OrganizeList.FirstOrDefault();
            //Assert
            Assert.Equal(id, organize.Id);
        }

        
    }
}
