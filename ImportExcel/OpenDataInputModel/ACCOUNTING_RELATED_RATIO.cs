using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class ACCOUNTING_RELATED_RATIO
    {
        public ACCOUNTING_RELATED_RATIO()
        {
            RelatedRatioList = new List<RelatedRatio>();
        }

        [Display(Name = "年度")]
        public int YEAR;
        [Display(Name = "識別碼")]
        public string RELATED_RATIO_KEY;
        [Display(Name = "修改次數")]
        public int RELATED_RATIO_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string YEAR_TYPE;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        public List<RelatedRatio> RelatedRatioList { get; set; }
    }

    public class RelatedRatio
    {
        [Display(Name = "種類")]
        public string RATIO_TYPE;
        [Display(Name = "比例")]
        public decimal PERCENT;
    }
}
