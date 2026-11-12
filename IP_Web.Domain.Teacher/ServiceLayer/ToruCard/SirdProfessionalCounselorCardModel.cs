using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Teacher.ServiceLayer.ToruCard
{
    public class SirdProfessionalCounselorCardModel : StatCardModel
    {
        public SirdProfessionalCounselorCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"專業輔導人員數：依學年度統計專任專業輔導人員及兼任服務時數可折抵人數。
兼任專業輔導人員累計服務時數每達576小時，得折抵1名專任專業輔導人員；未滿576小時者不予列計，折抵人數採整數計算，不足1人者不得進位。";
        }
    }
}