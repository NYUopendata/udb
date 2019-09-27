using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;
using IP_Web.Domain.Policy;
using System.Collections.Generic;
using System.Linq;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatStudentCardModel : StatCardModel
    {
        public StatStudentCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學校當學年度(10月15日)具備正式學籍之在學學生人數
，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；
但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。";
        }

        public void WithdrawalMechanismSpec()
        {
            CloseMechanism mechanism = new CloseMechanism(OrigenalSampleSource, CurrentObjectId);
            base.AlertMessage = mechanism.TotalStudentCountLessThan3000();
        }
    }
}