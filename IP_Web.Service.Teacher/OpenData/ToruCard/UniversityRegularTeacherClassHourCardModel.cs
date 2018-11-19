using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.ReportBase.ToruCard;
namespace IP_Web.Service.Teacher.OpenData.ToruCard
{
    public class UniversityRegularTeacherClassHourCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }
        /// <summary>
        /// 加總數
        /// </summary>
        public decimal Total { get; set; }
        /// <summary>
        /// 教授
        /// </summary>
        public decimal Professor { get; set; }
        /// <summary>
        /// 副教授
        /// </summary>
        public decimal AssociateProfessor { get; set; }
        /// <summary>
        /// 助理教授
        /// </summary>
        public decimal AssistantProfessor { get; set; }
        /// <summary>
        /// 講師
        /// </summary>
        public decimal Lecturer { get; set; }
        /// <summary>
        /// 其他教師
        /// </summary>
        public decimal Other { get; set; }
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