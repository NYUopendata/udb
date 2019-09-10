using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatStatisticalAnalysis
{
    public class FirstQuartile : StatDataAnalysis
    {
        public FirstQuartile(Dictionary<string, double> originSouce) : base(originSouce)
        {
        }

        public FirstQuartile(Dictionary<string, double> originSouce, string desc, string unitOfMeasurement) : base(originSouce)
        {
            UnitOfMeasurement = UnitOfMeasurement;
            Desc = desc;
        }

        public override string Name => "第一四分位數";
        public override string Desc { get; set; }
        public override string UnitOfMeasurement { get; set; }

        public override double Calculate()
        {
            return CalculateFirstQuartile(NumberList);
        }
    }
}