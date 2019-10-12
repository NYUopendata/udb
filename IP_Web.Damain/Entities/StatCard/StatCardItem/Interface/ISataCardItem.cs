using IP_Web.Domain.Entities.StatCard.Interface;
using IP_Web.Domain.Entities.StatStatisticalAnalysis.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard.StatCardItem.Interface
{
    public interface ISataCardItem
    {
        string Id { get; set; }

        string Name { get; }

        string CurrentObjectId { get; }

        string UnitOfMeasurement { get; set; }

        bool IsElementIdExist { get; set; }

        ICardInfo SampleInfo { get; }

        ICardInfo PopulationInfo { get; }

        IEnumerable<double> NumberList { get; }

        IEnumerable<IStatDataAnalysis> AnalysisList { get; }

        void Calculate();
    }
}