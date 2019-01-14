using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.ToruCard;
namespace IP_Web.Domain.Teacher.ServiceLayer.ToruCard
{
    public class StatPartTimeTeacherCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }
        /// <summary>
        /// 加總數
        /// </summary>
        public int Total { get; set; }
        /// <summary>
        /// 定義
        /// </summary>
        public string Definition { get; set; }
    }
}