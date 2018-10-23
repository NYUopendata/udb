using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.BaseInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.BaseInterface
{
    public interface IFormValidation
    {
        bool Check(ref IResult Result);
        bool IsExists(string key);
    }
}
