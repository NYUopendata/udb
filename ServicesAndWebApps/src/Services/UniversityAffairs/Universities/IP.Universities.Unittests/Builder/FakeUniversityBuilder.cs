using System.Collections.Generic;
using IP.Universities.Domain.Entities;

namespace IP.Universities.Unittests.Builder
{
    public class FakeUniversityBuilder
    {
        public static University CreateFakeUniversity()
        {
            return new University(Category.Public, EducationSystem.Regular, "0001", "0001", "國立政治大學");
        }

        public static University CreateFakeNewReorganizedUniversity()
        {
            return new University(Category.Private, EducationSystem.Tech, "1184", "5064", "東方設計學院");
        }

        public static University CreateFakeNewMergedUniversity()
        {
            var university =new University(Category.Public, EducationSystem.Tech, "0053", "1025", "國立高雄科技大學");
            university.UniversityKey = "20201220Tech0053";
            return university;
        }

        public static ICollection<University> CreateFakeMergedUniversities()
        {
            return new List<University>()
            {
                new University(Category.Public, EducationSystem.Tech, "0034", "1003", "國立高雄海洋科技大學"),
                new University(Category.Public, EducationSystem.Tech, "0026", "1008", "國立高雄第一科技大學"),
                new University(Category.Public, EducationSystem.Tech, "0027", "1013", "國立高雄應用科技大學"),
            };
        }
    }
}