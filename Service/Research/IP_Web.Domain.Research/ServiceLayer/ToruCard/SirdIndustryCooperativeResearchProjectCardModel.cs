using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Research.ServiceLayer.ToruCard
{
    public class SirdIndustryCooperativeResearchProjectCardModel : StatCardModel
    {
        public SirdIndustryCooperativeResearchProjectCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學校承接產學計畫之經費來源為【政府部門資助、企業部門資助及其他單位資助】之經費。";
        }
    }
}