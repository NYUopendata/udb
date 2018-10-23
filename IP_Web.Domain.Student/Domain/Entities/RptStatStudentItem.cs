using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.Domain.Entities
{
    public class RptStatStudentItem
    {
        [Display(Name = "身份類別")]
        public string StudentStatus;

        [Display(Name = "年級")]
        public int Grade;

        [Display(Name = "性別")]
        public string Gender;

        [Display(Name = "人數")]
        public int Count;
    }
}