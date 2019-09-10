using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatStatisticalAnalysis.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Helper.ToruCard.Interface
{
    public interface ICardModel
    {
        string CurrentPeriod { get; set; }
        string ControllerName { get; set; }
        string ActionName { get; set; }
        string ParameterRequest { get; set; }
        bool IsEmpty { get; set; }
        bool IsCombine { get; set; }
        bool HaveStatData { get; set; }

        string UnitOfMeasurement { get; set; }
        IEnumerable<IStatDataAnalysis> AnalysisList { get; set; }
    }
}