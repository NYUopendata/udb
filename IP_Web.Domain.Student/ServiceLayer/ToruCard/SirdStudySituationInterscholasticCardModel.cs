using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class SirdStudySituationInterscholasticCardModel : StatCardModel
    {
        public SirdStudySituationInterscholasticCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"";
        }

        /// <summary>
        /// 年度
        /// </summary>
        //public int Year { get; set; }

        //public string Semester { get; set; }

        ///// <summary>
        ///// 加總數
        ///// </summary>
        //public int Total { get; set; }
    }
}