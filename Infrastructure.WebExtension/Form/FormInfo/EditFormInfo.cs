using Infrastructure.WebExtension.Form.FormInfo.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.WebExtension.Form.FormInfo
{
    public class EditFormInfo : IEditFormInfo, IReadOnlyFormInfo
    {
        public string ControllerName { get; set; }

        public string RptType { get; set; }

        public string FormName { get; set; }

        public string DisplayForm { get; set; }

        public string FilterForm { get; set; }

        public string AddNewForm { get; set; }

        /// <summary>
        /// 修改頁面
        /// </summary>
        public string EditForm { get; }

        /// <summary>
        /// 刪除頁面
        /// </summary>
        public string DeleteForm { get; }
    }
}