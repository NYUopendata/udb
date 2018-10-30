using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class STAT_UNIVERSITY_AREA_OF_LAND : BaseInputModel
    {
        public STAT_UNIVERSITY_AREA_OF_LAND()
        {
            ArchitectrueList = new List<Architectrue>();
        }

        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "識別碼")]
        public string LAND_KEY;
        [Display(Name = "修改次數")]
        public int LAND_SERIAL_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "縣市別代碼")]
        public string COUNTY_ID;

        [Display(Name = "建築物")]
        public List<Architectrue> ArchitectrueList;
    }
    
    public class Architectrue
    {
        [Display(Name = "建築物")]
        public string ARCHITECTRUE_TYPE;
        [Display(Name = "面積")]
        public int AREA;
    }
}
