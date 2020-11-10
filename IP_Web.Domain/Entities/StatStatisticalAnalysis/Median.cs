using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.StatStatisticalAnalysis
{
    public class Median : StatDataAnalysis
    {
        public Median(Dictionary<string, double> originSouce) : base(originSouce)
        {
        }

        public Median(Dictionary<string, double> originSouce, string desc, string unitOfMeasurement) : base(originSouce)
        {
            UnitOfMeasurement = UnitOfMeasurement;
            Desc = desc;
        }

        public override string Name => "中位數";
        public override string Desc { get; set; }
        public override string UnitOfMeasurement { get; set; }

        public override double Calculate()
        {
            double median;
            int _totalCount = NumberList.Count();
            if (_totalCount % 2 == 0)//數量為偶數
            {
                double valLeft = double.Parse(NumberList.ElementAt(_totalCount / 2 - 1).ToString());
                double valRight = double.Parse(NumberList.ElementAt(_totalCount / 2).ToString());
                median = (valLeft + valRight) / 2;
            }
            else//數量為奇數
            {
                median = double.Parse(NumberList.ElementAt((_totalCount + 1) / 2 - 1).ToString());
            }
            return median;
        }
    }
}