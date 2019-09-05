using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class SirdUniversityParticipationCardModel : CardModel
    {
        public int Year;
        public int Competition;
        public int Thesis;
        public int InternationalConference;
        public string Definition;
    }
}