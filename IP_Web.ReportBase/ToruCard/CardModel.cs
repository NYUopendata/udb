using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.ReportBase.ToruCard
{
    public abstract class CardModel
    {
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
    }
}