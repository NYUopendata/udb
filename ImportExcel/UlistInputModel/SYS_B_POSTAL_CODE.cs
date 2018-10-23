using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public class SYS_B_POSTAL_CODE: BaseInputModel
    {
        [Display(Name = "郵遞區號")]
        public string POSTAL_CODE;
        [Display(Name = "縣市名稱")]
        public string COUNTT_NAME;
        [Display(Name = "鄉鎮市區")]
        public string DISTRICT_NAME;
        [Display(Name = "原始路名")]
        public string ROAD_NAME;
        [Display(Name = "投遞範圍")]
        public string DELIVERY_RANGE;
    }
}
