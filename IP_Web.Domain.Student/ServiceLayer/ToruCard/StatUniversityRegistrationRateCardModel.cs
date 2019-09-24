using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatUniversityRegistrationRateCardModel : StatCardModel
    {
        public StatUniversityRegistrationRateCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學校【全校新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數】。";
        }

        public void WithdrawalMechanismSpec()
        {
            if (base.StatCardList.FirstOrDefault().LastYearSource.Where(x => x.Key.Equals(CurrentObjectId)).FirstOrDefault().Value < 60
                && base.StatCardList.FirstOrDefault().CurrentYearSource.Where(x => x.Key.Equals(CurrentObjectId)).FirstOrDefault().Value < 60)
                base.AlertMessage = "連續兩年未達六成";
        }

        ///// <summary>
        ///// 年度
        ///// </summary>
        //public int Year { get; set; }

        ///// <summary>
        ///// 加總數
        ///// </summary>
        //public int Total { get; set; }

        ///// <summary>
        ///// 註冊率
        ///// </summary>
        //public decimal RegistrationRate { get; set; }

        //public bool TwoConsecutiveYearsNotReached;
    }
}