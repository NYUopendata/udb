using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.Interface
{
    public class FormInfo : IEditFormInfo
    {
        private string _ControllerName;

        private string _FormName;
        private string _DisplayForm;
        private string _FilterForm;
        private string _AddNewForm;
        private string _EditForm;
        private string _DeleteForm;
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
