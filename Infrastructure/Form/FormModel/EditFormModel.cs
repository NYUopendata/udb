using Infrastructure.Form.Interface;
using Infrastructure.UI.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Form.FormModel
{
    public class EditFormModel<TViewModel> : IFormData<TViewModel>, IEditFormInfo, IReadOnlyFormInfo, IFormDataRequest
    {
        public IPagination<TViewModel> DataList { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public TViewModel Entity { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public string AddNewForm => throw new NotImplementedException();

        public string EditForm => throw new NotImplementedException();

        public string DeleteForm => throw new NotImplementedException();

        public string ControllerName => throw new NotImplementedException();

        public string RptType => throw new NotImplementedException();

        public string FormName => throw new NotImplementedException();

        public string DisplayForm => throw new NotImplementedException();

        public string FilterForm => throw new NotImplementedException();

        public int PageNumber { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int PageSize { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string PrimaryKey { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Dictionary<string, object> ValueList { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string FilterParameters { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}