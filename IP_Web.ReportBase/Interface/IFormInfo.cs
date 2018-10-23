using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.Interface
{
    public interface IFormInfo
    {
        /// <summary>
        /// 控制器名稱
        /// </summary>
        string ControllerName { get; }
        /// <summary>
        /// 表冊種類
        /// </summary>
        string RptType { get; }
        /// <summary>
        /// 功能名稱
        /// </summary>
        string FormName { get; }
        /// <summary>
        /// 顯示頁面
        /// </summary>
        string DisplayForm { get; }
        /// <summary>
        /// 新增頁面
        /// </summary>
        /// 
        string FilterForm { get; }

    }



}
