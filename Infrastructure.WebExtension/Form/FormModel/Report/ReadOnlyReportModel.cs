using Infrastructure.UI.Pagination;
using Infrastructure.WebExtension.Form.FormModel.Report.Interface;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.WebExtension.Form.FormModel.Report
{
    public class ReadOnlyReportModel<TViewModel> : IReadOnlyReportModel<TViewModel>
    {
        private IPagination<TViewModel> _DataList;

        public IPagination<TViewModel> DataList
        {
            get { return _DataList; }
            set
            {
                _DataList = value;
                if (_DataList != null)
                {
                    this.PageNumber = _DataList.PageNumber;
                    this.PageSize = _DataList.PageSize;
                }
            }
        }

        public TViewModel Entity { get; set; }
        public IDefinitionCollection DefinitionCollection { get; set; }

        public string ControllerName { get; set; }

        public string RptType { get; set; }

        public string FormName { get; set; }

        public string DisplayForm { get; set; }

        public string FilterForm { get; set; }

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string PrimaryKey { get; set; }
        public string MasterPrimaryKey { get; set; }
        public string DetialPrimaryKey { get; set; }
        public Dictionary<string, object> ValueList { get; set; }
        public string FilterParameters { get; set; }
    }
}