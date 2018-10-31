using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public class Centre : Organize
    {
        /// <summary>
        /// 獨立聘任教師
        /// </summary>
        public string HaveSelfEngageTeacher { get; set; }

        /// <summary>
        /// 獨立研究成效
        /// </summary>
        public string HaveSelfResearchResult { get; set; }
    }
}