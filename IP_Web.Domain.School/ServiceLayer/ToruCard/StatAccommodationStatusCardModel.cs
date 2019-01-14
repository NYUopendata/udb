using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.ToruCard;
namespace IP_Web.Domain.School.ServiceLayer.ToruCard
{
    public class StatAccommodationStatusCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 縣市名稱
        /// </summary>
        public string CountyName { get; set; }
        /// <summary>
        /// 加總數
        /// </summary>
        public decimal AccommodationRate { get; set; }
        /// <summary>
        /// 定義
        /// </summary>
        public string Definition { get; set; }
    }
}