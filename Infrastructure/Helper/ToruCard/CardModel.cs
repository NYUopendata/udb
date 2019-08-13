using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Infrastructure.Helper.ToruCard
{
    public abstract class CardModel
    {
        public string CurrentPeriod { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }

        public string ParameterRequest { get; set; }

        public bool IsEmpty { get; set; }

        public bool IsCombine { get; set; }

        public List<CardModel> CardList { get; set; }
    }
}