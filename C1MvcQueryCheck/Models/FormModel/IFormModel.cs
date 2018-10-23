using C1MvcQueryCheck.Models.DataRequest;
using C1MvcQueryCheck.Models.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1MvcQueryCheck.Models.FormModel
{
    public interface IFormModel<T> : IFormData<T>, IFormInfo, IFormDataRequest
    {

    }
}
