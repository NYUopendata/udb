using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatStatisticalAnalysis
{
    public class GrowthRate : StatDataAnalysis
    {
        public GrowthRate(
            Dictionary<string, double> originSouce
            , Dictionary<string, double> lastYearSource
            , string currentObjectId
            ) : base(originSouce, lastYearSource, currentObjectId)
        {
            UnitOfMeasurement = "%";
            Desc = "";
        }

        public override string Name => "成長率";
        public override string Desc { get; set; }
        public override string UnitOfMeasurement { get; set; }

        public override double Calculate()
        {
            double current, last = 0;
            current = NumberList.AsEnumerable().Sum();
            if (_parameterList != null)
                if (_parameterList.Keys.Contains(Name))
                    last = _parameterList[Name];

            return Math.Round((current - last) / last, 4) * 100;
        }
    }
}