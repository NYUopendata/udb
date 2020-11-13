using GemBox.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SirdResearchAuthorization.Domain
{
    public class AuthorizationItem
    {
        public string Investigate { get; private set; }
        public string Item { get; private set; }
        public int Count { get; private set; }
        public AuthorizationItem(string investigate,int count)
        {
            Investigate = investigate switch
            {
                string roc when roc.Contains("中華民國") => "ROC",
                string us when us.Contains("美國") => "US",
                string other when other.Contains("其他國家") => "OTHER",
                string oversea when oversea.Contains("國外") => "OTHER",
                string authorised when authorised.Contains("授權") => "AUTHORISED",
                _ => throw new ArgumentException(nameof(Investigate))
            };

            Item = investigate switch
            {
                string patent when patent.Contains("專利公告數") => "PATENT",
                string newitem when newitem.Contains("新品種數") => "NEW_ITEM",
                string rocTotal when rocTotal == "中華民國專利" => "TOTAL",
                string overseaTotal when overseaTotal == "國外專利" => "TOTAL",
                string authorisedTotal when authorisedTotal == "授權數" => "TOTAL",
                _ => throw new ArgumentException(nameof(Item))
            };
            Count = count;
        }
    }
}
