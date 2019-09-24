using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class SirdStudySituationDoubleMajorCardModel : StatCardModel
    {
        public SirdStudySituationDoubleMajorCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學生經行政單位或系所登記確認為具修讀雙主修之【男、女】身份者，包括在學學生以前申請通過者(未達修業期滿)及新申請通過者之人次，但不包括中途放棄及已取得資格者。";
        }

        ///// <summary>
        ///// 年度
        ///// </summary>
        //public int Year { get; set; }

        //public string Semester { get; set; }

        ///// <summary>
        ///// 加總數
        ///// </summary>
        //public int Total { get; set; }
    }
}