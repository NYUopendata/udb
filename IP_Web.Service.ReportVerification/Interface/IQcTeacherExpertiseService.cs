using IP_Web.Domain.Service.Interface;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;

namespace IP_Web.Service.ReportVerification.Interface
{
    public interface IQcTeacherExpertiseService : IService<QcTeacherExpertiseViewModel, QC_TEACHER_EXPERTISE, IQcTeacherExpertise>
    {
    }
}