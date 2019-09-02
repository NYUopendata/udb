using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.ToruCard
{
    public class StatLibaryCardModel : CardModel
    {
        public int Year;
        public int Total;
        public int Philosophy;
        public int Religion;
        public int NaturalScience;
        public int AppliedScience;
        public int SocialScience;
        public int GeographyAndHistory;
        public int LanguageLiterature;
        public int Art;
        public int ForeignLanguage;
        public string Definition;
    }
}