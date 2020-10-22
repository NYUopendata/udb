using IP_Web.Domain.Service.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.Interface
{
    public interface ISirdFullTeacherArrearsService : IReadOnlyReportService<SirdFullTeacherArrearsViewModel>, IReportTourCard<SirdFullTeacherArrearsViewModel>
    {
    }
}
