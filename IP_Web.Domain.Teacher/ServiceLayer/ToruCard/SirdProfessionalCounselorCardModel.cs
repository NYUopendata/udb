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
            Definition = @"輔導人員數：係指學校聘任「具專業證照」之【專任；兼任】輔導人員(以「員額」統計)，其工作內容主要以輔助、引導、扶助、幫助學生為主。
就業輔導人員數：係指學校聘任「具專業證照」擔任就業輔導室(組)或生涯發展室(組)…等單位之就業輔導人員(以「員額」統計)。";
        }
    }
}