using System.Linq;
using IP.Universities.Domain.Entities;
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
        public void TestName()
        {
        //Given
        
        //When
        
        //Then
        }

        [Fact]
        [Trait("University","CreateNew")]
        public void University_IfCreateNew_ShouldBeReturnNewUniversity()
        {
            //Given
            var category = Category.Public;
            var educationSystem = EducationSystem.Tech;
            string externalId = "0001";
            string statId = "0001";
            string chtName = "測試";
            string engName = "test";
            //When
            var university = University.CreateNew(category, educationSystem
            ,externalId,statId, chtName, engName);
            //Then

            Assert.Equal(category, university.Category);
            Assert.Equal(educationSystem, university.EducationSystem);
            Assert.Equal(externalId, university.ExternalId);
            Assert.Equal(statId, university.StatId);
            Assert.Equal(chtName, university.ChtName);
            Assert.Equal(engName,university.EngName);
            Assert.Equal(UniversityState.Current, university.State);
        }

        [Fact]
        [Trait("University","AddInformation")]
        public void University_IfAddInformation_ShouldBeSuccess()
        {
            //Given
            var university = FakeUniversityBuilder.CreateFakeUniversity();
            string comment = "測試簡史";
            string url = "https://google.com.tw";
            //When
            university.AddNewInformation(comment, url);
            var info = university.Information;
            //Then
            Assert.Equal(university.StatId, info.StatId);
            Assert.Equal(comment, info.Comment);
            Assert.Equal(url, info.Url);
        }

        [Fact]
        [Trait("University","UpdateInformation")]
        public void University_IfUpdateInformation_ShouldBeSuccess()
        {
            //Given
            var university = FakeUniversityBuilder.CreateFakeUniversity();
            string comment = "測試簡史";
            string url = "https://google.com.tw";
            university.AddNewInformation(comment, url);
            string newComment = "測試簡史1";
            string newUrl = "https://google1.com.tw";
            //When
            university.AddNewInformation(newComment, newUrl);
            var info = university.Information;
            //Then
            Assert.Equal(university.StatId, info.StatId);
            Assert.Equal(newComment, info.Comment);
            Assert.Equal(newUrl, info.Url);
        }

        [Fact]
        [Trait("University","AddLocation")]
        public void University_IfAddLocations_ShouldBeSuccess()
        {
            //Given
            var university = FakeUniversityBuilder.CreateFakeUniversity();
            var location = new Location(LocationType.Main, "總校區", "雲林縣", "64002", "斗六市", "大學路一段123號", true);
            //When
            university.AddLocation(location);
            var selectedLocation = university.Locations.Where(x => x.Name == location.Name).FirstOrDefault();
            //Then
            Assert.True(university.Locations.Count() > 0);
            Assert.Equal(university.StatId, selectedLocation.UniversityStatId);
        }      

        [Fact]
        [Trait("University","MergedUniversities")]
        public void University_IfMerge_ShouldBeCreateNewItemAndChangeOldItemState()
        {
            //Given
            var newUniversity = FakeUniversityBuilder.CreateFakeNewMergedUniversity();
            var mergedUniversities = FakeUniversityBuilder.CreateFakeMergedUniversities();
            //When
            var finishMerged = newUniversity.Merge(mergedUniversities.ToArray());
            
            //Then
            Assert.True(finishMerged.All(x=>x.ParentId == newUniversity.UniversityKey));
            Assert.True(finishMerged.All(x => x.State == UniversityState.Mergered));
        }

        [Fact]
        [Trait("University","Reorganize")]
        public void University_IfRecode_ShouldBeCreateNewItemAndChangeOldItemState()
        {
            //Given
            var university = FakeUniversityBuilder.CreateFakeNewReorganizedUniversity();
            var newUniversity = new University(Category.Private, EducationSystem.Tech
            , "5064", "1081", "東方學校財團法人東方設計大學");
            //When
            university.Reorganize(newUniversity);
            //Then
            Assert.Equal(newUniversity.UniversityKey, university.ParentId);
            Assert.Equal(UniversityState.Reorganized, university.State);
        }

        [Fact]
        [Trait("University","Rename")]
        public void University_IfRename_ShouldBeChangeName()
        {
            //Given
            var university = FakeUniversityBuilder.CreateFakeUniversity();
            string newName = "國立測試大學";
            //When
            university.Rename(newName);
            //Then
            Assert.Equal(newName, university.ChtName);
        }

        [Fact]
        [Trait("University","Recode")]
        public void University_IfRecode_ShouldBeChangeStatId()
        {
            //Given
            var university = FakeUniversityBuilder.CreateFakeUniversity();
            string newStatId = "A001";
            //When
            university.Recode(newStatId);
            //Then
            Assert.Equal(newStatId, university.StatId);
        }

        [Fact]
        [Trait("University","Close")]
        public void University_IfClose_ShouldBeChangeState()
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