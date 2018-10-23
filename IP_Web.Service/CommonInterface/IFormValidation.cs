using IP_Web.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.CommonInterface
{
    public interface IFormValidation
    {
        private bool Check(ref IResult Result);
        bool IsExists(string key);
    }
}
