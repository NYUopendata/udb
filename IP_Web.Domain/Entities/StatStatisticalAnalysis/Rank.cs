using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatStatisticalAnalysis
{
    public class Rank : StatDataAnalysis
    {
        public Rank(Dictionary<string, double> originSouce, string currentObjectId) : base(originSouce, currentObjectId)
        {
        }

        public Rank(Dictionary<string, double> originSouce, string desc, string unitOfMeasurement) : base(originSouce)
        {
            UnitOfMeasurement = UnitOfMeasurement;
            Desc = desc;
        }

        public override string Name => "排名";
        public override string Desc { get; set; }
        public override string UnitOfMeasurement { get; set; }

        public override double Calculate()
        {
            return CalculateRank(_originSouce, CurrentObjectId);
        }
    }
}