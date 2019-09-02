using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ToruCard
{
    public class AccountingPublicFinanceRatioCardModel : CardModel
    {
        public int Year;
        public decimal TotalRevenueRatio;
        public decimal DebtRatio;
        public decimal QuickRatio;
        public decimal CashFlowRatio;
        public string Definition;
    }
}