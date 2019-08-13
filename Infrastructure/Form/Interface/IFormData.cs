using Infrastructure.UI.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Form.Interface
{
    public interface IFormData<TViewModel>
    {
        IPagination<TViewModel> DataList { get; set; }
        TViewModel Entity { get; set; }
    }
}