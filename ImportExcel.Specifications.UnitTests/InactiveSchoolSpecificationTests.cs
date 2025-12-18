using ImportExcel.Queries;
using ImportExcel.Specifications;
using ImportExcel.UlistInputModel.Domain.Entities;
using NSubstitute;
using Xunit;

namespace ImportExcel.Specifications.UnitTests
{
    public class InactiveSchoolSpecificationTests
    {
        [Fact]
        public void UsesQueryService()
        {
            var queryService = Substitute.For<IUniversityQueryService>();
            var spec = new InactiveSchoolSpecification<DummyUniversity>(queryService, x => x.Id);

            var entity = new DummyUniversity { Id = "001" };
            queryService.Find("001", true).Returns(new UniversityViewModel("", "", "key", "001", "Test", "N", "CURRENT"));

            Assert.True(spec.IsSatisfiedBy(entity));

            queryService.Find("002", true).Returns((UniversityViewModel)null);
            Assert.False(spec.IsSatisfiedBy(new DummyUniversity { Id = "002" }));
            Assert.False(spec.IsSatisfiedBy(new DummyUniversity { Id = string.Empty }));
            Assert.False(spec.IsSatisfiedBy((DummyUniversity)null));
        }

        private class DummyUniversity
        {
            public string Id { get; set; }
        }
    }
}
