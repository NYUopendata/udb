using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Teacher.ServiceLayer.ToruCard
{
    public class StatUniversityTeacherStudentRatioCardModel : StatCardModel
    {
        public StatUniversityTeacherStudentRatioCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"";
        }

        ///// <summary>
        ///// 年度
        ///// </summary>
        //public int Year { get; set; }
        ///// <summary>
        ///// 加總數
        ///// </summary>
        //public decimal Ratio { get; set; }
    }
}