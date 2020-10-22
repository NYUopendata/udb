using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ViewModel
{
    public class SirdFullTeacherArrearsViewModel
    {
        [Display(Name = "學年度")]
        public int Year { get; set; }
        [Display(Name = "學校代碼")]
        public string UniversityId { get; set; }
        [Display(Name = "學校識別碼")]
        public string UniversityKey { get; set; }
        [Display(Name = "公私立代碼")]
        public string BuildTypeId { get; set; }
        [Display(Name = "設立別")]
        public string BuildTypeName { get; set; }
        [Display(Name = "體制代碼")]
        public string UniversityTypeId { get; set; }

        [Display(Name = "學校類別")]
        public string UniversityTypeName { get; set; }
        [Display(Name = "學校名稱")]
        public string UniversityName { get; set; }
        [Display(Name = "積欠原因")]
        public string Reason { get; set; }
        [Display(Name = "人數")]
        public string Count { get; set; }
        [Display(Name = "有效資料")]
        public string Active { get; set; }
    }
}
