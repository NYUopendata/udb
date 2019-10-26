using Infrastructure.UI.Pagination;
using IP_Web.Domain.Entities.ReportDefinition;
using IP_Web.ReportBase.Interface;
using System.Collections.Generic;

namespace IP_Web.ReportBase.FormModel
{
    public class FormModel<T> : IFormModel<T>
    {
        public FormModel()
        {
            ValueList = new Dictionary<string, object>();
            //FormArgument = new FormInfo();
            //ViewParameter = new FormParameter();
        }

        private IPagination<T> _DataList;

        public IPagination<T> DataList
        {
            get { return _DataList; }
            set
            {
                _DataList = value;
                if (_DataList != null)
                {
                    this.PageNumber = _DataList.PageNumber;
                    this.PageSize = _DataList.PageSize;
                    // DO SOMETHING HERE
                }
            }
        }

        public IDefinitionCollection DefinitionCollection { get; set; }

        public T Entity
        { get; set; }

        public string DeleteForm { get; set; }

        public string DisplayForm { get; set; }

        public string FilterForm { get; set; }

        public string AddNewForm { get; set; }

        public string EditForm { get; set; }

        public string FormName { get; set; }

        public string ControllerName { get; set; }

        public bool IsDetialEditForm { get; set; }

        public string PrimaryKey { get; set; }

        public string MasterPrimaryKey { get; set; }

        public string DetialPrimaryKey { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public Dictionary<string, object> ValueList { get; set; }

        public string FilterParameters { get; set; }

        public string RptType { get; set; }
    }
}