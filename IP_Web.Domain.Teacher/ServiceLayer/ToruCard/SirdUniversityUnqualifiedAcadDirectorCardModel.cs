using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ToruCard
{
    public class SirdUniversityUnqualifiedAcadDirectorCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year;

        /// <summary>
        /// 加總數
        /// </summary>
        public int Total;

        /// <summary>
        /// 定義
        /// </summary>
        public string Definition;
    }
}