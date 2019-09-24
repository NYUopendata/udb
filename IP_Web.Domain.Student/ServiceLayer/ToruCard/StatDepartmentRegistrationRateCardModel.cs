using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatDepartmentRegistrationRateCardModel : StatCardModel
    {
        public StatDepartmentRegistrationRateCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"係指學校各系(所)【新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】，同一系(所)，不論分組或分部資料，均合併計算。";
        }

        /// <summary>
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
    }
}