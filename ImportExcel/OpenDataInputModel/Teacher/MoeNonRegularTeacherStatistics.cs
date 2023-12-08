using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher
{
    public class MoeNonRegularTeacherStatistics
    {
        [Display(Name = "識別碼")]
        public string NON_REGULAR_TEACHER_KEY { get; set; }

        [Display(Name = "修改次數")]
        public string NON_REGULAR_TEACHER_SERIAL_KEY { get; set; }

        [Display(Name = "學年度")]
        public int YEAR { get; set; }

        [Display(Name = "資料來源")]
        public string DATA_SOURCE { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "教師類別")]
        public TeacherType TeacherType { get; set; }

        [Display(Name = "專任教師專任教師數(不含其他教師)")]
        public int REGULAR_TEACHER { get; set; }

        [Display(Name = "編制外專任教授)")]
        public int NON_REGULAR_PROF { get; set; }

        [Display(Name = "編制外專任副教授)")]
        public int NON_REGULAR_AP { get; set; }

        [Display(Name = "編制外專任助理教授)")]
        public int NON_REGULAR_ASST_PROF { get; set; }

        [Display(Name = "編制外專任講師)")]
        public int NON_REGULAR_INSTRUCTOR { get; set; }

        [Display(Name = "編制外專任教師總數)")]
        public int NON_REGULAR_TEACHER { get; set; }

        [Display(Name = "編制外專任教師比率)")]
        public string NON_REGULAR_RATIO { get; set; }
    }
}