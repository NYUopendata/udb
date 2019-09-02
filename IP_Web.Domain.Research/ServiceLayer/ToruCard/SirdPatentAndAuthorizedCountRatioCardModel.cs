using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.ToruCard
{
    public class SirdPatentAndAuthorizedCountRatioCardModel : CardModel
    {
        public int Year;
        public int Roc;
        public int US;
        public int Other;
        public int Authorized;
        public string Definition;
    }
}