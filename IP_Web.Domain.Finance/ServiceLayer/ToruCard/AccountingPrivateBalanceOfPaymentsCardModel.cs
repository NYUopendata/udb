using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.ToruCard
{
    public class AccountingPrivateBalanceOfPaymentsCardModel : CardModel
    {
        public int Year;
        public decimal Income;
        public decimal Expenditure;
        public decimal Surplus;
        public string AccumulatedSurplus;
        public string Definition;
    }
}