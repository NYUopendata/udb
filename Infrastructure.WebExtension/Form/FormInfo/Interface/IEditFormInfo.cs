using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.WebExtension.Form.FormInfo.Interface
{
    public interface IEditFormInfo : IFilterFormInfo
    {
        string AddNewForm { get; }

        /// <summary>
        /// 修改頁面
        /// </summary>
        string EditForm { get; }

        /// <summary>
        /// 刪除頁面
        /// </summary>
        string DeleteForm { get; }
    }
}