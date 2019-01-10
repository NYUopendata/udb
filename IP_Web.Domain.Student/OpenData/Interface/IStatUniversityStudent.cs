using IP_Web.Damain.Repository.Interface;
using IP_Web.DataAccess.Heip;

namespace IP_Web.Domain.Student.OpenData.Interface
{
    public interface IStatUniversityStudent :
        IReadOnlyRepository<OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW>
    {
    }
}