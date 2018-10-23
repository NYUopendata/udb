using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.System.Interface
{
    public interface IAccountingWeb : IRepository<ACCOUNTING_WEB_ADDRESS>
    {

    }

    public interface IAccountingWebLog : IRepository<ACCOUNTING_WEB_ADDRESS_LOG>
    {
    }
}
