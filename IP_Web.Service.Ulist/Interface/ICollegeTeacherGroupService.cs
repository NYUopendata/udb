using IP_Web.DataAccess.IP;
using IP_Web.Domain.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.Ulist.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Ulist.Interface
{
    public interface ICollegeTeacherGroupService : IService<CollegeTeacherGroupViewModel, SYS_B_COL_TEA, ICollegeTeacherGroup>, IServiceLog<CollegeTeacherGroupViewModel, SYS_B_COL_TEA_LOG>
    {
    }
}
