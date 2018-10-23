using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.ViewModel
{
    public class DepartmentCodeViewModel : BaseViewModel
    {
        [Display(Name = "排序")]
        public string SORT { get; set; }

        [Display(Name = "領域代碼")]
        public string AREA_ID { get; set; }

        [Display(Name = "領域名稱")]
        public string AREA_NAME { get; set; }

        [Display(Name = "學門代碼")]
        public string DISCIPLINE_ID { get; set; }

        [Display(Name = "學門名稱")]
        public string DISCIPLINE_NAME { get; set; }

        [Display(Name = "學類代碼")]
        public string CLASS_ID { get; set; }

        [Display(Name = "學類名稱")]
        public string CLASS_NAME { get; set; }

        [Display(Name = "說明")]
        public string COMMENT { get; set; }
    }
}