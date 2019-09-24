using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Finance.ServiceLayer.ToruCard
{
    public class AccountingTuitionsFeesIncomeCardModel : StatCardModel
    {
        public AccountingTuitionsFeesIncomeCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學校【學雜費收入占總收入比率】，其比率愈高，將顯示學校越容易受學生招生情形，影響學校整體收入。";
        }
    }
}