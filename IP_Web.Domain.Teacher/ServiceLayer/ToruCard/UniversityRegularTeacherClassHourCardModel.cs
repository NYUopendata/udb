using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Teacher.ServiceLayer.ToruCard
{
    public class UniversityRegularTeacherClassHourCardModel : StatCardModel
    {
        public UniversityRegularTeacherClassHourCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係統計學校聘任專任教師之實際授課時數，並分別以【教授、副教授、助理教授、講師、其他教師】等職級進行計算，且其授課時數大於0小時者。其計算公式為學校教師【各該職級每週授課時數加總】除以【各該職級之教師總人數】之平均。";
        }

        ///// <summary>
        ///// 年度
        ///// </summary>
        //public int Year { get; set; }
        ///// <summary>
        ///// 加總數
        ///// </summary>
        //public decimal Total { get; set; }
        ///// <summary>
        ///// 教授
        ///// </summary>
        //public decimal Professor { get; set; }
        ///// <summary>
        ///// 副教授
        ///// </summary>
        //public decimal AssociateProfessor { get; set; }
        ///// <summary>
        ///// 助理教授
        ///// </summary>
        //public decimal AssistantProfessor { get; set; }
        ///// <summary>
        ///// 講師
        ///// </summary>
        //public decimal Lecturer { get; set; }
        ///// <summary>
        ///// 其他教師
        ///// </summary>
        //public decimal Other { get; set; }
        ///// <summary>
        ///// 定義
        ///// </summary>
    }
}