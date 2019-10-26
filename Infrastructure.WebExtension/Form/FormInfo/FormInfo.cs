using Infrastructure.WebExtension.Form.FormInfo.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.WebExtension.Form.FormInfo
{
    public class BaseFormInfo : IEditFormInfo
    {
        public string ControllerName { get; set; }

        public string FormName { get; set; }

        public string DisplayForm { get; set; }

        public string FilterForm { get; set; }

        public string AddNewForm { get; set; }

        public string EditForm { get; set; }

        public string DeleteForm { get; set; }

        public string RptType { get; set; }
    }
}