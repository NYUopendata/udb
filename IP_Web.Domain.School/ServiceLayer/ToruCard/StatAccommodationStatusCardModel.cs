using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.School.ServiceLayer.ToruCard
{
    public class StatAccommodationStatusCardModel : StatCardModel
    {
        public StatAccommodationStatusCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學校提供一年級學生實際住宿之比率，其計算為【一年級學生實際住宿人數】除以【一年級學生實際住宿人數+一年級學生校外租屋人數】。";
        }
    }
}