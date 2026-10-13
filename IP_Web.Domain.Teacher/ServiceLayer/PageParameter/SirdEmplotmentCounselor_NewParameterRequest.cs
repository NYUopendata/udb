using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Teacher.ServiceLayer.PageParameter
{
    public class SirdEmplotmentCounselor_NewParameterRequest : ParameterRequest
    {
        public string[] Year { get; set; }
        public string[] Semester { get; set; }
        public string[] BuildType { get; set; }
        public string[] UniversityType { get; set; }
        public string[] UniversityList { get; set; }
        public string UniversityKey { get; set; }
        public string IscedId { get; set; }
        public string EduSystemId { get; set; }
        public string UniversityId { get; set; }
    }
}