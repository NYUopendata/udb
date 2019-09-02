using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ToruCard
{
    public class MoeTuitionsFeesWavierCardModel : CardModel
    {
        public int Year;
        public int Total;
        public int LowIncomeHousehold;
        public int MiddleIncomeHousehold;
        public int Handicapped;
        public int SpecialFamily;
        public int Nactive;
        public string Definition;
    }
}