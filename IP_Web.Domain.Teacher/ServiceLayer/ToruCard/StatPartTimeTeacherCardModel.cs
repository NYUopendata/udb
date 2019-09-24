using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Teacher.ServiceLayer.ToruCard
{
    public class StatPartTimeTeacherCardModel : StatCardModel
    {
        public StatPartTimeTeacherCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學校依據「教師法」、「教育人員任用條例」、「專科以上學校兼任教師聘任辦法」
、「大學聘任專業技術人員擔任教學辦法」或「專科學校專業及技術教師遴聘辦法」等相關規定，並依學校程序完成聘任之兼任教師、兼任專業技術人員或兼任專業及技術教師等。";
        }

        /// <summary>
        /// 年度
        /// </summary>
        //public int Year { get; set; }
        ///// <summary>
        ///// 加總數
        ///// </summary>
        //public int Total { get; set; }
    }
}