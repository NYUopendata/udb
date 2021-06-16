using System.Collections.Generic;
using IP.Universities.Domain.AggregateModels;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;

namespace IP.Universities.Unittests.Builder
{
    public class FakeUniversityBuilder
    {
        public static University CreateFakeUniversity()
        {
            return University.New(
                Category.Public,
                EducationSystem.Regular,
                "0001",
                ChtName.FromString("國立政治大學"),
                EngName.FromString("National Chengchi University"));
        }

        public static University CreateFakeNewReorganizedUniversity()
        {
            return University.New(
                Category.Private,
                EducationSystem.Tech,
                "1184",
                ChtName.FromString("東方設計學院"),
                EngName.FromString("tungfang design institute")   
            );
        }

        public static University CreateFakeNewMergedUniversity()
        {
            var university =University.New(
                Category.Public,
                EducationSystem.Tech,
                "1025",
                ChtName.FromString("國立高雄科技大學"),
                EngName.FromString("National Kaohsiung University of Science and Technology"));
            return university;
        }

        public static ICollection<University> CreateFakeMergedUniversities()
        {
            return new List<University>()
            {
                University.New(Category.Public,
                    EducationSystem.Tech,
                    "0034",
                    ChtName.FromString("國立高雄海洋科技大學"),
                    EngName.FromString("National Kaohsiung Marine University")),
                University.New(
                    Category.Public,
                    EducationSystem.Tech,
                    "0026",
                    ChtName.FromString("國立高雄第一科技大學"),
                    EngName.FromString("National Kaohsiung First University of Science and Technology")),
                University.New(
                    Category.Public,
                    EducationSystem.Tech,
                    "0027",
                    ChtName.FromString("國立高雄應用科技大學"),
                    EngName.FromString("National Kaohsiung University of Applied Science")),
            };
        }
    }
}