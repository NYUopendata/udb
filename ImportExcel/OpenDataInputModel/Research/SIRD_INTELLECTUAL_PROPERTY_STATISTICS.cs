using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class SIRD_INTELLECTUAL_PROPERTY_STATISTICS : BaseInputModel
    {
        public SIRD_INTELLECTUAL_PROPERTY_STATISTICS()
        {
            OrganizeList = new List<Organize>();
        }

        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string INTELLECTUAL_KEY;
        [Display(Name = "修改次數")]
        public int INTELLECTUAL_SERIAL_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        public List<Organize> OrganizeList;
    }

    public class Organize
    {
        [Display(Name = "部門")]
        public string ORGANIZE;
        [Display(Name = "金額")]
        public int DOLLAR;
    }
}
