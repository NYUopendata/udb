using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.School.ServiceLayer.ToruCard
{
    public class SirdAssistancesForStudentResourceCardModel : StatCardModel
    {
        public SirdAssistancesForStudentResourceCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @" 係指學校依教育部「大專校院弱勢學生助學計畫」及校內自訂弱勢學生助學金實施辦法等相關規定辦理，且其補助金額為學校「自籌」之經費；助學項目包括生活助學金、緊急紓困助學金、住宿優惠、工讀助學金、研究生獎助學金等。";
        }
    }
}