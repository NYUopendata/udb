using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard.StatCardItem.Interface
{
    public interface IAnalysisCalculateItem
    {
        void AddSum(string UnitOfMeasurement);

        void AddAverage(string UnitOfMeasurement);

        void AddMedian(string UnitOfMeasurement);

        void AddFirstQuartile(string UnitOfMeasurement);

        void AddThirdQuartile(string UnitOfMeasurement);

        void AddIQR(string UnitOfMeasurement);

        void AddQD(string UnitOfMeasurement);

        void AddGrowthRate();

        void AddRanking();

        void AddPercentileRank();
    }
}