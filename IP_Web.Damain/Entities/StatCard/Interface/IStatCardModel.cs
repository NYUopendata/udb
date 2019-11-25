using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.StatCardItem.Interface;
using IP_Web.Domain.Entities.StatStatisticalAnalysis.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard.Interface
{
    public interface IStatCardModel
    {
        StatCardType CardType { get; }
        int CurrentPeriod { get; set; }
        string ControllerName { get; set; }
        string ActionName { get; set; }
        string ParameterRequest { get; set; }
        bool HaveTargetData { get; set; }

        bool IsFiscalYear { get; set; }

        bool IsMutiItem { get; }
        bool UnableToSummary { get; set; }
        string UnitOfMeasurement { get; set; }
    }
}