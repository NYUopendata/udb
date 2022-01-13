using System.Linq;
using IP.Universities.Domain.AggregateModels;
using IP.Universities.Domain.AggregateModels.Shared;
using IP.Universities.Domain.AggregateModels.UlistAggregate;
using IP.Universities.Unittests.Builder;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class OrganizeTests
    {
        [Fact]
        [Trait("organize","new")]
        public void test_new_organize()
        {
            //Given
            string year = "109";
            string statId = "0023";
            string externalId = "0023";
            string category = "public";
            string educationSystem = "tech";
            string chtName = "國立雲林科技大學";
            string engName = "National Yunlin University of Science and Technology";
            string url = "http://www.yuntech.edu.tw/";
            string comment = @"本校成立於1991年，以YunTech為品牌，成功推動「互惠型的產學教育合作」，營造「中臺灣產業人才培育園區校園」，打造「產學一體、創新設計」務實致用科技大學。2018透由高教深耕計畫補助，建構雙軌並進學習系統，提供學生適性發展與務實致用的學習環境，並發展與產業對接之問題導向學習系統，期達到適性揚才、高薪就業之人才培育目標。現有工程、管理、設計、人文與科學、未來5個學院，四技日間部23系、二技日間部2系、四技進修部2個學位學程、碩士日間部26所、碩士在職專班14所、博士班13所，學生近一萬人，大學部學生約佔68%，研究生約佔32%。專任教師342位，其中助理教授以上專任教師達99%以上，博士學位教師達91%，教師逾五成獲歐、美、日名校博士學位，具實務經驗之教師人數亦有91%以上，逾8成教師更投入產學合作，並回饋教學。";
            //When
            var university = Organize.New(
                year, externalId, statId,
                category, educationSystem,
                chtName, engName,
                url, comment);
            //Then
            Assert.NotNull(university);
            Assert.Equal(year, university.Year);
            Assert.Equal(externalId, university.ExternalId);
            Assert.Equal(statId, university.StatId);
            Assert.Equal(category, university.Category.Name);
            Assert.Equal(educationSystem, university.EducationSystem.Name);
            Assert.Equal(chtName, university.ChtName);
            Assert.Equal(engName, university.EngName);
            Assert.Equal(url, university.Url);
            Assert.Equal(comment, university.Comment);
            Assert.Equal(OperationState.InActive, university.State);
        }

        [Fact]
        [Trait("organize","add_history")]
        public void test_add_history()
        {
            //Given
            var university = UlistFakeBuilder.CreateUniversity();
            string fakeMileStone = MileStone.New.Name;
            string fakeDate = "1999/05";
            string fakeComment = "-";
            //When
            university.AddHistory(fakeMileStone, fakeDate, fakeComment);
            //Then
            Assert.True(university.History.Count() > 0);
        }

        
    }
}