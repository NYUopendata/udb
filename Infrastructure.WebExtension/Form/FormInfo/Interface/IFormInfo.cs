using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.WebExtension.Form.FormInfo.Interface
{
    public interface IFormInfo
    {
        /// <summary>
        /// 控制器名稱
        /// </summary>
        string ControllerName { get; set; }

        /// <summary>
        /// 表冊種類
        /// </summary>
        string RptType { get; set; }

        /// <summary>
        /// 功能名稱
        /// </summary>
        string FormName { get; set; }

        /// <summary>
        /// 顯示頁面
        /// </summary>
        string DisplayForm { get; set; }

        /// <summary>
        /// 新增頁面
        /// </summary>
        ///
        string FilterForm { get; set; }
    }
}