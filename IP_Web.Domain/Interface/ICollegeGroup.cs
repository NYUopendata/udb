using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Interface
{
    public interface ICollegeGroup: IRepository<SYS_B_COLLEGE_GROUP>
    {
    }

    public interface ICollegeGroupLog : IRepository<SYS_B_COLLEGE_GROUP_LOG>
    {

    }
}
