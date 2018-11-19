using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.ReportBase.ToruCard;
namespace IP_Web.Service.Student.OpenData.ToruCard
{
    public class StatDropOutStudentCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }
        /// <summary>
        /// 學期
        /// </summary>
        public string Semester { get; set; }
        /// <summary>
        /// 小計
        /// </summary>
        public int Total { get; set; }
        /// <summary>
        /// 因病
        /// </summary>
        public int Sick { get; set; }
        /// <summary>
        /// 因經濟
        /// </summary>
        public int Economic { get; set; }
        /// <summary>
        /// 因學業
        /// </summary>
        public int Academic { get; set; }
        /// <summary>
        /// 因志趣
        /// </summary>
        public int Interest { get; set; }
        /// <summary>
        /// 因工作
        /// </summary>
        public int Work { get; set; }
        /// <summary>
        /// 因懷孕
        /// </summary>
        public int Pregnancy { get; set; }
        /// <summary>
        /// 因育嬰
        /// </summary>
        public int MaternityLeave { get; set; }
        /// <summary>
        /// 其他
        /// </summary>
        public int Other { get; set; }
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