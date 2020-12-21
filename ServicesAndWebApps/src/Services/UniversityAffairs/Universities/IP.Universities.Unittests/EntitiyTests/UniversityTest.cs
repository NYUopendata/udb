using System.Linq;
using IP.Universities.Domain.Entities;
using IP.Universities.Unittests.Builder;
using Xunit;

namespace IP.Universities.Unittests.EntitiyTests
{
    public class UniversityTest
    {
        public UniversityTest()
        {

        }

        [Fact]
        [Trait("University","ChangeState")]
        public void University_IfChangeState_ShouldBeChange()
        {
            //Given
            var university = FakeUniversityBuilder.CreateFakeUniversity();
            var changeState = UniversityState.Close;
            //When
            university.ChangeState(changeState);
            //Then
            Assert.Equal(changeState, university.State);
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
            , "5064", "1081", "東方學校財團法人東方設計大學", UniversityState.Current);
            //When
            university.Reorganize(newUniversity);
            //Then
            Assert.Equal(newUniversity.UniversityKey, university.ParentId);
            Assert.Equal(UniversityState.Reorganized, university.State);
        }
    }
}