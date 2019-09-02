using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ToruCard
{
    public class SirdAssistancesForStudentCardModel : CardModel
    {
        public int Year;
        public int beneficiary;
        public decimal Ratio;
        public string Definition;
    }
}