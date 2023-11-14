using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatDropOutStudent_NewCardModel : StatCardModel
    {
        public StatDropOutStudent_NewCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學校該學期自請退學及勒令退學之退學人數。";
        }

        ///// <summary>
        ///// 年度
        ///// </summary>
        //public int Year { get; set; }
        ///// <summary>
        ///// 學期
        ///// </summary>
        //public string Semester { get; set; }
        ///// <summary>
        ///// 小計
        ///// </summary>
        //public int Total { get; set; }
        ///// <summary>
        ///// 因病
        ///// </summary>
        //public int Sick { get; set; }
        ///// <summary>
        ///// 因經濟
        ///// </summary>
        //public int Economic { get; set; }
        ///// <summary>
        ///// 因學業
        ///// </summary>
        //public int Academic { get; set; }
        ///// <summary>
        ///// 因志趣
        ///// </summary>
        //public int Interest { get; set; }
        ///// <summary>
        ///// 因工作
        ///// </summary>
        //public int Work { get; set; }
        ///// <summary>
        ///// 因懷孕
        ///// </summary>
        //public int Pregnancy { get; set; }
        ///// <summary>
        ///// 因育嬰
        ///// </summary>
        //public int MaternityLeave { get; set; }
        ///// <summary>
        ///// 其他
        ///// </summary>
        //public int Other { get; set; }
    }
}