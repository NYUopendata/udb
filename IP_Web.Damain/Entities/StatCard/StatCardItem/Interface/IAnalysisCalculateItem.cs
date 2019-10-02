using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatCard.StatCardItem.Interface
{
    public interface IAnalysisCalculateItem
    {
        void AddSum();

        void AddAverage();

        void AddMedian();

        void AddFirstQuartile();

        void AddThirdQuartile();

        void AddIQR();

        void AddQD();

        void AddGrowthRate();

        void AddRanking();

        void AddPercentileRank();
    }
}