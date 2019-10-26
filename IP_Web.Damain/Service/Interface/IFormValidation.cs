using Infrastructure.Helper.Result.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Service.Interface
{
    public interface IFormValidation
    {
        bool Check(ref IResult Result);

        bool IsExists(string key);
    }
}