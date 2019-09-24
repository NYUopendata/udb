using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Teacher.ServiceLayer.ToruCard
{
    public class StatForeignTeacherCardModel : StatCardModel
    {
        public StatForeignTeacherCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指經過正式人事提聘程序聘用者；並具有行政院勞動部之外國人聘僱許可證；若有中華民國國籍之雙重國籍身分教師
                ，亦需有行政院勞動部之外國人聘僱許可證者，始計入外籍教師。若外籍教師符合就業服務法第48條規定，與中華民國
                境內設有戶籍之國民結婚且獲居留者，則不論有無工作證均可計入。";
        }

        ///// <summary>
        ///// 年度
        ///// </summary>
        //public int Year { get; set; }
        ///// <summary>
        ///// 加總數
        ///// </summary>
        //public int Total { get; set; }
    }
}