using IP_Web.Extension.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C1MvcQueryCheck.Models.Interface
{
    public interface IFormData<T>
    {
        IPagination<T> DataList { get; set; }

        T Entity { get; set; }
    }
}
