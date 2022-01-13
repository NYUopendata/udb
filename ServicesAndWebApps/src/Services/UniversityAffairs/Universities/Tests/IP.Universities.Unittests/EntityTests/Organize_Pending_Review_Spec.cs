using System;
using IP.Universities.Domain.AggregateModels.Shared;
using IP.Universities.Domain.AggregateModels.UlistAggregate;
using IP.Universities.Domain.Exceptions;
using IP.Universities.Unittests.Builder;
using Xunit;

namespace IP.Universities.Unittests.EntityTests
{
    public class Organize_Pending_Review_Spec
    {
        [Fact]
        [Trait("organize","send_to_review")]
        public void test_send_to_review()
        {
            //Given
            var university = UlistFakeBuilder.CreateUniversity();
            //When
            university.RequestToPublish();
            //Then
            Assert.Equal(OperationState.PendingforReview, university.State);
        }

        [Fact]
        [Trait("organize","without_stat_id")]
        public void test_throw_when_review_without_Stat_id()
        {
            //Given
            var university = Organize.New("109",
            ExternalId.NoId(),null,
            Category.Public.Name,
            EducationSystem.Regular.Name,
            ChtName.FromString("測試"),EngName.NoName(),
            WebAddress.NoUrl(),Comment.NoComment());
            Action error = () => university.RequestToPublish();
            //When
            var ex = Assert.Throws<InvalidOperationStateException>(error);
            //Then
            Assert.NotNull(ex);
            Assert.Contains("Post-checks failed in state", ex.Message);
        }

        [Fact]
        [Trait("organize","without_chtname")]
        public void test_throw_when_review_without_chtName()
        {
            //Given
            var university = Organize.New("109",
            ExternalId.NoId(),StatId.University("0001"),
            Category.Public.Name,
            EducationSystem.Regular.Name,
            ChtName.NoName(),EngName.NoName(),
            WebAddress.NoUrl(),Comment.NoComment());
            Action error = () => university.RequestToPublish();
            //When
            var ex = Assert.Throws<InvalidOperationStateException>(error);
            //Then
            Assert.NotNull(ex);
            Assert.Contains("Post-checks failed in state", ex.Message);
        }

        [Fact]
        [Trait("organize","without_url")]
        public void test_throw_when_review_without_url()
        {
            //Given
            var university = Organize.New("109",
            ExternalId.NoId(),StatId.University("0001"),
            Category.Public.Name,
            EducationSystem.Regular.Name,
            ChtName.FromString("測試"),EngName.NoName(),
            WebAddress.FromString(""),Comment.NoComment());
            Action error = () => university.RequestToPublish();
            //When
            var ex = Assert.Throws<InvalidOperationStateException>(error);
            //Then
            Assert.NotNull(ex);
            Assert.Contains("Post-checks failed in state", ex.Message);
        }

        [Fact]
        [Trait("organize","without_comment")]
        public void test_throw_when_review_without_comment()
        {
            //Given
            var university = Organize.New("109",
            ExternalId.NoId(),StatId.University("0001"),
            Category.Public.Name,
            EducationSystem.Regular.Name,
            ChtName.FromString("測試"),EngName.NoName(),
            WebAddress.NoUrl(),Comment.FromString(""));
            Action error = () => university.RequestToPublish();
            //When
            var ex = Assert.Throws<InvalidOperationStateException>(error);
            //Then
            Assert.NotNull(ex);
            Assert.Contains("Post-checks failed in state", ex.Message);
        }
    }
}