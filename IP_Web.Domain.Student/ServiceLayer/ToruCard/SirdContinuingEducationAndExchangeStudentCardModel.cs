using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class SirdContinuingEducationAndExchangeStudentCardModel : StatCardModel
    {
        public SirdContinuingEducationAndExchangeStudentCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"            本國學生出國進修、交流情形，包括學生若經行政院科技部補助博士生赴國外研究補助、跨國產學合作交流及專業人才培訓計畫補助、學海飛颺
            、學海惜珠或其他計畫經費補助出國進修、交流(包括科學)研習營隊，但不包括學生出國參與競賽交流、進行實習、雙聯學制或海外志工等
            ，資料將以出國進修、交流至少1學期修讀學分者及未滿1學期且修讀學分者呈現。";
        }

        ///// <summary>
        ///// 年度
        ///// </summary>
        //public int Year { get; set; }

        //public string Semester { get; set; }

        ///// <summary>
        ///// 加總數
        ///// </summary>
        //public int ExpiredTerm { get; set; }

        //public int UnexpiredTerm { get; set; }
    }
}