using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Models.CardModel.Teacher
{
    public class SirdEmplotmentCounselorCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }
        /// <summary>
        /// 加總數
        /// </summary>
        public int Total { get; set; }

        public int JobTotal { get; set; }
        /// <summary>
        /// 定義
        /// </summary>
        public string Definition { get; set; }
        /// <summary>
        /// 參數
        /// </summary>
        public string ParameterRequest { get; set; }
    }
}