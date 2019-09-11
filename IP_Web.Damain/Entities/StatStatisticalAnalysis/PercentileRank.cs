using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatStatisticalAnalysis
{
    public class PercentileRank : StatDataAnalysis
    {
        public PercentileRank(Dictionary<string, double> originSouce, string currentObjectId) : base(originSouce, currentObjectId)
        {
            UnitOfMeasurement = "";
            Desc = "";
        }

        //public Percentage(Dictionary<string, double> originSouce, string desc, string unitOfMeasurement) : base(originSouce)
        //{
        //    UnitOfMeasurement = UnitOfMeasurement;
        //    Desc = desc;
        //}

        public override string Name => "百分位比";
        public override string Desc { get; set; }
        public override string UnitOfMeasurement { get; set; }

        public override double Calculate()
        {
            double _totalCount = NumberList.Count();
            double percentileRank = (_totalCount - CalculateRank(_originSouce, CurrentObjectId)) / _totalCount;
            return Math.Floor(percentileRank * 100);
        }
    }
}