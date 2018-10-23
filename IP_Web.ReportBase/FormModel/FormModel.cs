using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.Interface;
using IP_Web.ReportBase.SelectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.ReportBase.DataRequest;

namespace IP_Web.ReportBase.FormModel
{


    public class FormModel<T> : IFormModel<T>
    {
        public FormModel()
        {
            _ValueList = new Dictionary<string, object>();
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
        public T Entity { get; set; }
        //public FormInfo FormArgument { get; set; }
        //public IFormParameter ViewParameter { get; set; }
        private string _ControllerName;
        private string _FormName;
        private bool _IsDetialEditForm;
        private string _EditForm;
        private string _DisplayForm;
        private string _FilterForm;
        private string _DeleteForm;
        private string _AddNewForm;
        private string _PrimaryKey;
        private string _MasterPrimaryKey;
        private string _DetialPrimaryKey;
        private int _PageNumber;
        private int _PageSize;
        private Dictionary<string, object> _ValueList;
        public string DeleteForm
        {
            get
            {
                return _DeleteForm;
            }
            set
            {
                _DeleteForm = value;
            }
        }

        public string DisplayForm
        {
            get
            {
                return _DisplayForm;
            }
            set
            {
                _DisplayForm = value;
            }
        }

        public string FilterForm
        {
            get
            {
                return _FilterForm;
            }
            set
            {
                _FilterForm = value;
            }
        }

        public string AddNewForm
        {
            get
            {
                return _AddNewForm;
            }
            set
            {
                _AddNewForm = value;
            }
        }

        public string EditForm
        {
            get
            {
                return _EditForm;
            }
            set
            {
                _EditForm = value;
            }
        }

        public string FormName
        {
            get
            {
                return _FormName;
            }
            set
            {
                _FormName = value;
            }
        }

        public string ControllerName
        {
            get
            {
                return _ControllerName;
            }
            set
            {
                _ControllerName = value;
            }
        }

        public bool IsDetialEditForm
        {
            get
            {
                return _IsDetialEditForm;
            }
            set
            {
                _IsDetialEditForm = value;
            }
        }

        public string PrimaryKey
        {
            get
            {
                return _PrimaryKey;
            }
            set
            {
                _PrimaryKey = value;
            }
        }
        public string MasterPrimaryKey
        {
            get
            {
                return _MasterPrimaryKey;
            }
            set
            {
                _MasterPrimaryKey = value;
            }
        }

        public string DetialPrimaryKey
        {
            get
            {
                return _DetialPrimaryKey;
            }
            set
            {
                _DetialPrimaryKey = value;
            }
        }
        public int PageNumber
        {
            get
            {
                return _PageNumber;
            }
            set
            {
                _PageNumber = value;
            }
        }

        public int PageSize
        {
            get
            {
                return _PageSize;
            }
            set
            {
                _PageSize = value;
            }
        }

        public Dictionary<string, object> ValueList
        {
            get
            {
                return _ValueList;
            }
            set
            {
                _ValueList = value;
            }
        }

        private string _FilterParameters;


        public string FilterParameters
        {
            get
            {
                return _FilterParameters;
            }
            set
            {
                _FilterParameters = value;
            }
        }

        private string _RptType;
        public string RptType
        {
            get
            {
                return _RptType;
            }
            set
            {
                _RptType = value;
            }
        }
    }
}
