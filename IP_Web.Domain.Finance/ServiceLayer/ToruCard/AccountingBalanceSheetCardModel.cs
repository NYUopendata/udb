using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Finance.ServiceLayer.ToruCard
{
    public class AccountingBalanceSheetCardModel : StatCardModel
    {
        public AccountingBalanceSheetCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學校【（負債總額－應付代管資產）／（資產總額－代管資產淨額）】之比率，其比率愈高，學校的財務結構愈不安全，因此其比率愈小愈好。";
        }
    }
}