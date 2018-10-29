using IP_Web.Damain.Helper.Validation;
using IP_Web.Damain.Helper.Validation.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    /// <summary>
    /// ValueObject
    /// </summary>
    public class UniversityHistory
    {
        public string StatUniverstityID { get; set; }

        public string MileStone { get; set; }

        public string Date { get; set; }

        public string Remark { get; set; }
    }
}