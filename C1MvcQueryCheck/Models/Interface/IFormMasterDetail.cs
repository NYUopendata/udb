using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1MvcQueryCheck.Models.Interface
{
    public interface IFormMasterDetail
    {
        string MasterControllerName { get; }
        bool IsDetialEditForm { get; }
    }
}
