using C1MvcQueryCheck.Models.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace C1MvcQueryCheck.Models.FormModel
{
    public class FormInfo : IFormInfo
    {
        private string _ControllerName;
        private string _FormName;
        private string _DisplayForm;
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
    }
}