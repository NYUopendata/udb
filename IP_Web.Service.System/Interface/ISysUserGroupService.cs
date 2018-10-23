using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.Interface
{
    public interface ISysUserGroupService : IService<SysUserGroupViewModel, SYS_B_USER_GROUP, ISysUserGroup>
    {
        Task<List<SysUserAuthorizedFunctionViewModel>> GetAuthorizedGroupFunctionList(Expression<Func<SYS_B_USER_GROUP, bool>> whereCondition);
    }
}
