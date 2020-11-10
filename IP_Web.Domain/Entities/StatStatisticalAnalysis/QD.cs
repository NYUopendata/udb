using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatStatisticalAnalysis
{
    public class QD : StatDataAnalysis
    {
        public QD(Dictionary<string, double> originSouce) : base(originSouce)
        {
        }

        public QD(Dictionary<string, double> originSouce, string desc, string unitOfMeasurement) : base(originSouce)
        {
            UnitOfMeasurement = UnitOfMeasurement;
            Desc = desc;
        }

        public override string Name => "四分位差";
        public override string Desc { get; set; }
        public override string UnitOfMeasurement { get; set; }

        public override double Calculate()
        {
            return Math.Round((CalculateThirdQuartile(NumberList) - CalculateFirstQuartile(NumberList)) / 2, 2);
        }
    }
}