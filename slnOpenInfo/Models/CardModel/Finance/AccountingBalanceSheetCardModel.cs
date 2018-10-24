using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Models.CardModel.Finance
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
        /// <summary>
        /// 參數
        /// </summary>
        public string ParameterRequest { get; set; }
    }
}