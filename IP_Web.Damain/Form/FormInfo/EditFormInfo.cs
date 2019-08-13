using IP_Web.Domain.Form.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Form.FormInfo
{
    public class EditFormInfo : IEditFormInfo, IReadOnlyFormInfo
    {
        public string ControllerName { get; }

        public string RptType { get; }

        public string FormName { get; }

        public string DisplayForm { get; }

        public string FilterForm { get; }

        public string AddNewForm { get; }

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