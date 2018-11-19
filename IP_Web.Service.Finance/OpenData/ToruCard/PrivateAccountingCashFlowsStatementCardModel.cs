using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.ReportBase.ToruCard;
namespace IP_Web.Service.Finance.OpenData.ToruCard
{
    public class PrivateAccountingCashFlowsStatementCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }
        /// <summary>
        /// 可用資金
        /// </summary>
        public decimal AvailableFunds { get; set; }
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