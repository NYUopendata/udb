using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatStatisticalAnalysis.Interface
{
    public interface IStatDataAnalysis
    {
        string Name { get; }
        string Desc { get; set; }
        string UnitOfMeasurement { get; set; }

        double StatisticalAnalysis { get; }

        double Calculate();

        void AddParameter(string Name, double Value);
    }
}