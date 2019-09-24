using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.Finance.ServiceLayer.ToruCard
{
    public class AccountingFinanceUrlCardModel : StatCardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 定義
        /// </summary>
        public string Url { get; set; }
    }
}