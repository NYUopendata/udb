using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Models.CardModel.Finance
{
    public class AccountingFinanceUrlCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }
        /// <summary>
        /// 定義
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 參數
        /// </summary>
        public string ParameterRequest { get; set; }
    }
}