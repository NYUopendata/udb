using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportVerification.Interface
{
    public interface IQcTExpertiseError : IRepository<QCT_EXPERTISE_ERROR>
    {
    }

    public interface IQcTExpertiseErrorLog : IRepository<QCT_EXPERTISE_ERROR_LOG>
    {
    }
}
