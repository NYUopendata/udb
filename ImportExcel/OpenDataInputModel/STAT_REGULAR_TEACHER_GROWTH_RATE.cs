using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class STAT_REGULAR_TEACHER_GROWTH_RATE: BaseInputModel
    {
        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "識別碼")]
        public string TEACHER_GROWTH_RATE_KEY;
        [Display(Name = "修改次數")]
        public int TEACHER_GROWTH_RATE_SERIAL_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "專兼任")]
        public string REGULAR;
        [Display(Name = "專任教師數")]
        public int CURRENT_TEACHER_COUNT;
        [Display(Name = "前1年專任教師數")]
        public int NEARLY_1_TEACHER_COUNT;
        [Display(Name = "前2年專任教師數")]
        public int NEARLY_2_TEACHER_COUNT;
        [Display(Name = "前3年專任教師數")]
        public int NEARLY_3_TEACHER_COUNT;
        [Display(Name = "增減比率")]
        public decimal CURRENT_GROWTH_RATE;
        [Display(Name = "前1年增減比率")]
        public decimal NEARLY_1_GROWTH_RATE;
        [Display(Name = "前2年增減比率")]
        public decimal NEARLY_2_GROWTH_RATE;
    }
}
