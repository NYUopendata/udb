using Infrastructure.UI.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.Interface
{
    public interface IFormData<T>
    {
        IPagination<T> DataList { get; set; }
        T Entity { get; set; }
    }
}