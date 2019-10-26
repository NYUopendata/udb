using Infrastructure.UI.Pagination;
using Infrastructure.WebExtension.Form.FormModel.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.WebExtension.Form.FormModel
{
    public class EditFormModel<TViewModel> : IEditFormModel<TViewModel>
    {
        public IPagination<TViewModel> DataList { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public TViewModel Entity { get; set; }

        public string AddNewForm => throw new NotImplementedException();

        public string EditForm => throw new NotImplementedException();

        public string DeleteForm => throw new NotImplementedException();

        public string ControllerName { get; set; }

        public string RptType { get; set; }

        public string FormName { get; set; }

        public string DisplayForm { get; set; }

        public string FilterForm { get; set; }

        public int PageNumber { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int PageSize { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string PrimaryKey { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Dictionary<string, object> ValueList { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string FilterParameters { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string MasterPrimaryKey { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string DetialPrimaryKey { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}