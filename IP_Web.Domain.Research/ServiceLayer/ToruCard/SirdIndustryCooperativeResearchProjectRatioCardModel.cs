using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ToruCard
{
    public class SirdIndustryCooperativeResearchProjectRatioCardModel : CardModel
    {
        public int Year;
        public decimal TotalFunding;
        public decimal ProjectFunding;
        public decimal Ratio;
        public string Definition;
    }
}