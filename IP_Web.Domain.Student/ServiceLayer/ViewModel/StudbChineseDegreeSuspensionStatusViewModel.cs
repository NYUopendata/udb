using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ViewModel
{
    public class StudbChineseDegreeSuspensionStatusViewModel : BaseOpenDataViewModel
	{
        [Display(Name = "學制代碼")]
        public string SYSTEM_ID { get; set; }
        [Display(Name = "學制班別(日間)")]
        public string SYSTEM_NAME { get; set; }
        [Display(Name = "該學年度至學期底總休學人數")]
        public int TOTAL_SUSPENSION_BY_YEAR { get; set; }
        [Display(Name = "原校(仍)在學")]
        public int STUDY_IN_ORIGINAL_SCHOOL { get; set; }
        [Display(Name = "他校(仍)在學")]
        public int STUDY_IN_OTHER_SCHOOL { get; set; }
        [Display(Name = "目前未在學")]
        public int NOT_STUDY { get; set; }
        [Display(Name = "排序")]
        public int SORTING_CODE { get; set; }
    }
}
