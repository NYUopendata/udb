using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.ToruCard;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class SirdContinuingEducationAndExchangeStudentCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }

        public string Semester { get; set; }

        /// <summary>
        /// 加總數
        /// </summary>
        public int ExpiredTerm { get; set; }

        public int UnexpiredTerm { get; set; }

        /// <summary>
        /// 定義
        /// </summary>
        public string Definition { get; set; }
    }
}