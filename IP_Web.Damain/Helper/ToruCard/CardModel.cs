using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatStatisticalAnalysis.Interface;
using IP_Web.Domain.Helper.ToruCard.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Domain.Helper.ToruCard
{
    public abstract class CardModel : ICardModel
    {
        public string CurrentPeriod { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string ParameterRequest { get; set; }
        public bool IsEmpty { get; set; }
        public bool IsCombine { get; set; }
        public string UnitOfMeasurement { get; set; }

        public bool HaveStatData { get; set; }
        public IEnumerable<IStatDataAnalysis> AnalysisList { get; set; }

        public List<CardModel> CardList { get; set; }
    }
}