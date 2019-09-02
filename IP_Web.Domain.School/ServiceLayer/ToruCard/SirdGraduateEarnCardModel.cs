using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ToruCard
{
    public class SirdGraduateEarnCardModel : CardModel
    {
        public int Year;
        public decimal Profession;
        public decimal Common;
        public decimal Practice;
        public decimal Other;
        public decimal Total;
        public string Definition;
    }
}