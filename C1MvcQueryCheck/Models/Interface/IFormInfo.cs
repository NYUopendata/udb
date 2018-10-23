using C1MvcQueryCheck.Models;
using IP_Web.Extension.Pagination;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.BaseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace C1MvcQueryCheck.Models.Interface
{
    public interface IFormInfo
    {
        /// <summary>
        /// 控制器名稱
        /// </summary>
        string ControllerName { get;}
        /// <summary>
        /// 功能名稱
        /// </summary>
        string FormName { get;}
        /// <summary>
        /// 顯示頁面
        /// </summary>
        string DisplayForm { get;}
        /// <summary>
        /// 新增頁面
        /// </summary>
        string AddNewForm { get;}
        /// <summary>
        /// 修改頁面
        /// </summary>
        string EditForm { get;}
        /// <summary>
        /// 刪除頁面
        /// </summary>
        string DeleteForm { get;}

    }
}