using Infrastructure.Form.Interface;
using Infrastructure.UI.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Form.FormModel
{
    public class ReadOnlyFormModel<TViewModel> : IFormData<TViewModel>, IReadOnlyFormInfo, IFormDataRequest
    {
        public ReadOnlyFormModel()
        {
            ValueList = new Dictionary<string, object>();
        }

        public IPagination<TViewModel> DataList { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public TViewModel Entity { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public string ControllerName { get; set; }

        public string RptType { get; set; }

        public string FormName { get; set; }

        public string DisplayForm { get; set; }

        public string FilterForm { get; set; }

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string PrimaryKey { get; set; }
        public Dictionary<string, object> ValueList { get; set; }
        public string FilterParameters { get; set; }
    }
}