using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.StatExternalInputModel
{
    public class StatISCED_F_Detial
    {
        [Display(Name = "識別碼")]
        public string ISCED_MTL_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int ISCED_MTL_SERIAL_KEY { get; set; }
        [Display(Name = "統計處學校代碼")]
        public string STAT_UNIVERSITY_ID { get; set; }
        [Display(Name = "統計處學校名稱")]
        public string STAT_UNIVERSITY_NAME { get; set; }
        [Display(Name = "序號代碼")]
        public string DETIAL_ID { get; set; }
        [Display(Name = "序號名稱")]
        public string DETIAL_NAME { get; set; }
        [Display(Name = "序號版本")]
        public int ISCED_MTL_VER { get; set; }
        [Display(Name = "GENCODE")]
        public string GENCODE { get; set; }

    }
}
