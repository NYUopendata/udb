using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class SirdUniversityParticipationCardModel : StatCardModel
    {
        public SirdUniversityParticipationCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"";
        }

        //public int Year;
        //public int Competition;
        //public int Thesis;
        //public int InternationalConference;
    }
}