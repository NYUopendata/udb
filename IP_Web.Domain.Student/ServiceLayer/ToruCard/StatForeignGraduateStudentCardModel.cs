using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatForeignGraduateStudentCardModel : CardModel
    {
        /// <summary>
        /// 年度
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 境外生總數
        /// </summary>
        public int OutlandTotal { get; set; }

        /// <summary>
        /// 外國生總數
        /// </summary>
        public int ForeignTotal { get; set; }

        /// <summary>
        /// 陸生總數
        /// </summary>
        public int ChinaTotal { get; set; }

        /// <summary>
        /// 僑生加總數
        /// </summary>
        public int OverseasTotal { get; set; }

        /// <summary>
        /// 港澳生加總數
        /// </summary>
        public int HKTotal { get; set; }

        /// <summary>
        /// 定義
        /// </summary>
        public string Definition { get; set; }
    }
}