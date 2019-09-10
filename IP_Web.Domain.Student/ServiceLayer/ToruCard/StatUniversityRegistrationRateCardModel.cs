using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.ToruCard;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatUniversityRegistrationRateCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 加總數
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 註冊率
        /// </summary>
        public decimal RegistrationRate { get; set; }

        public bool TwoConsecutiveYearsNotReached;

        /// <summary>
        /// 定義
        /// </summary>
        public string Definition { get; set; }
    }
}