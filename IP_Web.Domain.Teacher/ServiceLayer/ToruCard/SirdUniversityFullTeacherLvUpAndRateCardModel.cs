using IP_Web.Domain.Entities.StatCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ToruCard
{
    public class SirdUniversityFullTeacherLvUpAndRateCardModel : StatCardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 加總數
        /// </summary>
        public int Application { get; set; }

        public int Permit { get; set; }

        /// <summary>
        /// 定義
        /// </summary>
        public string Definition { get; set; }
    }
}