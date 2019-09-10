using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.ToruCard;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatStudentCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 加總數
        /// </summary>
        public int Total { get; set; }

        public int Ranking;
        public double PercentageRank;
        public double GrowthRate;
        public double Avg;
        public double Median;
        public double FirstQuartile;
        public double ThirdQuartile;
        public double IQR;
        public double QD;

        /// <summary>
        /// 定義
        /// </summary>
        public string Definition { get; set; }
    }
}