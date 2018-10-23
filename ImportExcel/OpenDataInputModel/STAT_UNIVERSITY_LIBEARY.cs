using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class STAT_UNIVERSITY_LIBEARY : BaseInputModel
    {
        public STAT_UNIVERSITY_LIBEARY()
        {
            LibearyItemList = new List<LibearyItem>();
        }
        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "識別碼")]
        public string UNIVERSITY_LIBEARY_KEY;
        [Display(Name = "修改次數")]
        public int UNIVERSITY_LIBEARY_SERIAL_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        public List<LibearyItem> LibearyItemList { get; set; }
    }

    public class LibearyItem
    {
        public string MIDEA;
        public int COUNT;
    }
}
