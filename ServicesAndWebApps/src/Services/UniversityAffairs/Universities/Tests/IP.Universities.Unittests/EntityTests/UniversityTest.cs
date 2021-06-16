using System.Linq;
using IP.Universities.Domain.AggregateModels;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;
using IP.Universities.Unittests.Builder;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class UniversityTest
    {
        public UniversityTest()
        {

        }


        [Fact]
        [Trait("university","CreateNew")]
        public void test_create_new_university()
        {
            //Given
            var category = Category.Public;
            var educationSystem = EducationSystem.Tech;
            string statId = "0001";
            string chtName = "測試";
            string engName = "test";
            //When
            var university = University.New(category,
                educationSystem,
                statId,
                ChtName.FromString(chtName),
                EngName.FromString(engName));
            //Then
            Assert.NotNull(university);
            Assert.Equal(category, university.Category);
            Assert.Equal(educationSystem, university.EducationSystem);
            Assert.Equal(statId, university.StatId);
            Assert.Equal(chtName, university.ChtName);
            Assert.Equal(engName,university.EngName);
            Assert.Equal(UniversityState.Current, university.State);
        }

        // [Fact]
        // [Trait("university","AddInformation")]
        // public void University_IfAddInformation_ShouldBeSuccess()
        // {
        //     //Given
        //     var university = FakeUniversityBuilder.CreateFakeUniversity();
        //     string comment = "測試簡史";
        //     string url = "https://google.com.tw";
        //     //When
        //     university.AddNewInformation(comment, url);
        //     var info = university.Information;
        //     //Then
        //     Assert.Equal(university.StatId, info.StatId);
        //     Assert.Equal(comment, info.Comment);
        //     Assert.Equal(url, info.Url);
        // }

        // [Fact]
        // [Trait("university","UpdateInformation")]
        // public void University_IfUpdateInformation_ShouldBeSuccess()
        // {
        //     //Given
        //     var university = FakeUniversityBuilder.CreateFakeUniversity();
        //     string comment = "測試簡史";
        //     string url = "https://google.com.tw";
        //     university.AddNewInformation(comment, url);
        //     string newComment = "測試簡史1";
        //     string newUrl = "https://google1.com.tw";
        //     //When
        //     university.AddNewInformation(newComment, newUrl);
        //     var info = university.Information;
        //     //Then
        //     Assert.Equal(university.StatId, info.StatId);
        //     Assert.Equal(newComment, info.Comment);
        //     Assert.Equal(newUrl, info.Url);
        // }

        // [Fact]
        // [Trait("university","AddLocation")]
        // public void University_IfAddLocations_ShouldBeSuccess()
        // {
        //     //Given
        //     var university = FakeUniversityBuilder.CreateFakeUniversity();
        //     var location = new Location(LocationType.Main, "總校區", "雲林縣", "64002", "斗六市", "大學路一段123號", true);
        //     //When
        //     university.AddLocation(location);
        //     var selectedLocation = university.Locations.Where(x => x.Name == location.Name).FirstOrDefault();
        //     //Then
        //     Assert.True(university.Locations.Count() > 0);
        //     Assert.Equal(university.StatId, selectedLocation.UniversityStatId);
        // }

        [Fact]
        [Trait("university","source_binding")]
        public void test_binding_data_source_then_externalId_should_be_have_value()
        {
            //Given
            var university = FakeUniversityBuilder.CreateFakeUniversity();
            string fakeSourceId = "hedb-0001";
            //When
            university.SourceBinding(fakeSourceId);
            //Then
            Assert.Equal(fakeSourceId, university.ExternalId);
        }

        [Fact]
        [Trait("university","merge")]
        public void test_merge_with_another_university_then_state_should_be_Merged()
        {
            var originUniversity = FakeUniversityBuilder.CreateFakeNewMergedUniversity();
            var newUniversity = University.New(
                Category.Private,
                EducationSystem.Tech,
                "9999",
                ChtName.FromString("測試大學"),
                EngName.FromString("test-university"));
            //When
            originUniversity.MergeWith(newUniversity);
            
            //Then
            Assert.Equal(newUniversity.UniversityKey,originUniversity.ParentId);
            Assert.Equal(UniversityState.Mergered,originUniversity.State);
        }

        [Fact]
        [Trait("university","reorganize")]
        public void test_reorganize_then_state_should_be_Reorganize()
        {
            //Given
            var originUniversity = FakeUniversityBuilder.CreateFakeNewReorganizedUniversity();
            var newUniversity = University.New(
                Category.Private,
                EducationSystem.Tech,
                "1081",
                ChtName.FromString("東方學校財團法人東方設計大學"),
                EngName.FromString("test-university"));
            //When
            originUniversity.ReorganizeTo(newUniversity);
            //Then
            Assert.Equal(newUniversity.UniversityKey, originUniversity.ParentId);
            Assert.Equal(UniversityState.Reorganized, originUniversity.State);
        }

        [Fact]
        [Trait("university","rename")]
        public void test_update_university_name()
        {
            //Given
            var university = FakeUniversityBuilder.CreateFakeUniversity();
            string newName = "國立測試大學";
            string newEngName = "National test university";
            //When
            university.UpdateName(newName,newEngName);
            //Then
            Assert.Equal(newName, university.ChtName);
            Assert.Equal(newEngName, university.EngName);
        }

        [Fact]
        [Trait("university","update_stat_id")]
        public void test_recode_when_parentid_is_null_then_state_should_be_current()
        {
            //Given
            var university = FakeUniversityBuilder.CreateFakeUniversity();
            string newStatId = "1111";
            //When
            university.Recode(newStatId);
            //Then
            Assert.Equal(newStatId, university.StatId);
            Assert.Equal(UniversityState.Current, university.State);
        }

        [Fact]
        [Trait("university","recode")]
        public void test_recode_then_state_should_be_recode()
        {
            //Given
            var originUniversity = FakeUniversityBuilder.CreateFakeUniversity();
            string originStatId = originUniversity.StatId;
            string newStatId = "1111";
            string fakeParentId = "fake_university_key";
            //When
            originUniversity.Recode(newStatId,fakeParentId);
            //Then
            Assert.True(originUniversity.StatId == originStatId);
            Assert.Equal(fakeParentId, originUniversity.ParentId);
            Assert.Equal(UniversityState.Recode, originUniversity.State);
        }

        [Fact]
        [Trait("university","close")]
        public void test_close_the_university()
        {
            //Given
            var university = FakeUniversityBuilder.CreateFakeUniversity();
            var changeState = UniversityState.Close;
            //When
            university.Close();
            //Then
            Assert.Equal(changeState, university.State);
        }
    }
}