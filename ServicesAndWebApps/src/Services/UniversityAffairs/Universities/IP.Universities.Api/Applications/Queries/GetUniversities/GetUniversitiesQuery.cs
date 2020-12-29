using IP.Universities.Domain.Entities;

namespace IP.Universities.Api.Applications.Queries.GetUniversities
{
    public class GetUniversitiesQuery
    {
        public string Category { get; set; }
        public string EducationSystem { get; set; }
        public string UniversityState { get; set; }
        public string StatId{ get; set; }
    }
}