using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ToruCard
{
    public class SirdIntellectualPropertyUseCardModel : CardModel
    {
        public int Year;
        public decimal ShouldPay;
        public decimal NoNeedToPay;
        public string Definition;
    }
}