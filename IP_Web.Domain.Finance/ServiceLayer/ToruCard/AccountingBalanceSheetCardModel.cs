using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.ToruCard;

namespace IP_Web.Domain.Finance.ServiceLayer.ToruCard
{
    public class AccountingBalanceSheetCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 負債佔資產比率
        /// </summary>
        public decimal DebtsRatio { get; set; }

        /// <summary>
        /// 定義
        /// </summary>
        public string Definition { get; set; }
    }
}