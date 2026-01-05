using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class CreateGraduateCreditStructureCommand
    {
        public CreateGraduateCreditStructureCommand()
        {
            SubjectTypeList = new List<SubjectType>();
        }

        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string CREDIT_STRUCTURE_KEY;
        [Display(Name = "修改次數")]
        public int CREDIT_STRUCTURE_SERIAL_KEY;
        [Display(Name = "期數")]
        public string RPT_MST_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;

        public  string AreaId { get; set; }
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        public string UniversityName { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "學院名稱")]
        public string COLLAGE_NAME;
        [Display(Name = "國際標準學科代碼")]
        public string ISCED_ID;
        [Display(Name = "學系代碼")]
        public string DEPARTMENT_ID;
        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME;

        [Display(Name = "學制代碼")]
        public string SYSTEM_ID;

        public string EduSystemName { get; set; }

        public List<SubjectType> SubjectTypeList { get; set; }
    }

    public class SubjectType
    {
        [Display(Name = "學分種類")]
        public string CLASS;
        [Display(Name = "必選修")]
        public string SUBJECT_TYPE;
        [Display(Name = "學分數")]
        public decimal CREDITS;
    }
}
